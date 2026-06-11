namespace FitHub.Application.Modules.Admin.DynamicForms.Commands.Submit;

public sealed class SubmitDynamicFormCommand : IRequest<int>
{
    public string Key { get; set; } = string.Empty;
    public Dictionary<string, string?> Values { get; set; } = [];
}
