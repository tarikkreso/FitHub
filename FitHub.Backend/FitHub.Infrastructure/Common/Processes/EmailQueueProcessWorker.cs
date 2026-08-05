using FitHub.Application.Abstractions;
using FitHub.Application.Modules.Admin.System.Processes;
using FitHub.Domain.Entities.Admin;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FitHub.Infrastructure.Common.Processes;

/// <summary>
/// Delivers queued emails through SMTP and records the outcome on each row.
/// </summary>
public sealed class EmailQueueProcessWorker(
    IAppDbContext ctx,
    IEmailSender emailSender,
    TimeProvider clock,
    ILogger<EmailQueueProcessWorker> logger) : ISystemProcessWorker
{
    private const int BatchSize = 20;

    public string Key => "email-queue";

    public async Task<string> ExecuteAsync(CancellationToken ct)
    {
        var pending = await ctx.OutboundEmails
            .Where(x => !x.IsDeleted && x.Status == OutboundEmail.StatusPending)
            .OrderBy(x => x.CreatedAtUtc)
            .Take(BatchSize)
            .ToListAsync(ct);

        if (pending.Count == 0)
            return "No pending emails in the queue.";

        var sent = 0;
        var failed = 0;

        foreach (var email in pending)
        {
            email.AttemptCount++;
            try
            {
                await emailSender.SendAsync(email.ToAddress, email.Subject, email.Body, ct);

                email.Status = OutboundEmail.StatusSent;
                email.SentAtUtc = clock.GetUtcNow().UtcDateTime;
                email.LastError = null;
                sent++;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                email.Status = OutboundEmail.StatusFailed;
                email.LastError = Truncate(ex.Message, 1000);
                failed++;
                logger.LogError(ex, "Failed to deliver queued email {EmailId} to {Recipient}.", email.Id, email.ToAddress);
            }

            email.ModifiedAtUtc = clock.GetUtcNow().UtcDateTime;
        }

        await ctx.SaveChangesAsync(ct);

        return $"Processed {pending.Count} queued email(s): {sent} sent, {failed} failed.";
    }

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];
}
