namespace FitHub.Application.Modules.Admin.Workflows.Commands.ToggleStatus;

public sealed class ToggleWorkflowStatusCommand : IRequest<bool>
{
    [JsonIgnore]
    public int Id { get; set; }
}
