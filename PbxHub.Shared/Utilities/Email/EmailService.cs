using System;
using System.Threading;
using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Text;

namespace PbxHub.Shared.Utilities.Email;

/// <summary>
/// Represents a service that sends emails.
/// </summary>
public class EmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;

    /// <summary>
    /// Initializes a new instance of the <see cref="EmailService"/> class.
    /// </summary>
    /// <param name="emailSettings">Settings to use with an SMTP client, plus default email from/to addresses.</param>
    /// <param name="logger">The logger that will be used to log exceptions.</param>
    public EmailService(EmailSettings emailSettings)
    {
        _emailSettings = emailSettings;
    }

    /// <inheritdoc />
    public void SendEmail(string from, string to, string subject, string message, 
        string? emailCopy = null, bool isHtml = true, CancellationToken cancellationToken = default)
    {
        var mailMessage = new MimeMessage();

        mailMessage.From.Add(MailboxAddress.Parse(from));
        foreach (var toEmail in to.SplitEmailAddresses())
        {
            mailMessage.To.Add(MailboxAddress.Parse(toEmail));
        }

        mailMessage.Subject = subject;
        mailMessage.Body = new TextPart(isHtml ? TextFormat.Html : TextFormat.Plain) { Text = message };

        if (!string.IsNullOrEmpty(emailCopy))
        {
            foreach (var ccEmail in emailCopy!.SplitEmailAddresses())
            {
                mailMessage.Cc.Add(MailboxAddress.Parse(ccEmail));
            }
        }

        Send(mailMessage, cancellationToken);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="mailMessage"></param>
    /// <param name="cancellationToken"></param>
    public void Send(MimeMessage mailMessage, CancellationToken cancellationToken = default)
    {
        using var client = new SmtpClient();

        client.ServerCertificateValidationCallback = (s, c, h, e) => true;

        client.Connect(_emailSettings.SmtpHost, _emailSettings.SmtpPort, _emailSettings.UseSsl, cancellationToken);

        if (!string.IsNullOrWhiteSpace(_emailSettings.SmtpUser) &&
            !string.IsNullOrWhiteSpace(_emailSettings.SmtpPassword))
        {
            client.Authenticate(_emailSettings.SmtpUser, _emailSettings.SmtpPassword, cancellationToken);
        }

        client.Send(mailMessage, cancellationToken);
    }

    /// <inheritdoc />
    public void SendEmailFrom(string from, string subject, string message,
        bool isHtml = true, CancellationToken cancellationToken = default)
    {
        SendEmail(from, _emailSettings.To, subject, message, cancellationToken: cancellationToken);
    }

    /// <inheritdoc />
    public void SendEmailTo(string to, string subject, string message,
        bool isHtml = true, CancellationToken cancellationToken = default)
    {
        SendEmail(_emailSettings.From, to, subject, message, cancellationToken: cancellationToken);
    }

    /// <inheritdoc />
    public void SendInternalEmail(string subject, string message,
        bool isHtml = true, CancellationToken cancellationToken = default)
    {
        SendEmail(_emailSettings.From, _emailSettings.To, subject, message, cancellationToken: cancellationToken);
    }
}

internal static class Extension
{
    public static string[] SplitEmailAddresses(this string emailAddresses) => emailAddresses
        .Split(new[] { ';', ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
}