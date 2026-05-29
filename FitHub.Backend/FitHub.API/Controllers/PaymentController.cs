using FitHub.Application.Modules.Payments.Commands.CreateCheckoutSession;
using FitHub.Application.Modules.Payments.Commands.HandleStripeWebhook;

namespace FitHub.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public sealed class PaymentController(ISender sender) : ControllerBase
{
    [HttpPost("create-checkout-session")]
    public async Task<ActionResult<CreateCheckoutSessionDto>> CreateCheckoutSession([FromBody] int orderId, CancellationToken ct)
    {
        return Ok(await sender.Send(new CreateCheckoutSessionCommand(orderId), ct));
    }

    [HttpPost("webhook")]
    [AllowAnonymous]
    public async Task<IActionResult> StripeWebhook(CancellationToken ct)
    {
        var payload = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync(ct);
        var signature = Request.Headers["Stripe-Signature"].ToString();
        await sender.Send(new HandleStripeWebhookCommand(payload, signature), ct);
        return Ok();
    }
}
