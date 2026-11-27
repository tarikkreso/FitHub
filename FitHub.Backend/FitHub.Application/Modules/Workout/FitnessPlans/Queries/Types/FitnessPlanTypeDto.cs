namespace FitHub.Application.Modules.Workout.FitnessPlans.Queries.Types;

public sealed class FitnessPlanTypeDto
{
    public int TypeID { get; init; }
    public string Title { get; init; } = string.Empty;
}
