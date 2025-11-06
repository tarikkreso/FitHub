using FitHub.Application.Common;
using MediatR;

namespace FitHub.Application.Modules.Workout.FitnessPlans.Queries.List;

public sealed class ListFitnessPlansQuery : BasePagedQuery<ListFitnessPlansQueryDto>
{
    public string? Search { get; set; }
    public int? CenterID { get; set; }
}
