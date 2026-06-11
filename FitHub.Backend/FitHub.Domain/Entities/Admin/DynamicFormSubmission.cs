using FitHub.Domain.Common;
using FitHub.Domain.Entities.Identity;

namespace FitHub.Domain.Entities.Admin;

public sealed class DynamicFormSubmission : BaseEntity
{
    public string FormKey { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = "{}";
    public string Summary { get; set; } = string.Empty;
    public int SubmittedByUserId { get; set; }
    public Users SubmittedByUser { get; set; } = null!;
}
