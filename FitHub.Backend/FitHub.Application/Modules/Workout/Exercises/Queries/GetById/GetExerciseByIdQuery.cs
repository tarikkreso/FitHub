namespace FitHub.Application.Modules.Workout.Exercises.Queries.GetById;

public sealed class GetExerciseByIdQuery : IRequest<GetExerciseByIdQueryDto>
{
    public int Id { get; init; }
}
