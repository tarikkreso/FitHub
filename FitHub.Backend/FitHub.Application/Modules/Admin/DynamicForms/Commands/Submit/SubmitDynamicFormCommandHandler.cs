using System.Text.Json;
using FitHub.Application.Modules.Admin.DynamicForms;
using FitHub.Domain.Entities.Admin;

namespace FitHub.Application.Modules.Admin.DynamicForms.Commands.Submit;

public sealed class SubmitDynamicFormCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    TimeProvider clock)
    : IRequestHandler<SubmitDynamicFormCommand, int>
{
    public async Task<int> Handle(SubmitDynamicFormCommand request, CancellationToken ct)
    {
        var definition = DynamicFormCatalog.Find(request.Key)
            ?? throw new MarketNotFoundException("Dynamic form was not found.");

        DynamicFormPayloadValidator.Validate(definition, request.Values);

        if (currentUser.UserId is null)
        {
            throw new MarketUnauthorizedException("Authentication is required.");
        }

        var normalizedValues = definition.Fields.ToDictionary(
            field => field.Name,
            field => request.Values.TryGetValue(field.Name, out var value) ? value?.Trim() : null);

        var entity = new DynamicFormSubmission
        {
            FormKey = definition.Key,
            PayloadJson = JsonSerializer.Serialize(normalizedValues),
            Summary = BuildSummary(definition.Key, normalizedValues),
            SubmittedByUserId = currentUser.UserId.Value,
            CreatedAtUtc = clock.GetUtcNow().UtcDateTime
        };

        ctx.DynamicFormSubmissions.Add(entity);
        await ctx.SaveChangesAsync(ct);

        return entity.Id;
    }

    private static string BuildSummary(string formKey, IReadOnlyDictionary<string, string?> values)
    {
        var preferredKeys = formKey.Equals("fitness-center", StringComparison.OrdinalIgnoreCase)
            ? new[] { "name", "city" }
            : new[] { "title", "category" };

        var summary = string.Join(" - ", preferredKeys
            .Select(key => values.GetValueOrDefault(key))
            .Where(value => !string.IsNullOrWhiteSpace(value)));

        return string.IsNullOrWhiteSpace(summary) ? formKey : summary;
    }
}
