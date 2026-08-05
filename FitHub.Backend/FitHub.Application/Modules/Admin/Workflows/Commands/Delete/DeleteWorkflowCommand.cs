namespace FitHub.Application.Modules.Admin.Workflows.Commands.Delete;

public sealed class DeleteWorkflowCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
}
