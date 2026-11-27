namespace FitHub.Application.Modules.Workout.FitnessPlans.Commands.Update;

public sealed class UpdateFitnessPlanCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? Difficulty { get; init; }
    public float Price { get; init; }
    public int? DailyDurationInMinutes { get; init; }
    public int? DurationInWeeks { get; init; }
    public int FitnessPlanTypeID { get; init; }
}
