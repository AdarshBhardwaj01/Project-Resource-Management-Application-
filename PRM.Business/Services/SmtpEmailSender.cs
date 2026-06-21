using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using PRM.Business.Interfaces.Services;
using PRM.Common.Constants;

namespace PRM.Business.Services;

/// <summary>
/// SMTP transport adapter — sends pre-built email content only.
/// </summary>
public class SmtpEmailSender : ISmtpEmailSender
{
    private readonly EmailSettings _settings;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IOptions<EmailSettings> settings, ILogger<SmtpEmailSender> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendAsync(
        IReadOnlyList<string> toAddresses,
        IReadOnlyList<string> ccAddresses,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        var validToAddresses = toAddresses
            .Where(address => !string.IsNullOrWhiteSpace(address))
            .Select(address => address.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (validToAddresses.Count == 0)
        {
            _logger.LogWarning("Email not sent for subject \"{Subject}\" because no recipient address was provided.", subject);
            return;
        }

        if (!_settings.IsConfigured)
        {
            _logger.LogWarning(
                "EmailSettings is not configured. Email not sent. Subject: {Subject} | To: {Recipients}",
                subject,
                string.Join(", ", validToAddresses));
            return;
        }

        try
        {
            var message = BuildMessage(validToAddresses, ccAddresses, subject, body);
            using var client = new SmtpClient();
            await client.ConnectAsync(
                _settings.Host,
                _settings.Port,
                SecureSocketOptions.StartTls,
                cancellationToken);
            await client.AuthenticateAsync(_settings.Email, _settings.Password, cancellationToken);
            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(quit: true, cancellationToken);
            _logger.LogInformation(
                "Email sent via SMTP. Subject: {Subject} | To: {Recipients}",
                subject,
                string.Join(", ", validToAddresses));
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send email via SMTP. Subject: {Subject} | To: {Recipients}",
                subject,
                string.Join(", ", validToAddresses));
        }
    }

    private MimeMessage BuildMessage(
        IReadOnlyList<string> toAddresses,
        IReadOnlyList<string> ccAddresses,
        string subject,
        string body)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.FromName, _settings.Email));
        foreach (var address in toAddresses)
        {
            message.To.Add(MailboxAddress.Parse(address));
        }

        foreach (var address in ccAddresses.Where(address => !string.IsNullOrWhiteSpace(address)))
        {
            message.Cc.Add(MailboxAddress.Parse(address.Trim()));
        }

        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };
        return message;
    }
}
