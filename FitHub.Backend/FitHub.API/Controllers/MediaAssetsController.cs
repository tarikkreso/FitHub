using System.Text.Json;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/admin/media-assets")]
[Authorize(Roles = "Admin")]
public sealed class MediaAssetsController(IWebHostEnvironment env, IConfiguration config) : ControllerBase
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif", ".mp4", ".webm", ".mov"];

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MediaAssetDto>>> List(CancellationToken ct)
    {
        return Ok(await ReadManifest(ct));
    }

    [HttpPost]
    [RequestSizeLimit(100_000_000)]
    public async Task<ActionResult<MediaAssetDto>> Upload([FromForm] IFormFile file, [FromForm] string? category, CancellationToken ct)
    {
        if (file.Length == 0)
            return BadRequest("File is empty.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            return BadRequest("Only image and video files are allowed.");

        var folder = GetMediaFolder();
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(folder, fileName);
        await using (var stream = System.IO.File.Create(fullPath))
            await file.CopyToAsync(stream, ct);

        var items = (await ReadManifest(ct)).ToList();
        var item = new MediaAssetDto
        {
            Id = Guid.NewGuid().ToString("N"),
            FileName = file.FileName,
            Url = $"/uploads/media/{fileName}",
            Category = string.IsNullOrWhiteSpace(category) ? "General" : category.Trim(),
            SizeBytes = file.Length,
            ContentType = file.ContentType,
            UploadedAtUtc = DateTime.UtcNow
        };

        items.Insert(0, item);
        await WriteManifest(items, ct);
        return Ok(item);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        var items = (await ReadManifest(ct)).ToList();
        var item = items.FirstOrDefault(x => x.Id == id);
        if (item is null)
            return NotFound();

        items.Remove(item);
        var filePath = Path.Combine(GetMediaFolder(), Path.GetFileName(item.Url));
        if (System.IO.File.Exists(filePath))
            System.IO.File.Delete(filePath);

        await WriteManifest(items, ct);
        return NoContent();
    }

    private string GetMediaFolder()
    {
        var configured = config["Media:UploadPath"];
        return string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot"), "uploads", "media")
            : Path.GetFullPath(configured);
    }

    private string ManifestPath => Path.Combine(GetMediaFolder(), "manifest.json");

    private async Task<IReadOnlyList<MediaAssetDto>> ReadManifest(CancellationToken ct)
    {
        Directory.CreateDirectory(GetMediaFolder());
        if (!System.IO.File.Exists(ManifestPath))
            return [];

        await using var stream = System.IO.File.OpenRead(ManifestPath);
        return await JsonSerializer.DeserializeAsync<IReadOnlyList<MediaAssetDto>>(stream, cancellationToken: ct) ?? [];
    }

    private async Task WriteManifest(IReadOnlyList<MediaAssetDto> items, CancellationToken ct)
    {
        Directory.CreateDirectory(GetMediaFolder());
        await using var stream = System.IO.File.Create(ManifestPath);
        await JsonSerializer.SerializeAsync(stream, items, new JsonSerializerOptions { WriteIndented = true }, ct);
    }
}

public sealed class MediaAssetDto
{
    public string Id { get; init; } = string.Empty;
    public string FileName { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public long SizeBytes { get; init; }
    public string ContentType { get; init; } = string.Empty;
    public DateTime UploadedAtUtc { get; init; }
}
