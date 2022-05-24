#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

namespace PbxHub.Shared.Utilities.Email;

/// <summary>
/// Settings to use with an SMTP client, plus default email from/to addresses.
/// </summary>
public class EmailSettings
{
    /// <summary>
    /// From address for the email message.
    /// </summary>
    public string From { get; set; }

    /// <summary>
    /// To address/addresses for the email message. Valid separators are: ';', ' ', ','.
    /// </summary>
    public string To { get; set; }

    /// <summary>
    /// The host to connect to.
    /// </summary>
    public string SmtpHost { get; set; }

    /// <summary>
    /// The port to connect to. If the specified port is 0, then the default port will be used.
    /// </summary>
    public int SmtpPort { get; set; }

    /// <summary>
    /// The password to use for authentication.
    /// </summary>
    public string? SmtpPassword { get; set; }

    /// <summary>
    /// The user name to use for authentication.
    /// </summary>
    public string? SmtpUser { get; set; }

    /// <summary>
    /// <c>true</c> if the client should make an SSL-wrapped connection to the server; otherwise, false.
    /// </summary>
    public bool UseSsl { get; set; }
}
