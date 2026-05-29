using FitHub.Application.Modules.Admin.System.Processes;

namespace FitHub.Application.Modules.Admin.System.Queries.Processes;

public sealed class GetSystemProcessesQueryHandler(ISystemProcessScheduler scheduler)
    : IRequestHandler<GetSystemProcessesQuery, IReadOnlyList<SystemProcessDto>>
{
    public Task<IReadOnlyList<SystemProcessDto>> Handle(GetSystemProcessesQuery request, CancellationToken ct)
    {
        return Task.FromResult(scheduler.GetProcesses());
    }
}
