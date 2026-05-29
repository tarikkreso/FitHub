using FitHub.Application.Modules.Admin.System.Processes;

namespace FitHub.Application.Modules.Admin.System.Queries.Processes;

public sealed record GetSystemProcessesQuery : IRequest<IReadOnlyList<SystemProcessDto>>;
