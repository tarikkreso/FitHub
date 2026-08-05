using FitHub.Domain.Entities.Admin;
using Microsoft.EntityFrameworkCore;

namespace FitHub.Application.Modules.Admin.Workflows.Commands.Create;

public sealed class CreateWorkflowCommandHandler(IAppDbContext ctx, TimeProvider clock)
    : IRequestHandler<CreateWorkflowCommand, int>
{
    // GenerateUniqueKeyAsync only checks-then-acts, so two concurrent creates with the
    // same title can both pass the check before either SaveChanges runs. A few retries
    // against the unique index on Key absorb that race without needing a DB transaction.
    private const int MaxSaveAttempts = 5;

    public async Task<int> Handle(CreateWorkflowCommand request, CancellationToken ct)
    {
        var title = request.Title.Trim();

        for (var attempt = 1; ; attempt++)
        {
            var key = await GenerateUniqueKeyAsync(title, ct);

            var entity = new Workflow
            {
                Key = key,
                Title = title,
                Subtitle = request.Subtitle.Trim(),
                Description = request.Description.Trim(),
                Icon = request.Icon.Trim(),
                IsActive = request.IsActive,
                TriggerKey = string.IsNullOrWhiteSpace(request.TriggerKey) ? null : request.TriggerKey.Trim(),
                CreatedAtUtc = clock.GetUtcNow().UtcDateTime
            };

            ctx.Workflows.Add(entity);

            try
            {
                await ctx.SaveChangesAsync(ct);
                return entity.Id;
            }
            catch (DbUpdateException) when (attempt < MaxSaveAttempts)
            {
                // Another request took this key between our check and our save.
                // Detach the failed entity and try again with a freshly checked key.
                ctx.Workflows.Remove(entity);
            }
        }
    }

    /// <summary>Slugifies the title and appends a counter until the key is free.</summary>
    private async Task<string> GenerateUniqueKeyAsync(string title, CancellationToken ct)
    {
        var baseKey = Slugify(title);
        if (baseKey.Length == 0)
            baseKey = "workflow";

        var key = baseKey;
        var suffix = 2;
        while (await ctx.Workflows.AnyAsync(x => x.Key == key, ct))
        {
            key = $"{baseKey}-{suffix}";
            suffix++;
        }

        return key;
    }

    private static string Slugify(string value)
    {
        var chars = value
            .ToLowerInvariant()
            .Select(c => char.IsLetterOrDigit(c) ? c : '-')
            .ToArray();

        return string.Join('-', new string(chars).Split('-', StringSplitOptions.RemoveEmptyEntries));
    }
}
