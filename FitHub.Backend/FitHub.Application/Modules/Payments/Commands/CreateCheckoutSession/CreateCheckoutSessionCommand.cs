namespace FitHub.Application.Modules.Payments.Commands.CreateCheckoutSession;

public sealed record CreateCheckoutSessionCommand(int OrderId) : IRequest<CreateCheckoutSessionDto>;

public sealed record CreateCheckoutSessionDto(string SessionId, string Url);
