using FitHub.Application.Modules.Admin.System.Processes;

namespace FitHub.Application.Modules.Admin.System.Commands.TriggerProcess;

public sealed class TriggerSystemProcessCommandHandler(
    ISystemProcessScheduler scheduler,
    IAppCurrentUser currentUser)
    : IRequestHandler<TriggerSystemProcessCommand, SystemProcessTriggerResultDto>
{
    public async Task<SystemProcessTriggerResultDto> Handle(TriggerSystemProcessCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authenticated user is required.");
        return await scheduler.TriggerAsync(request.Key, userId, currentUser.CenterId, ct)
            ?? throw new MarketNotFoundException("System process was not found.");
    }
}
