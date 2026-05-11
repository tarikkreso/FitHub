using FitHub.Application.Modules.Catalog.Products.Commands.Create;
using FitHub.Application.Modules.Catalog.Products.Commands.Delete;
using FitHub.Application.Modules.Catalog.Products.Commands.Update;
using FitHub.Application.Modules.Catalog.Products.Queries.GetById;
using FitHub.Application.Modules.Catalog.Products.Queries.List;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(ISender sender) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<PageResult<ListProductsQueryDto>>> List([FromQuery] ListProductsQuery query, CancellationToken ct)
    {
        return Ok(await sender.Send(query, ct));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GetProductByIdQueryDto>> GetById(int id, CancellationToken ct)
    {
        return Ok(await sender.Send(new GetProductByIdQuery { Id = id }, ct));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<object>> Create(CreateProductCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateProductCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteProductCommand { Id = id }, ct);
        return NoContent();
    }
}
