using FitHub.Application.Modules.Cart.Commands.AddToCart;
using FitHub.Application.Modules.Cart.Commands.DeleteFromCart;
using FitHub.Application.Modules.Cart.Queries.GetMyCart;
using FitHub.Application.Modules.Orders.Commands.Create;
using FitHub.Application.Modules.Orders.Commands.Delete;
using FitHub.Application.Modules.Orders.Commands.Update;
using FitHub.Application.Modules.Orders.Queries.GetById;
using FitHub.Application.Modules.Orders.Queries.List;
using Microsoft.AspNetCore.Mvc;

namespace FitHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController(ISender sender) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<int>> AddToCart(AddToCartCommand command, CancellationToken ct)
        {
            int id = await sender.Send(command, ct);

            return Ok(new { id });
        }

        [HttpGet]
        public async Task<ActionResult<PageResult<GetMyCartQueryDto>>> GetMyCart([FromQuery] GetMyCartQuery query, CancellationToken ct)
        {
            var result = await sender.Send(query, ct);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> RemoveFromCart(int id, CancellationToken ct)
        {
            await sender.Send(new DeleteFromCartCommand { CartItemID = id }, ct);
            return NoContent();
        }

    }
}
