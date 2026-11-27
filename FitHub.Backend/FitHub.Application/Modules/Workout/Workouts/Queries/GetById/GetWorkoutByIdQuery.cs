namespace FitHub.Application.Modules.Workout.Workouts.Queries.GetById;

public sealed class GetWorkoutByIdQuery : IRequest<GetWorkoutByIdQueryDto>
{
    public int Id { get; init; }
}
