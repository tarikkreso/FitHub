using FitHub.Application.Common.Exceptions;
using FitHub.Application.Modules.Admin.MediaAssets.Models;
using FitHub.Application.Modules.Admin.MediaAssets.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;
using System.Text.Json;

namespace FitHub.Infrastructure.Common;

public sealed class LocalMediaAssetStorage(IConfiguration config, IHostEnvironment env) : IMediaAssetStorage
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif", ".mp4", ".webm"];

    // QuickTime (.mov) is deliberately not supported: legacy QuickTime files start with a
    // 'wide'/'mdat'/'moov'/'free'/'skip' atom rather than the ISO-BMFF 'ftyp' box, so they
    // cannot be validated with the same magic-byte check as .mp4.
    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "image/webp",
        "image/gif",
        "video/mp4",
        "video/webm"
    };

    /// <summary>Human-readable list of accepted formats, used in validation messages.</summary>
    private const string SupportedFormats = "JPG, PNG, WebP, GIF, MP4 and WebM";

    private const long DefaultMaxUploadBytes = 100_000_000;

    private static readonly string[] OptimizableImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private const int DefaultOptimizeMaxDimension = 1920;
    private const int DefaultOptimizeJpegQuality = 80;

    // This class is registered Scoped (a new instance per request), so the lock guarding
    // manifest.json's read-modify-write sequence must be static to actually serialize
    // concurrent requests. Without it, an Upload/Delete racing a running Optimize could
    // write back a manifest that silently drops the concurrent change (whichever writer
    // finishes last wins, using a view of the manifest read before the other's change).
    private static readonly SemaphoreSlim ManifestLock = new(1, 1);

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
            throw new MarketBusinessRuleException("media.empty_file", "File is empty.", statusCode: 400);

        var maxUploadBytes = config.GetValue<long?>("Media:MaxUploadBytes") ?? DefaultMaxUploadBytes;
        if (sizeBytes > maxUploadBytes)
            throw new MarketBusinessRuleException("media.file_too_large", "File exceeds the configured upload limit.", statusCode: 413);

        var originalFileName = Path.GetFileName(fileName);
        var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            throw new MarketBusinessRuleException(
                "media.invalid_extension",
                $"'{extension}' files are not supported. Supported formats: {SupportedFormats}.",
                statusCode: 400);

        // Kept separate from the signature check so the caller can tell a wrong-format upload
        // apart from a file whose bytes do not match the extension it claims.
        if (!AllowedContentTypes.Contains(contentType))
            throw new MarketBusinessRuleException(
                "media.invalid_content_type",
                $"Content type '{contentType}' is not supported. Supported formats: {SupportedFormats}.",
                statusCode: 400);

        if (!await HasValidSignature(content, extension, ct))
            throw new MarketBusinessRuleException(
                "media.invalid_signature",
                $"The file contents do not match a valid {extension.TrimStart('.').ToUpperInvariant()} file.",
                statusCode: 400);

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

        await ManifestLock.WaitAsync(ct);
        try
        {
            var items = (await ReadManifest(ct)).ToList();
            items.Insert(0, item);
            await WriteManifest(items, ct);
        }
        finally
        {
            ManifestLock.Release();
        }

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
        await ManifestLock.WaitAsync(ct);
        try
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
        finally
        {
            ManifestLock.Release();
        }
    }

    public async Task<MediaOptimizationResultDto> OptimizeAsync(CancellationToken ct)
    {
        // Held for the whole pass (including per-file re-encoding) rather than just the
        // manifest read/write, so a concurrent Upload/Delete can never be silently
        // overwritten by the manifest this method eventually writes back. Uploads/deletes
        // block for the duration of an optimize run; acceptable for an admin-triggered,
        // infrequent background process.
        await ManifestLock.WaitAsync(ct);
        try
        {
            return await OptimizeCoreAsync(ct);
        }
        finally
        {
            ManifestLock.Release();
        }
    }

    private async Task<MediaOptimizationResultDto> OptimizeCoreAsync(CancellationToken ct)
    {
        var maxDimension = config.GetValue<int?>("Media:OptimizeMaxDimension") ?? DefaultOptimizeMaxDimension;
        var quality = config.GetValue<int?>("Media:OptimizeJpegQuality") ?? DefaultOptimizeJpegQuality;

        var items = (await ReadManifest(ct)).ToList();
        var kept = new List<MediaAssetDto>(items.Count);

        var inspected = 0;
        var optimized = 0;
        var metadataFixed = 0;
        var missingRemoved = 0;
        long bytesSaved = 0;

        foreach (var item in items)
        {
            ct.ThrowIfCancellationRequested();
            inspected++;

            var storageFileName = ResolveStorageFileName(item);
            var fullPath = GetSafeMediaPath(storageFileName);

            // Drop manifest rows whose file no longer exists on disk.
            if (!File.Exists(fullPath))
            {
                missingRemoved++;
                continue;
            }

            var sizeBefore = new FileInfo(fullPath).Length;

            if (IsOptimizableImage(Path.GetExtension(storageFileName)))
            {
                if (await TryReencodeAsync(fullPath, maxDimension, quality, ct))
                    optimized++;
            }

            var sizeAfter = new FileInfo(fullPath).Length;
            if (sizeAfter < sizeBefore)
                bytesSaved += sizeBefore - sizeAfter;

            // Keep the recorded size in sync with the actual file.
            if (item.SizeBytes != sizeAfter)
            {
                metadataFixed++;
                kept.Add(new MediaAssetDto
                {
                    Id = item.Id,
                    FileName = item.FileName,
                    Url = item.Url,
                    Category = item.Category,
                    SizeBytes = sizeAfter,
                    ContentType = item.ContentType,
                    UploadedAtUtc = item.UploadedAtUtc,
                    StorageFileName = storageFileName
                });
                continue;
            }

            kept.Add(item);
        }

        if (optimized > 0 || metadataFixed > 0 || missingRemoved > 0)
            await WriteManifest(kept, ct);

        return new MediaOptimizationResultDto(inspected, optimized, metadataFixed, missingRemoved, bytesSaved);
    }

    private static bool IsOptimizableImage(string extension) =>
        OptimizableImageExtensions.Contains(extension.ToLowerInvariant());

    /// <summary>
    /// Downscales an image that exceeds <paramref name="maxDimension"/> and re-encodes it.
    /// Returns true when the file on disk was actually replaced with a smaller one.
    /// </summary>
    private static async Task<bool> TryReencodeAsync(string fullPath, int maxDimension, int quality, CancellationToken ct)
    {
        using var image = await Image.LoadAsync(fullPath, ct);

        var longestSide = Math.Max(image.Width, image.Height);
        if (longestSide <= maxDimension)
            return false;

        var scale = (double)maxDimension / longestSide;
        var width = Math.Max(1, (int)Math.Round(image.Width * scale));
        var height = Math.Max(1, (int)Math.Round(image.Height * scale));

        image.Mutate(x => x.Resize(width, height));

        var extension = Path.GetExtension(fullPath).ToLowerInvariant();
        var tempPath = fullPath + ".optimizing";

        await using (var output = File.Create(tempPath))
        {
            switch (extension)
            {
                case ".png":
                    await image.SaveAsPngAsync(output, ct);
                    break;
                case ".webp":
                    await image.SaveAsWebpAsync(output, ct);
                    break;
                default:
                    await image.SaveAsJpegAsync(output, new JpegEncoder { Quality = quality }, ct);
                    break;
            }
        }

        // Only replace the original if the rewrite actually saved space.
        if (new FileInfo(tempPath).Length >= new FileInfo(fullPath).Length)
        {
            File.Delete(tempPath);
            return false;
        }

        File.Move(tempPath, fullPath, overwrite: true);
        return true;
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
            throw new MarketBusinessRuleException("media.invalid_path", "Invalid media path.", statusCode: 400);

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
            ".mp4" => read >= 8 && header[4] == 0x66 && header[5] == 0x74 && header[6] == 0x79 && header[7] == 0x70,
            ".webm" => read >= 4 && header[0] == 0x1A && header[1] == 0x45 && header[2] == 0xDF && header[3] == 0xA3,
            _ => false
        };
    }
}
