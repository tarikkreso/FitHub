using FitHub.Application.Modules.Admin.MediaAssets.Commands.Delete;
using FitHub.Application.Modules.Admin.MediaAssets.Commands.Upload;
using FitHub.Application.Modules.Admin.MediaAssets.Models;
using FitHub.Application.Modules.Admin.MediaAssets.Queries.Content;
using FitHub.Application.Modules.Admin.MediaAssets.Queries.List;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/admin/media-assets")]
[Authorize(Roles = "Admin")]
public sealed class MediaAssetsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MediaAssetDto>>> List(CancellationToken ct)
    {
        return Ok(await sender.Send(new ListMediaAssetsQuery(), ct));
    }

    [HttpGet("{id}/content")]
    public async Task<IActionResult> Content(string id, CancellationToken ct)
    {
        var content = await sender.Send(new GetMediaAssetContentQuery(id), ct);
        return File(content.Content, content.ContentType, content.FileName);
    }

    [HttpPost]
    public async Task<ActionResult<MediaAssetDto>> Upload([FromForm] IFormFile file, [FromForm] string? category, CancellationToken ct)
    {
        if (file is null)
            return BadRequest("File is required.");

        await using var stream = file.OpenReadStream();
        var asset = await sender.Send(new UploadMediaAssetCommand(
            stream,
            file.FileName,
            file.ContentType,
            file.Length,
            category), ct);

        return Ok(asset);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        await sender.Send(new DeleteMediaAssetCommand(id), ct);
        return NoContent();
    }
}
