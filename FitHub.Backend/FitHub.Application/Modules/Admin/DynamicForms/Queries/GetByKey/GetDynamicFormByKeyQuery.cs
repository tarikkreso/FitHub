using FitHub.Application.Modules.Admin.DynamicForms.Models;

namespace FitHub.Application.Modules.Admin.DynamicForms.Queries.GetByKey;

public sealed record GetDynamicFormByKeyQuery(string Key) : IRequest<DynamicFormDefinitionDto>;
