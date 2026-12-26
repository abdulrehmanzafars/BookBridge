using System.Text.RegularExpressions;
using BookBridge.Services.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace BookBridge.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendAsync(string toEmail, string subject, string htmlBody)
    {
        var host = _configuration["Email:Host"];
        var port = _configuration.GetValue<int?>("Email:Port") ?? 587;
        var username = _configuration["Email:Username"];
        var password = _configuration["Email:Password"];
        var fromName = _configuration["Email:FromName"] ?? "BookBridge";

        var usingPlaceholders =
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password) ||
            string.Equals(username, "your@email.com", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(password, "your-app-password", StringComparison.Ordinal);

        if (usingPlaceholders)
        {
            var plainText = Regex.Replace(htmlBody, "<[^>]+>", " ");
            var otpMatch = Regex.Match(plainText, @"\b\d{6}\b");
            var otpText = otpMatch.Success ? otpMatch.Value : "(no 6-digit code found)";

            _logger.LogInformation(
                "SMTP credentials are empty or placeholders. Dev fallback email to {ToEmail} | Subject: {Subject} | OTP: {Otp}",
                toEmail, subject, otpText);
            return;
        }

        if (string.IsNullOrWhiteSpace(host))
        {
            _logger.LogError("SMTP host is not configured in Email:Host.");
            throw new InvalidOperationException("Email service is not properly configured.");
        }

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(fromName, username));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;
            message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(username, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {ToEmail} with subject {Subject}.", toEmail, subject);
            throw new InvalidOperationException("Could not send email.", ex);
        }
    }
}
