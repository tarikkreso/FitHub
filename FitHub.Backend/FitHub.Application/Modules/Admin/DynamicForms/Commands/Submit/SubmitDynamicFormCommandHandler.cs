using System.Text.Json;
using FitHub.Application.Modules.Admin.DynamicForms;
using FitHub.Application.Modules.Admin.DynamicForms.Models;
using FitHub.Domain.Entities.Admin;

namespace FitHub.Application.Modules.Admin.DynamicForms.Commands.Submit;

public sealed class SubmitDynamicFormCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    TimeProvider clock,
    IDynamicFormCatalog catalog)
    : IRequestHandler<SubmitDynamicFormCommand, SubmitDynamicFormResultDto>
{
    public async Task<SubmitDynamicFormResultDto> Handle(SubmitDynamicFormCommand request, CancellationToken ct)
    {
        var definition = catalog.Find(request.Key)
            ?? throw new MarketNotFoundException("Dynamic form was not found.");

        DynamicFormPayloadValidator.Validate(definition, request.Values);

        if (currentUser.UserId is null)
        {
            throw new MarketUnauthorizedException("Authentication is required.");
        }

        var normalizedValues = definition.Fields.ToDictionary(
            field => field.Name,
            field => request.Values.TryGetValue(field.Name, out var value) ? value?.Trim() : null);

        FitHub.Domain.Entities.Identity.FitnessCenters? createdFitnessCenter = null;
        if (string.Equals(definition.Key, "fitness-center", StringComparison.OrdinalIgnoreCase))
        {
            // This definition is deliberately connected to the actual Fitness Centers
            // workflow: submit it once and the generic audit submission and the domain
            // entity are saved in the same transaction.
            var name = normalizedValues.GetValueOrDefault("name")!;
            var city = normalizedValues.GetValueOrDefault("city");
            var address = normalizedValues.GetValueOrDefault("location");

            createdFitnessCenter = new FitHub.Domain.Entities.Identity.FitnessCenters
            {
                CenterID = 0,
                Name = name,
                Location = string.Join(", ", new[] { address, city }.Where(x => !string.IsNullOrWhiteSpace(x))),
                Capacity = null,
                IsActive = true,
                IsDeleted = false
            };

            ctx.FitnessCenters.Add(createdFitnessCenter);
        }

        var entity = new DynamicFormSubmission
        {
            FormKey = definition.Key,
            PayloadJson = JsonSerializer.Serialize(normalizedValues),
            Summary = BuildSummary(definition, normalizedValues),
            SubmittedByUserId = currentUser.UserId.Value,
            CreatedAtUtc = clock.GetUtcNow().UtcDateTime
        };

        ctx.DynamicFormSubmissions.Add(entity);
        await ctx.SaveChangesAsync(ct);

        // EF assigns both identities during SaveChangesAsync.
        return new SubmitDynamicFormResultDto(entity.Id, createdFitnessCenter?.CenterID);
    }

    /// <summary>
    /// Builds a label from the first two required fields of the definition, so that
    /// forms added to the JSON catalog get a sensible summary without code changes.
    /// </summary>
    private static string BuildSummary(DynamicFormDefinitionDto definition, IReadOnlyDictionary<string, string?> values)
    {
        var summary = string.Join(" - ", definition.Fields
            .Where(field => field.Required)
            .Take(2)
            .Select(field => values.GetValueOrDefault(field.Name))
            .Where(value => !string.IsNullOrWhiteSpace(value)));

        return string.IsNullOrWhiteSpace(summary) ? definition.Key : summary;
    }
}
