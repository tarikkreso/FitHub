namespace FitHub.Application.Modules.Workout.Exercises.Commands.Update;

public sealed class UpdateExerciseCommandHandler(IAppDbContext ctx) : IRequestHandler<UpdateExerciseCommand>
{
    public async Task Handle(UpdateExerciseCommand request, CancellationToken ct)
    {
        var entity = await ctx.Exercises.FirstOrDefaultAsync(x => x.ExerciseID == request.Id && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException($"Exercise (ID={request.Id}) doesn't exist.");

        entity.Title = request.Title.Trim();
        entity.Description = NormalizeOptional(request.Description);
        entity.ImageURL = NormalizeOptional(request.ImageURL);
        entity.VideoURL = NormalizeOptional(request.VideoURL);

        await ctx.SaveChangesAsync(ct);
    }

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
