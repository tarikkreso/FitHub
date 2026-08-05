using System.Net;
using System.Net.Mail;
using FitHub.Application.Abstractions;
using Microsoft.Extensions.Configuration;

namespace FitHub.Infrastructure.Common;

/// <summary>
/// SMTP implementation of <see cref="IEmailSender"/>. Configured under the "Smtp"
/// section; in development this points at a Mailtrap sandbox inbox, so mails are
/// delivered and inspectable without reaching real recipients.
/// </summary>
public sealed class SmtpEmailSender(IConfiguration configuration) : IEmailSender
{
    public async Task SendAsync(string to, string subject, string body, CancellationToken ct = default)
    {
        var host = configuration["Smtp:Host"];
        if (string.IsNullOrWhiteSpace(host))
            throw new InvalidOperationException("SMTP is not configured (Smtp:Host is empty).");

        var port = int.TryParse(configuration["Smtp:Port"], out var parsedPort) ? parsedPort : 2525;
        var fromAddress = configuration["Smtp:FromAddress"] ?? "no-reply@fithub.local";
        var fromName = configuration["Smtp:FromName"] ?? "FitHub";

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = bool.TryParse(configuration["Smtp:EnableSsl"], out var ssl) && ssl,
            DeliveryMethod = SmtpDeliveryMethod.Network
        };

        var user = configuration["Smtp:Username"];
        var password = configuration["Smtp:Password"];
        if (!string.IsNullOrWhiteSpace(user))
        {
            client.Credentials = new NetworkCredential(user, password);
        }

        using var message = new MailMessage
        {
            From = new MailAddress(fromAddress, fromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = false
        };
        message.To.Add(to);

        await client.SendMailAsync(message, ct);
    }
}
