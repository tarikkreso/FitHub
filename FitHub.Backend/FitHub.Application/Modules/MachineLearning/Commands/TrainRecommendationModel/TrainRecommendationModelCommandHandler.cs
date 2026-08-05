using FitHub.Application.Modules.MachineLearning.Models;
using Microsoft.ML;

namespace FitHub.Application.Modules.MachineLearning.Commands.TrainRecommendationModel;

public sealed class TrainRecommendationModelCommandHandler(IAppDbContext ctx)
    : IRequestHandler<TrainRecommendationModelCommand, string>
{
    public async Task<string> Handle(TrainRecommendationModelCommand request, CancellationToken ct)
    {
        var ratings = await ctx.Reviews
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .Select(x => new FitnessPlanRating
            {
                UserId = (uint)x.UserID,
                PlanId = (uint)x.FitnessPlanID,
                Label = x.Rating
            })
            .ToListAsync(ct);

        if (ratings.Count == 0)
            throw new MarketBusinessRuleException("ml.no_training_data", "No review data is available for model training.", statusCode: 409);

        var mlContext = new MLContext(seed: 1);
        var data = mlContext.Data.LoadFromEnumerable(ratings);
        var pipeline = mlContext.Transforms.Conversion.MapValueToKey("UserIdEncoded", nameof(FitnessPlanRating.UserId))
            .Append(mlContext.Transforms.Conversion.MapValueToKey("PlanIdEncoded", nameof(FitnessPlanRating.PlanId)))
            .Append(mlContext.Recommendation().Trainers.MatrixFactorization(
                labelColumnName: nameof(FitnessPlanRating.Label),
                matrixColumnIndexColumnName: "UserIdEncoded",
                matrixRowIndexColumnName: "PlanIdEncoded"));

        var model = pipeline.Fit(data);
        var path = Path.Combine(AppContext.BaseDirectory, "FitnessRecommender.zip");
        mlContext.Model.Save(model, data.Schema, path);

        return $"Model trained with {ratings.Count} ratings.";
    }
}
