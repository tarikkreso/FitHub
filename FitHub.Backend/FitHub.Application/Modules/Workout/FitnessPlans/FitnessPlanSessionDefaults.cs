using FitHub.Domain.Entities.Training;

namespace FitHub.Application.Modules.Workout.FitnessPlans;

public static class FitnessPlanSessionDefaults
{
    private static readonly string[] Focus =
    [
        "Foundations and technique",
        "Building volume",
        "Strength and endurance",
        "Intensity and progression",
        "Peak week and recovery"
    ];

    public static List<FitnessPlanSessions> Create(string planTitle, int? durationInWeeks)
    {
        var weeks = Math.Clamp(durationInWeeks ?? 4, 1, 12);

        return Enumerable.Range(1, weeks)
            .Select(week => new FitnessPlanSessions
            {
                PlanID = 0,
                WeekNumber = week,
                Title = $"Week {week}: {Focus[(week - 1) % Focus.Length]}",
                Content =
                    $"{planTitle} – week {week}. Warm up for 10 minutes, complete the main workout of the day " +
                    "and finish with 5 minutes of stretching. Track your sets, repetitions and how you feel after each session.",
                IsPreview = week == 1,
                IsDeleted = false
            })
            .ToList();
    }
}
