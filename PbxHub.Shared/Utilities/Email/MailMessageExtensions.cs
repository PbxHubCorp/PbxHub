using System;
using System.Net.Mail;

namespace PbxHub.Shared.Utilities.Email;

/// <summary>
/// MailMessage extensions
/// </summary>
public static class MailMessageExtensions
{
    /// <summary>
    /// Updates the properties of a <see cref="MailMessage"/>.
    /// </summary>
    /// <param name="mailMessage">A <see cref="MailMessage"/>.</param>
    /// <param name="subject">Subject line for the email message.</param>
    /// <param name="from">From address for the email message.</param>
    /// <param name="isBodyHtml">Indicates whether the mail message body is in HTML.</param>
    /// <param name="isHighPriority">Indicates whether the email is high priority.</param>
    /// <returns>A reference to the modified <see cref="MailMessage"/> instance.</returns>
    /// <exception cref="ArgumentNullException"><c>subject</c> and <c>from</c> are required.</exception>
    public static MailMessage Create(this MailMessage mailMessage, string subject, string from, bool isBodyHtml = false,
                                     bool isHighPriority = false)
    {
        if (from == null)
        {
            throw new ArgumentNullException(nameof(@from), "From is required");
        }

        mailMessage.Subject = subject ?? throw new ArgumentNullException(nameof(subject), "Subject is required");
        mailMessage.From = new MailAddress(from);
        mailMessage.IsBodyHtml = isBodyHtml;
        mailMessage.Priority = isHighPriority ? MailPriority.High : MailPriority.Normal;

        return mailMessage;
    }

    /// <summary>
    /// Updates the properties of a <see cref="MailMessage"/>.
    /// </summary>
    /// <param name="mailMessage">A <see cref="MailMessage"/>.</param>
    /// <param name="subject">Subject line for the email message.</param>
    /// <param name="from">From address for the email message.</param>
    /// <param name="to">Address collection that contains the recipients of the email message.</param>
    /// <param name="body">Message body.</param>
    /// <param name="bcc">Address collection that contains the blind carbon copy (BCC) recipients for the email message.</param>
    /// <param name="isBodyHtml">Indicates whether the mail message body is in HTML.</param>
    /// <param name="isHighPriority">Indicates whether the email is high priority.</param>
    /// <returns>A reference to the modified <see cref="MailMessage"/> instance.</returns>
    /// <exception cref="ArgumentNullException"><c>subject</c>, <c>from</c>, <c>to</c>, and <c>body</c> are required.</exception>
    public static MailMessage Create(this MailMessage mailMessage, string subject, string from, string[] to, string body, string[]? bcc = null,
                                     bool isBodyHtml = false, bool isHighPriority = false)
    {
        if (from == null)
        {
            throw new ArgumentNullException(nameof(@from), "From is required");
        }

        if (to == null || to.Length == 0)
        {
            throw new ArgumentNullException(nameof(to), "At least one email is required");
        }

        mailMessage.Subject = subject ?? throw new ArgumentNullException(nameof(subject), "Subject is required");
        mailMessage.From = new MailAddress(from);
        mailMessage.Body = body ?? throw new ArgumentNullException(nameof(body), "Body is required");
        mailMessage.IsBodyHtml = isBodyHtml;
        mailMessage.Priority = isHighPriority ? MailPriority.High : MailPriority.Normal;

        mailMessage.To.Clear();
        foreach (var email in to)
        {
            mailMessage.To.Add(email);
        }

        if (bcc != null)
        {
            mailMessage.Bcc.Clear();
            foreach (var email in bcc)
            {
                mailMessage.Bcc.Add(email);
            }
        }

        return mailMessage;
    }
}
