using FitHub.Application.Modules.Admin.DynamicForms.Commands.Submit;
using FitHub.Application.Modules.Admin.DynamicForms.Models;
using FitHub.Application.Modules.Admin.DynamicForms.Queries.GetByKey;
using FitHub.Application.Modules.Admin.DynamicForms.Queries.List;
using FitHub.Application.Modules.Admin.DynamicForms.Queries.ListSubmissions;
using FitHub.Application.Modules.Admin.DynamicForms.Queries.SearchOptions;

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

    [HttpGet("options/{source}")]
    public async Task<ActionResult<IReadOnlyList<string>>> SearchOptions(
        string source,
        [FromQuery] string? search,
        CancellationToken ct)
    {
        return Ok(await sender.Send(new SearchDynamicFormOptionsQuery(source, search), ct));
    }

    [HttpGet("{key}/submissions")]
    public async Task<ActionResult<PageResult<DynamicFormSubmissionDto>>> ListSubmissions(
        string key,
        [FromQuery] ListDynamicFormSubmissionsQuery query,
        CancellationToken ct)
    {
        query.Key = key;
        return Ok(await sender.Send(query, ct));
    }

    [HttpPost("{key}/submissions")]
    public async Task<ActionResult<object>> Submit(string key, SubmitDynamicFormCommand command, CancellationToken ct)
    {
        command.Key = key;
        var result = await sender.Send(command, ct);
        return CreatedAtAction(nameof(ListSubmissions), new { key }, new
        {
            id = result.SubmissionId,
            result.FitnessCenterId
        });
    }
}
