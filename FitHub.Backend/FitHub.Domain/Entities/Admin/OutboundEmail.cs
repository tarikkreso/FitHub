using FitHub.Domain.Common;

namespace FitHub.Domain.Entities.Admin;

/// <summary>
/// A queued email. Rows are created by the application (e.g. on registration) and
/// delivered by the "email-queue" background process, which records the outcome here.
/// </summary>
public sealed class OutboundEmail : BaseEntity
{
    public const string StatusPending = "Pending";
    public const string StatusSent = "Sent";
    public const string StatusFailed = "Failed";

    public string ToAddress { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;

    public string Status { get; set; } = StatusPending;
    public DateTime? SentAtUtc { get; set; }
    public int AttemptCount { get; set; }
    public string? LastError { get; set; }
}
