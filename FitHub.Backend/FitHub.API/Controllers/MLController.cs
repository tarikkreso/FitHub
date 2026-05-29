using FitHub.Application.Modules.MachineLearning.Commands.TrainRecommendationModel;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public sealed class MLTrainingController(ISender sender) : ControllerBase
{
    [HttpPost("train")]
    public async Task<IActionResult> TrainModel(CancellationToken ct)
    {
        return Ok(await sender.Send(new TrainRecommendationModelCommand(), ct));
    }
}
