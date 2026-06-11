using FitHub.Application.Modules.Admin.DynamicForms.Models;

namespace FitHub.Application.Modules.Admin.DynamicForms.Queries.ListSubmissions;

public sealed class ListDynamicFormSubmissionsQuery : BasePagedQuery<DynamicFormSubmissionDto>
{
    public string Key { get; set; } = string.Empty;
}
