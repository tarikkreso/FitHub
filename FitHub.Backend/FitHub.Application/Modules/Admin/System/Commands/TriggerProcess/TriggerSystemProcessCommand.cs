using FitHub.Application.Modules.Admin.System.Processes;

namespace FitHub.Application.Modules.Admin.System.Commands.TriggerProcess;

public sealed record TriggerSystemProcessCommand(string Key) : IRequest<SystemProcessTriggerResultDto>;
