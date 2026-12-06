using FitHub.Application.Modules.Training.ProgressPhotos.Commands.Delete;
using FitHub.Application.Modules.Training.ProgressPhotos.Commands.Update;
using FitHub.Application.Modules.Training.ProgressPhotos.Commands.Upload;
using FitHub.Application.Modules.Training.ProgressPhotos.Queries.Content;
using FitHub.Application.Modules.Training.ProgressPhotos.Queries.List;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ProgressPhotosController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PageResult<ProgressPhotoDto>>> GetMyPhotos([FromQuery] ListMyProgressPhotosQuery query, CancellationToken ct)
    {
        return Ok(await sender.Send(query, ct));
    }

    [HttpGet("{id:int}/content")]
    public async Task<IActionResult> Content(int id, CancellationToken ct)
    {
        var content = await sender.Send(new GetProgressPhotoContentQuery { Id = id }, ct);
        return File(content.Content, content.ContentType, content.FileName);
    }

    [HttpPost]
    public async Task<ActionResult<object>> Upload(
        IFormFile file,
        [FromForm] DateTime takenAt,
        [FromForm] string pose,
        [FromForm] decimal? weightKg,
        [FromForm] string? note,
        CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        var id = await sender.Send(new UploadProgressPhotoCommand
        {
            Content = stream,
            FileName = file.FileName,
            ContentType = file.ContentType,
            SizeBytes = file.Length,
            TakenAt = takenAt,
            Pose = pose,
            WeightKg = weightKg,
            Note = note
        }, ct);

        return Ok(new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateProgressPhotoCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteProgressPhotoCommand { Id = id }, ct);
        return NoContent();
    }
}
