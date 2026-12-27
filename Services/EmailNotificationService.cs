using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using PortfolioWebApp.Models;

namespace PortfolioWebApp.Services;

public sealed class EmailSettings
{
    public string SmtpHost { get; set; } = "smtp.gmail.com";
    public int SmtpPort { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = "Portfolio Contact Form";
    public string RecipientEmail { get; set; } = string.Empty;
    public string AppPassword { get; set; } = string.Empty;
}

public interface IEmailNotificationService
{
    Task<bool> SendContactNotificationAsync(ContactFormModel form, CancellationToken cancellationToken = default);
}

public sealed class EmailNotificationService : IEmailNotificationService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailNotificationService> _logger;

    public EmailNotificationService(
        IOptionsSnapshot<EmailSettings> settings,
        ILogger<EmailNotificationService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<bool> SendContactNotificationAsync(ContactFormModel form, CancellationToken cancellationToken = default)
    {
        var appPassword = (_settings.AppPassword ?? string.Empty).Replace(" ", string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(_settings.SenderEmail)
            || string.IsNullOrWhiteSpace(_settings.RecipientEmail)
            || string.IsNullOrWhiteSpace(appPassword))
        {
            _logger.LogWarning(
                "Email notification skipped because EmailSettings (SenderEmail, RecipientEmail, or AppPassword) is not configured.");
            return false;
        }

        try
        {
            var istTime = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
                DateTimeOffset.UtcNow,
                OperatingSystem.IsWindows() ? "India Standard Time" : "Asia/Kolkata");

            var safeName = WebUtility.HtmlEncode(form.Name.Trim());
            var safeEmail = WebUtility.HtmlEncode(form.Email.Trim());
            var safeSubject = WebUtility.HtmlEncode(form.Subject.Trim());
            var safeMessage = WebUtility.HtmlEncode(form.Message.Trim()).Replace("\r\n", "<br/>").Replace("\n", "<br/>");
            var formattedTime = istTime.ToString("dd MMM yyyy, hh:mm tt") + " IST";

            using var mail = new MailMessage
            {
                From = new MailAddress(_settings.SenderEmail.Trim(), _settings.SenderName),
                Subject = $"[Portfolio] {form.Name.Trim()} — {form.Subject.Trim()}",
                IsBodyHtml = true,
                Body = $"""
                    <div style="font-family:Segoe UI,Arial,sans-serif;max-width:600px;margin:0 auto;padding:24px;background:#f8fafc;border-radius:12px;border:1px solid #e2e8f0;color:#0f172a;">
                        <h2 style="margin:0 0 16px;color:#4f46e5;">New Portfolio Message</h2>
                        <table style="width:100%;border-collapse:collapse;margin-bottom:18px;font-size:14px;">
                            <tr>
                                <td style="padding:8px 0;color:#64748b;width:110px;"><strong>Name</strong></td>
                                <td style="padding:8px 0;">{safeName}</td>
                            </tr>
                            <tr>
                                <td style="padding:8px 0;color:#64748b;"><strong>Email</strong></td>
                                <td style="padding:8px 0;"><a href="mailto:{safeEmail}" style="color:#4f46e5;">{safeEmail}</a></td>
                            </tr>
                            <tr>
                                <td style="padding:8px 0;color:#64748b;"><strong>Subject</strong></td>
                                <td style="padding:8px 0;">{safeSubject}</td>
                            </tr>
                            <tr>
                                <td style="padding:8px 0;color:#64748b;"><strong>Received</strong></td>
                                <td style="padding:8px 0;">{formattedTime}</td>
                            </tr>
                        </table>
                        <div style="background:#ffffff;padding:16px;border-radius:8px;border:1px solid #e2e8f0;line-height:1.6;font-size:14px;">
                            {safeMessage}
                        </div>
                        <p style="margin:16px 0 0;font-size:12px;color:#64748b;">
                            Tip: Click <strong>Reply</strong> in Gmail to respond directly to {safeName} ({safeEmail}).
                        </p>
                    </div>
                    """
            };

            mail.To.Add(new MailAddress(_settings.RecipientEmail.Trim()));
            mail.ReplyToList.Add(new MailAddress(form.Email.Trim(), form.Name.Trim()));

            using var smtp = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                EnableSsl = _settings.EnableSsl,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_settings.SenderEmail.Trim(), appPassword),
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Timeout = 15000
            };

            await smtp.SendMailAsync(mail, cancellationToken);
            _logger.LogInformation("Portfolio contact email sent to {Recipient} from {Sender}", _settings.RecipientEmail, form.Email);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send contact email notification from {Sender}", form.Email);
            return false;
        }
    }
}
