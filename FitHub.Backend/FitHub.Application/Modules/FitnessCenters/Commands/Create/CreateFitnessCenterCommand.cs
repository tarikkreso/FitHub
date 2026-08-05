namespace FitHub.Application.Modules.FitnessCenters.Commands.Create;

public sealed class CreateFitnessCenterCommand : IRequest<int>
{
    public string Name { get; init; } = string.Empty;
    public string? Location { get; init; }
    public int? Capacity { get; init; }
    public bool IsActive { get; init; } = true;
}
