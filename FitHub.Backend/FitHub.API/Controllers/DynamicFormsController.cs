using FitHub.Application.Modules.Admin.DynamicForms.Models;
using FitHub.Application.Modules.Admin.DynamicForms.Queries.GetByKey;
using FitHub.Application.Modules.Admin.DynamicForms.Queries.List;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/admin/dynamic-forms")]
[Authorize(Roles = "Admin")]
public sealed class DynamicFormsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DynamicFormSummaryDto>>> List(CancellationToken ct)
    {
        return Ok(await sender.Send(new ListDynamicFormsQuery(), ct));
    }

    [HttpGet("{key}")]
    public async Task<ActionResult<DynamicFormDefinitionDto>> Get(string key, CancellationToken ct)
    {
        return Ok(await sender.Send(new GetDynamicFormByKeyQuery(key), ct));
    }
}
