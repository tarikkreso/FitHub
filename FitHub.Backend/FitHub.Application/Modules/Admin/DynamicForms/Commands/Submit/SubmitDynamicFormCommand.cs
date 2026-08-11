namespace FitHub.Application.Modules.Admin.DynamicForms.Commands.Submit;

public sealed class SubmitDynamicFormCommand : IRequest<SubmitDynamicFormResultDto>
{
    public string Key { get; set; } = string.Empty;
    public Dictionary<string, string?> Values { get; set; } = [];
}

/// <summary>
/// Keeps the generic submission identifier while exposing the real domain record
/// created by a form when that form is connected to an application workflow.
/// </summary>
public sealed record SubmitDynamicFormResultDto(int SubmissionId, int? FitnessCenterId = null);
