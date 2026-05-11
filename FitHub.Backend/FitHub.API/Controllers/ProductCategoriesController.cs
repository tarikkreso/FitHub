using FitHub.Application.Modules.Catalog.ProductCategories.Commands.Create;
using FitHub.Application.Modules.Catalog.ProductCategories.Commands.Delete;
using FitHub.Application.Modules.Catalog.ProductCategories.Commands.Status.Disable;
using FitHub.Application.Modules.Catalog.ProductCategories.Commands.Status.Enable;
using FitHub.Application.Modules.Catalog.ProductCategories.Commands.Update;
using FitHub.Application.Modules.Catalog.ProductCategories.Queries.GetById;
using FitHub.Application.Modules.Catalog.ProductCategories.Queries.List;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductCategoriesController(ISender sender) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<PageResult<ListProductCategoriesQueryDto>>> List([FromQuery] ListProductCategoriesQuery query, CancellationToken ct)
    {
        return Ok(await sender.Send(query, ct));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GetProductCategoryByIdQueryDto>> GetById(int id, CancellationToken ct)
    {
        return Ok(await sender.Send(new GetProductCategoryByIdQuery { Id = id }, ct));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<object>> Create(CreateProductCategoryCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateProductCategoryCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}/enable")]
    public async Task<IActionResult> Enable(int id, CancellationToken ct)
    {
        await sender.Send(new EnableProductCategoryCommand { Id = id }, ct);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}/disable")]
    public async Task<IActionResult> Disable(int id, CancellationToken ct)
    {
        await sender.Send(new DisableProductCategoryCommand { Id = id }, ct);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteProductCategoryCommand { Id = id }, ct);
        return NoContent();
    }
}
