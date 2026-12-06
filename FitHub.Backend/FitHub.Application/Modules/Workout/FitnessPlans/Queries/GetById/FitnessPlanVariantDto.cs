namespace FitHub.Application.Modules.Workout.FitnessPlans.Queries.GetById;

public sealed class FitnessPlanVariantDto
{
    public int VariantID { get; init; }
    public string Name { get; init; } = string.Empty;
    public int DurationInWeeks { get; init; }
    public decimal Price { get; init; }
}
