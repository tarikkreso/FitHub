using FitHub.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;

namespace FitHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IAppDbContext _context;
        private readonly IConfiguration _configuration;
        private CancellationToken ct;

        public PaymentController(IAppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("create-checkout-session")]
        public async Task<IActionResult> CreateCheckoutSession([FromBody] int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.FitnessPlan)
                .FirstOrDefaultAsync(o => o.OrderID == orderId);

            if (order == null) return NotFound("Narudžba nije pronađena.");

            var lineItems = new List<SessionLineItemOptions>();

            foreach (var item in order.Items)
            {
                lineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(item.Price * 100),
                        Currency = "bam",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.FitnessPlan?.Title ?? "Fitness Plan",
                        },
                    },
                    Quantity = item.Quantity,
                });
            }

            var domain = "http://localhost:4200";
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = lineItems,
                Mode = "payment",
                SuccessUrl = $"{domain}/order-success/{order.OrderID}",
                CancelUrl = domain + "/cart",
                Metadata = new Dictionary<string, string>
            {
                { "order_id", order.OrderID.ToString() }
            }
            };
            
            var service = new SessionService();
            Session session = await service.CreateAsync(options);

            return Ok(new { sessionId = session.Id, url = session.Url });
        }
    

        [HttpPost("webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> StripeWebhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

            string endpointSecret = _configuration["Stripe:WebhookSecret"];

            try
            {
                var stripeEvent = EventUtility.ConstructEvent(json, Request.Headers["Stripe-Signature"], endpointSecret);

                if (stripeEvent.Type == "checkout.session.completed")
                {
                    var session = stripeEvent.Data.Object as Session;

                    if (session.Metadata.TryGetValue("order_id", out string orderIdString) && int.TryParse(orderIdString, out int orderId))
                    {
                        var order = await _context.Orders.FindAsync(orderId);
                        if (order != null)
                        {
                            order.Status = "Paid";
                            order.PaidAtUtc = DateTime.UtcNow;
                            await _context.SaveChangesAsync(ct);

                            Console.WriteLine($"Narudžba {orderId} uspješno plaćena!");
                        }
                    }
                }

                return Ok();
            }
            catch (StripeException e)
            {
                return BadRequest();
            }
        }
    }
}
