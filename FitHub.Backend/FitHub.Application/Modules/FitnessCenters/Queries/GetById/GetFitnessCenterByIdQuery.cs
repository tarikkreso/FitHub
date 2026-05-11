namespace FitHub.Application.Modules.FitnessCenters.Queries.GetById;

public sealed class GetFitnessCenterByIdQuery : IRequest<GetFitnessCenterByIdQueryDto>
{
    public int Id { get; init; }
}
