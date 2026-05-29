using FitHub.Application.Modules.Admin.DynamicForms.Models;

namespace FitHub.Application.Modules.Admin.DynamicForms.Queries.List;

public sealed record ListDynamicFormsQuery : IRequest<IReadOnlyList<DynamicFormSummaryDto>>;
