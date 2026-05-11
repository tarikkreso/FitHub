namespace FitHub.Application.Modules.FitnessCenters.Commands.Delete;

public sealed class DeleteFitnessCenterCommand : IRequest
{
    public int Id { get; init; }
}
