using FitHub.Domain.Entities.Training;

namespace FitHub.Application.Modules.Workout.FitnessPlans;

public static class FitnessPlanVariantDefaults
{
    public static List<FitnessPlanVariants> Create(float basePrice)
    {
        var price = (decimal)basePrice;

        return
        [
            NewVariant("4 weeks", 4, price),
            NewVariant("8 weeks", 8, Math.Round(price * 1.8m, 2)),
            NewVariant("12 weeks", 12, Math.Round(price * 2.5m, 2))
        ];
    }

    private static FitnessPlanVariants NewVariant(string name, int weeks, decimal price) => new()
    {
        PlanID = 0,
        Name = name,
        DurationInWeeks = weeks,
        Price = price,
        IsDeleted = false
    };
}
