using FitHub.Application.Common.Exceptions;
using FitHub.Application.Modules.Admin.MediaAssets.Models;
using FitHub.Application.Modules.Admin.MediaAssets.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System.Text.Json;

namespace FitHub.Infrastructure.Common;

public sealed class LocalMediaAssetStorage(IConfiguration config, IHostEnvironment env) : IMediaAssetStorage
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif", ".mp4", ".webm", ".mov"];
    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "image/webp",
        "image/gif",
        "video/mp4",
        "video/webm",
        "video/quicktime"
    };

    private const long DefaultMaxUploadBytes = 100_000_000;

    public async Task<IReadOnlyList<MediaAssetDto>> ListAsync(CancellationToken ct)
    {
        return await ReadManifest(ct);
    }

    public async Task<MediaAssetDto> UploadAsync(
        Stream content,
        string fileName,
        string contentType,
        long sizeBytes,
        string? category,
        CancellationToken ct)
    {
        if (sizeBytes <= 0)
            throw new MarketBusinessRuleException("media.empty_file", "File is empty.");

        var maxUploadBytes = config.GetValue<long?>("Media:MaxUploadBytes") ?? DefaultMaxUploadBytes;
        if (sizeBytes > maxUploadBytes)
            throw new MarketBusinessRuleException("media.file_too_large", "File exceeds the configured upload limit.");

        var originalFileName = Path.GetFileName(fileName);
        var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            throw new MarketBusinessRuleException("media.invalid_extension", "Only image and video files are allowed.");

        if (!AllowedContentTypes.Contains(contentType) || !await HasValidSignature(content, extension, ct))
            throw new MarketBusinessRuleException("media.invalid_signature", "File content does not match an allowed media type.");

        if (content.CanSeek)
            content.Position = 0;

        var folder = GetMediaFolder();
        Directory.CreateDirectory(folder);

        var storageFileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = GetSafeMediaPath(storageFileName);

        await using (var target = File.Create(fullPath))
        {
            await content.CopyToAsync(target, ct);
        }

        var items = (await ReadManifest(ct)).ToList();
        var id = Guid.NewGuid().ToString("N");
        var item = new MediaAssetDto
        {
            Id = id,
            FileName = originalFileName,
            Url = $"/api/admin/media-assets/{id}/content",
            Category = string.IsNullOrWhiteSpace(category) ? "General" : category.Trim(),
            SizeBytes = sizeBytes,
            ContentType = contentType,
            UploadedAtUtc = DateTime.UtcNow,
            StorageFileName = storageFileName
        };

        items.Insert(0, item);
        await WriteManifest(items, ct);
        return item;
    }

    public async Task<MediaAssetContentDto> OpenReadAsync(string id, CancellationToken ct)
    {
        var item = (await ReadManifest(ct)).FirstOrDefault(x => x.Id == id)
            ?? throw new MarketNotFoundException("Media asset not found.");

        var storageFileName = ResolveStorageFileName(item);
        var fullPath = GetSafeMediaPath(storageFileName);
        if (!File.Exists(fullPath))
            throw new MarketNotFoundException("Media asset file not found.");

        var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, 64 * 1024, useAsync: true);
        return new MediaAssetContentDto(stream, item.ContentType, item.FileName);
    }

    public async Task DeleteAsync(string id, CancellationToken ct)
    {
        var items = (await ReadManifest(ct)).ToList();
        var item = items.FirstOrDefault(x => x.Id == id);
        if (item is null)
            throw new MarketNotFoundException("Media asset not found.");

        items.Remove(item);

        var storageFileName = ResolveStorageFileName(item);
        var fullPath = GetSafeMediaPath(storageFileName);
        if (File.Exists(fullPath))
            File.Delete(fullPath);

        await WriteManifest(items, ct);
    }

    private string GetMediaFolder()
    {
        var configured = config["Media:UploadPath"];
        var folder = string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(env.ContentRootPath, "App_Data", "media")
            : Path.GetFullPath(configured);

        return Path.GetFullPath(folder);
    }

    private string ManifestPath => Path.Combine(GetMediaFolder(), "manifest.json");

    private async Task<IReadOnlyList<MediaAssetDto>> ReadManifest(CancellationToken ct)
    {
        Directory.CreateDirectory(GetMediaFolder());
        if (!File.Exists(ManifestPath))
            return [];

        await using var stream = File.OpenRead(ManifestPath);
        var items = await JsonSerializer.DeserializeAsync<IReadOnlyList<MediaAssetDto>>(stream, cancellationToken: ct) ?? [];

        return items.Select(NormalizeManifestItem).ToList();
    }

    private async Task WriteManifest(IReadOnlyList<MediaAssetDto> items, CancellationToken ct)
    {
        Directory.CreateDirectory(GetMediaFolder());
        await using var stream = File.Create(ManifestPath);
        await JsonSerializer.SerializeAsync(stream, items.Select(NormalizeManifestItem).ToList(), new JsonSerializerOptions { WriteIndented = true }, ct);
    }

    private MediaAssetDto NormalizeManifestItem(MediaAssetDto item)
    {
        var storageFileName = ResolveStorageFileName(item);
        var url = item.Url.StartsWith("/api/admin/media-assets/", StringComparison.OrdinalIgnoreCase)
            ? item.Url
            : $"/api/admin/media-assets/{item.Id}/content";

        return new MediaAssetDto
        {
            Id = item.Id,
            FileName = item.FileName,
            Url = url,
            Category = item.Category,
            SizeBytes = item.SizeBytes,
            ContentType = item.ContentType,
            UploadedAtUtc = item.UploadedAtUtc,
            StorageFileName = storageFileName
        };
    }

    private static string ResolveStorageFileName(MediaAssetDto item)
    {
        var storageFileName = !string.IsNullOrWhiteSpace(item.StorageFileName)
            ? item.StorageFileName
            : Path.GetFileName(item.Url);

        return Path.GetFileName(storageFileName);
    }

    private string GetSafeMediaPath(string storageFileName)
    {
        var folder = GetMediaFolder();
        var safeFolderPrefix = folder.EndsWith(Path.DirectorySeparatorChar)
            ? folder
            : folder + Path.DirectorySeparatorChar;
        var candidate = Path.GetFullPath(Path.Combine(folder, Path.GetFileName(storageFileName)));
        if (!candidate.StartsWith(safeFolderPrefix, StringComparison.OrdinalIgnoreCase))
            throw new MarketBusinessRuleException("media.invalid_path", "Invalid media path.");

        return candidate;
    }

    private static async Task<bool> HasValidSignature(Stream content, string extension, CancellationToken ct)
    {
        var header = new byte[16];
        if (content.CanSeek)
            content.Position = 0;

        var read = await content.ReadAsync(header.AsMemory(0, header.Length), ct);

        return extension switch
        {
            ".jpg" or ".jpeg" => read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => read >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                      header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A,
            ".gif" => read >= 6 && header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46 &&
                      header[3] == 0x38 && (header[4] == 0x37 || header[4] == 0x39) && header[5] == 0x61,
            ".webp" => read >= 12 && header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                       header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50,
            ".mp4" or ".mov" => read >= 12 && header[4] == 0x66 && header[5] == 0x74 && header[6] == 0x79 && header[7] == 0x70,
            ".webm" => read >= 4 && header[0] == 0x1A && header[1] == 0x45 && header[2] == 0xDF && header[3] == 0xA3,
            _ => false
        };
    }
}
