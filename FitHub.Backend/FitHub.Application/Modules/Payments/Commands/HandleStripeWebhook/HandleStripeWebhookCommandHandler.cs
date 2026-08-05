using Microsoft.Extensions.Configuration;
using Stripe;
using Stripe.Checkout;

namespace FitHub.Application.Modules.Payments.Commands.HandleStripeWebhook;

public sealed class HandleStripeWebhookCommandHandler(IAppDbContext ctx, IConfiguration configuration)
    : IRequestHandler<HandleStripeWebhookCommand, Unit>
{
    public async Task<Unit> Handle(HandleStripeWebhookCommand request, CancellationToken ct)
    {
        var webhookSecret = configuration["Stripe:WebhookSecret"];
        if (string.IsNullOrWhiteSpace(webhookSecret))
            // Server misconfiguration, not something the caller (Stripe) can fix — must
            // surface as 500, not a 4xx business-rule response.
            throw new InvalidOperationException("Stripe webhook secret is not configured.");

        var stripeEvent = EventUtility.ConstructEvent(request.Payload, request.Signature, webhookSecret);

        if (stripeEvent.Type == "checkout.session.completed" &&
            stripeEvent.Data.Object is Session completedSession)
        {
            await MarkPaymentAsync(completedSession, "Paid", ct);
        }
        else if (stripeEvent.Type == "checkout.session.expired" &&
                 stripeEvent.Data.Object is Session expiredSession)
        {
            await MarkPaymentAsync(expiredSession, "Expired", ct);
        }

        return Unit.Value;
    }

    private async Task MarkPaymentAsync(Session session, string status, CancellationToken ct)
    {
        var payment = await ctx.Payments.FirstOrDefaultAsync(p => p.StripeSessionId == session.Id, ct);
        if (payment is null)
            return;

        payment.Status = status;

        var order = await ctx.Orders.FirstOrDefaultAsync(o => o.OrderID == payment.OrderID && !o.IsDeleted, ct);
        if (order is not null && status == "Paid")
            order.Status = "Paid";

        await ctx.SaveChangesAsync(ct);
    }
}
