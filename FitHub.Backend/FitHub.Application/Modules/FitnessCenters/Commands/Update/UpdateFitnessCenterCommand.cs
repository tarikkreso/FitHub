namespace FitHub.Application.Modules.FitnessCenters.Commands.Update;

public sealed class UpdateFitnessCenterCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Name { get; init; } = string.Empty;
    public string? Location { get; init; }
    public int? Capacity { get; init; }
    public bool IsActive { get; init; } = true;
}
