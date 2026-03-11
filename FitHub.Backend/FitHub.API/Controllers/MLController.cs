using FitHub.Application.Modules.MachineLearning.Models;
using FitHub.Infrastructure.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;

namespace FitHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MLTrainingController(DatabaseContext ctx) : ControllerBase
    {
        [HttpPost("train")]
        public async Task<IActionResult> TrainModel()
        {
            var ratings = await ctx.Reviews
                .Where(r => !r.IsDeleted)
                .Select(r => new FitnessPlanRating
                {
                    UserId = r.UserID,
                    PlanId = r.FitnessPlanID,
                    Label = r.Rating
                })
                .ToListAsync();

            if (ratings.Count < 10)
                return BadRequest("Treba ti barem 10 recenzija u bazi da bi ML model imao smisla trenirati!");

            MLContext mlContext = new MLContext();

            IDataView trainingData = mlContext.Data.LoadFromEnumerable(ratings);

            var options = new Microsoft.ML.Trainers.MatrixFactorizationTrainer.Options
            {
                MatrixColumnIndexColumnName = nameof(FitnessPlanRating.UserId),
                MatrixRowIndexColumnName = nameof(FitnessPlanRating.PlanId),
                LabelColumnName = nameof(FitnessPlanRating.Label),
                NumberOfIterations = 20,
                ApproximationRank = 100
            };

            var trainerEstimator = mlContext.Recommendation().Trainers.MatrixFactorization(options);
            ITransformer model = trainerEstimator.Fit(trainingData);

            mlContext.Model.Save(model, trainingData.Schema, "FitnessRecommender.zip");

            return Ok("Model uspješno istreniran i spašen kao FitnessRecommender.zip!");
        }
    }
}
