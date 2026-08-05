namespace FitHub.Application.Modules.FitnessCenters.Queries.GetById;

public sealed class GetFitnessCenterByIdQueryDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Location { get; init; }
    public int? Capacity { get; init; }
    public bool IsActive { get; init; }
}
