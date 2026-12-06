using FitHub.Domain.Entities.Store;
using Microsoft.Extensions.Configuration;
using Stripe.Checkout;

namespace FitHub.Application.Modules.Payments.Commands.CreateCheckoutSession;

public sealed class CreateCheckoutSessionCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    IConfiguration configuration)
    : IRequestHandler<CreateCheckoutSessionCommand, CreateCheckoutSessionDto>
{
    public async Task<CreateCheckoutSessionDto> Handle(CreateCheckoutSessionCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authenticated user is required.");

        var order = await ctx.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.FitnessPlan)
            .FirstOrDefaultAsync(o => o.OrderID == request.OrderId && !o.IsDeleted, ct)
            ?? throw new MarketNotFoundException("Order not found.");

        if (order.UserID != userId)
            throw new MarketUnauthorizedException("You are not allowed to pay this order.");

        if (order.Status != OrderStatuses.Draft)
            throw new MarketBusinessRuleException(
                "payment.order_not_payable",
                $"Order is not payable in its current state ({order.Status}).",
                statusCode: 409);

        if (order.Items.Count == 0)
            throw new MarketBusinessRuleException("payment.empty_order", "Order has no payable items.", statusCode: 400);

        var hasActiveSession = await ctx.Payments
            .AnyAsync(p => p.OrderID == order.OrderID && p.Status == "Initiated", ct);
        if (hasActiveSession)
            throw new MarketBusinessRuleException(
                "payment.session_in_progress",
                "A payment session is already in progress for this order.",
                statusCode: 409);

        var lineItems = order.Items.Select(item => new SessionLineItemOptions
        {
            PriceData = new SessionLineItemPriceDataOptions
            {
                UnitAmount = (long)Math.Round(item.Price * 100, MidpointRounding.AwayFromZero),
                Currency = "bam",
                ProductData = new SessionLineItemPriceDataProductDataOptions
                {
                    Name = (item.FitnessPlan?.Title ?? "Fitness Plan") + (item.VariantName != null ? " - " + item.VariantName : "")
                }
            },
            Quantity = item.Quantity
        }).ToList();

        var domain = configuration["FrontendUrl"] ?? "http://localhost:4200";
        var options = new SessionCreateOptions
        {
            LineItems = lineItems,
            Mode = "payment",
            SuccessUrl = $"{domain}/order-success/{order.OrderID}",
            CancelUrl = $"{domain}/cart",
            Metadata = new Dictionary<string, string>
            {
                { "order_id", order.OrderID.ToString() }
            }
        };

        var session = await new SessionService().CreateAsync(options, cancellationToken: ct);

        ctx.Payments.Add(new Payment
        {
            OrderID = order.OrderID,
            Order = order,
            StripeSessionId = session.Id,
            Amount = order.TotalAmount,
            Status = "Initiated",
            CreatedAtUtc = DateTime.UtcNow
        });

        await ctx.SaveChangesAsync(ct);
        return new CreateCheckoutSessionDto(session.Id, session.Url);
    }
}
