using System.Threading;
using MimeKit;

namespace PbxHub.Shared.Utilities.Email;

/// <summary>
/// Interface for a service that sends emails.
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// connects to smtp client and sends message
    /// </summary>
    /// <param name="mailMessage"></param>
    /// <param name="cancellationToken"></param>
    void Send(MimeMessage mailMessage, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends an email.
    /// </summary>
    /// <param name="from">From address for the email message.</param>
    /// <param name="to">To address/addresses for the email message. Valid separators are: ';', ' ', ','.</param>
    /// <param name="subject">Subject line for the email message.</param>
    /// <param name="message">Message body.</param>
    /// <param name="emailCopy">The carbon copy (CC) recipients for the email message.</param>
    /// <param name="isHtml">Indicates whether the mail message body is in HTML.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe while waiting for the email client to finish.</param>
    void SendEmail(string from, string to, string subject, string message, string? emailCopy = null,
        bool isHtml = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends an email, using the <see cref="EmailSettings.To"/> value injected into the service instance.
    /// </summary>
    /// <param name="from">From address for the email message.</param>
    /// <param name="subject">Subject line for the email message.</param>
    /// <param name="message">Message body.</param>
    /// <param name="isHtml">Indicates whether the mail message body is in HTML.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe while waiting for the email client to finish.</param>
    void SendEmailFrom(string from, string subject, string message,
        bool isHtml = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends an email, using the <see cref="EmailSettings.From"/> value injected into the service instance.
    /// </summary>
    /// <param name="to">To address/addresses for the email message. Valid separators are: ';', ' ', ','.</param>
    /// <param name="subject">Subject line for the email message.</param>
    /// <param name="message">Message body.</param>
    /// <param name="isHtml">Indicates whether the mail message body is in HTML.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe while waiting for the email client to finish.</param>
    void SendEmailTo(string to, string subject, string message,
        bool isHtml = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends an email, using the <see cref="EmailSettings.From"/> and <see cref="EmailSettings.To"/> value injected into the service instance.
    /// </summary>
    /// <param name="subject">Subject line for the email message.</param>
    /// <param name="message">Message body.</param>
    /// <param name="isHtml">Indicates whether the mail message body is in HTML.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe while waiting for the email client to finish.</param>
    void SendInternalEmail(string subject, string message,
        bool isHtml = false, CancellationToken cancellationToken = default);
}