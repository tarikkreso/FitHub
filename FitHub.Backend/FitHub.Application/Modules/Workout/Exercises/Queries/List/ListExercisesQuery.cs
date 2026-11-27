namespace FitHub.Application.Modules.Workout.Exercises.Queries.List;

public sealed class ListExercisesQuery : BasePagedQuery<ListExercisesQueryDto>
{
    /// <summary>Free-text match over title and description.</summary>
    public string? Search { get; init; }

    /// <summary>Filter by fitness center.</summary>
    public int? CenterID { get; init; }

    /// <summary>Filter by trainer (author).</summary>
    public int? UserID { get; init; }

    public bool? HasImage { get; init; }

    public bool? HasVideo { get; init; }

    public string? SortBy { get; init; }
}
