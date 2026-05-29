namespace FitHub.Application.Modules.Payments.Commands.HandleStripeWebhook;

public sealed record HandleStripeWebhookCommand(string Payload, string Signature) : IRequest<Unit>;
