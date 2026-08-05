namespace FitHub.Application.Abstractions;

/// <summary>
/// Sends an email through the configured SMTP server (Mailtrap sandbox in development).
/// </summary>
public interface IEmailSender
{
    Task SendAsync(string to, string subject, string body, CancellationToken ct = default);
}
