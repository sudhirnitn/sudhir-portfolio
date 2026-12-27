using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using PortfolioWebApp.Models;

namespace PortfolioWebApp.Services;

public sealed class EmailSettings
{
    // HTTPS API (works on Render Free and hosts that block outbound SMTP port 587)
    public string ResendApiKey { get; set; } = string.Empty;
    public string ResendFromEmail { get; set; } = "Sudhir Portfolio <onboarding@resend.dev>";

    // Gmail SMTP fallback (great for local dev, VPS, or SMTP-enabled hosts)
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
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<EmailNotificationService> _logger;

    public EmailNotificationService(
        IOptionsSnapshot<EmailSettings> settings,
        IHttpClientFactory httpClientFactory,
        ILogger<EmailNotificationService> logger)
    {
        _settings = settings.Value;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<bool> SendContactNotificationAsync(ContactFormModel form, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_settings.RecipientEmail))
        {
            _logger.LogWarning("Email notification skipped because EmailSettings:RecipientEmail is not configured.");
            return false;
        }

        var subject = $"[Portfolio] {form.Name.Trim()} — {form.Subject.Trim()}";
        var htmlBody = BuildHtmlBody(form);

        // 1) Prefer Resend HTTPS API (port 443 — never blocked on Render Free)
        if (!string.IsNullOrWhiteSpace(_settings.ResendApiKey))
        {
            return await SendViaResendAsync(form, subject, htmlBody, cancellationToken);
        }

        // 2) Fallback to Gmail SMTP (local dev, VPS, Azure, etc.)
        var appPassword = (_settings.AppPassword ?? string.Empty).Replace(" ", string.Empty).Trim();
        if (!string.IsNullOrWhiteSpace(_settings.SenderEmail) && !string.IsNullOrWhiteSpace(appPassword))
        {
            return await SendViaSmtpAsync(form, subject, htmlBody, appPassword, cancellationToken);
        }

        _logger.LogWarning(
            "Email notification skipped because neither EmailSettings:ResendApiKey nor EmailSettings:AppPassword is configured.");
        return false;
    }

    private async Task<bool> SendViaResendAsync(
        ContactFormModel form,
        string subject,
        string htmlBody,
        CancellationToken cancellationToken)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(15);

            using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.resend.com/emails");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ResendApiKey.Trim());
            request.Content = JsonContent.Create(new
            {
                from = string.IsNullOrWhiteSpace(_settings.ResendFromEmail)
                    ? "Sudhir Portfolio <onboarding@resend.dev>"
                    : _settings.ResendFromEmail.Trim(),
                to = new[] { _settings.RecipientEmail.Trim() },
                reply_to = form.Email.Trim(),
                subject,
                html = htmlBody
            });

            using var response = await client.SendAsync(request, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Portfolio contact email sent via Resend API to {Recipient} from {Sender}",
                    _settings.RecipientEmail, form.Email);
                return true;
            }

            var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("Resend API returned {StatusCode}: {Body}", (int)response.StatusCode, errorBody);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send contact email via Resend API from {Sender}", form.Email);
            return false;
        }
    }

    private async Task<bool> SendViaSmtpAsync(
        ContactFormModel form,
        string subject,
        string htmlBody,
        string appPassword,
        CancellationToken cancellationToken)
    {
        try
        {
            using var mail = new MailMessage
            {
                From = new MailAddress(_settings.SenderEmail.Trim(), _settings.SenderName),
                Subject = subject,
                IsBodyHtml = true,
                Body = htmlBody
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
            _logger.LogInformation("Portfolio contact email sent via SMTP to {Recipient} from {Sender}",
                _settings.RecipientEmail, form.Email);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send contact email via SMTP from {Sender}", form.Email);
            return false;
        }
    }

    private static string BuildHtmlBody(ContactFormModel form)
    {
        var istTime = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
            DateTimeOffset.UtcNow,
            OperatingSystem.IsWindows() ? "India Standard Time" : "Asia/Kolkata");

        var safeName = WebUtility.HtmlEncode(form.Name.Trim());
        var safeEmail = WebUtility.HtmlEncode(form.Email.Trim());
        var safeSubject = WebUtility.HtmlEncode(form.Subject.Trim());
        var safeMessage = WebUtility.HtmlEncode(form.Message.Trim())
            .Replace("\r\n", "<br/>")
            .Replace("\n", "<br/>");
        var formattedTime = istTime.ToString("dd MMM yyyy, hh:mm tt") + " IST";

        return $"""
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
            """;
    }
}
