using System.Net.Mime;
using MimeKit;
using netDumbster.smtp;
using PbxHub.Shared.Utilities.Email;
using ContentType = MimeKit.ContentType;

namespace PbxHub.Shared.Tests.Email;

public class EmailServiceUnitTests
{
    private const string FromAddresses = "test-from@pbxhub.com";
    private const string To = "test-to@pbxhub.com";
    private const string SmtpHost = "localhost";
    private const string Subject = "PbxHub Test";
    private const string SmtpUser = "pbx-email-user";
    private const string SmtpPassword = "p@ssw0rD!";
    private const string TestMessage = "This is a test!";
    private const int SimpleSmtpTestPort = 9009;

    
    [Fact]
    public void SendInternalEmail_with_no_credentials()
    {
        using var server = SimpleSmtpServer.Start(SimpleSmtpTestPort);

        var emailSettings = new EmailSettings()
        {
            From = FromAddresses,
            To = To,
            SmtpHost = SmtpHost,
            SmtpPort = SimpleSmtpTestPort,
            UseSsl = false
        };

        var service = new EmailService(emailSettings);

        service.SendInternalEmail(Subject, TestMessage, false);
        
        // Assert
        var emails = server.ReceivedEmail;
        var mail = emails.First();

        Assert.Equal(expected: 1, emails.Length);
        Assert.Equal(Subject, mail.Subject);
        Assert.Equal(emailSettings.From, mail.FromAddress.Address);
    }

    [Fact]
    public void SendEmailInternal_with_credentials_and_html_text()
    {
        using var server = SimpleSmtpServer.Start(SimpleSmtpTestPort);

        var emailSettings = new EmailSettings()
        {
            From = FromAddresses,
            To = To,
            SmtpHost = SmtpHost,
            SmtpPort = SimpleSmtpTestPort,
            UseSsl = false
        };

        var service = new EmailService(emailSettings);
        service.SendInternalEmail(Subject, $"<h1>{TestMessage}</h1>");

        // Assert
        var emails = server.ReceivedEmail;
        var mail = emails.First();

        Assert.Equal(expected: 1, emails.Length);
        Assert.Equal(Subject, mail.Subject);
        Assert.Equal(emailSettings.From, mail.FromAddress.Address);
    }

    [Fact]
    public void SendEmailInternal_with_credentials()
    {
        using var server = SimpleSmtpServer.Start(SimpleSmtpTestPort);

        var emailSettings = new EmailSettings()
        {
            From = FromAddresses,
            To = To,
            SmtpHost = SmtpHost,
            SmtpPort = SimpleSmtpTestPort,
            SmtpUser = SmtpUser,
            SmtpPassword = SmtpPassword,
            UseSsl = false
        };

        var service = new EmailService(emailSettings);

        service.SendInternalEmail(Subject, TestMessage, false);
        
        // Assert
        var emails = server.ReceivedEmail;
        var mail = emails.First();

        Assert.Equal(expected: 1, emails.Length);
        Assert.Equal(Subject, mail.Subject);
        Assert.Equal(emailSettings.From, mail.FromAddress.Address);
    }

    [Fact]
    public void SendEmailInternal_multiple_to()
    {
        var secondRecipient = "test-toB@pbxhub.com";
        using var server = SimpleSmtpServer.Start(SimpleSmtpTestPort);

        var emailSettings = new EmailSettings()
        {
            From = FromAddresses,
            To = $"{To};{secondRecipient}",
            SmtpHost = SmtpHost,
            SmtpPort = SimpleSmtpTestPort,
            UseSsl = false
        };

        var service = new EmailService(emailSettings);

        service.SendInternalEmail(Subject, TestMessage, false);
        
        // Assert
        var emails = server.ReceivedEmail;
        var mail = emails.First();

        Assert.Equal(2, mail.ToAddresses.Length);
        Assert.Equal(To, mail.ToAddresses[0].Address);
        Assert.Equal(secondRecipient, mail.ToAddresses[1].Address);
    }

    [Fact]
    public void SendEmailTo_with_credentials()
    {
        var testRecipient = "some-email@pbxhub.com";
        using var server = SimpleSmtpServer.Start(SimpleSmtpTestPort);

        var emailSettings = new EmailSettings()
        {
            From = FromAddresses,
            To = To,
            SmtpHost = SmtpHost,
            SmtpPort = SimpleSmtpTestPort,
            UseSsl = false
        };

        var service = new EmailService(emailSettings);

        service.SendEmailTo(testRecipient, Subject, TestMessage, true);
        
        // Assert
        var emails = server.ReceivedEmail;
        var mail = emails.First();

        Assert.Equal(expected: 1, emails.Length);
        Assert.Equal(Subject, mail.Subject);
        Assert.Equal(testRecipient, mail.ToAddresses[0].Address);
        
    }

    [Fact]
    public void Send_should_pass()
    {
        var testRecipient = "some-email@pbxhub.com";
        var testSenderAddress = "shared-tests@pbxhub.com";
        var testSubject = "TEST";

        var emailSettings = new EmailSettings()
        {
            From = FromAddresses,
            To = To,
            SmtpHost = SmtpHost,
            SmtpPort = SimpleSmtpTestPort,
            UseSsl = false
        };

        var service = new EmailService(emailSettings);

        using var server = SimpleSmtpServer.Start(SimpleSmtpTestPort);

        var message = new MimeMessage();
        message.From.Add (new MailboxAddress ("TestSender", testSenderAddress));
        message.To.Add (new MailboxAddress ("TestRecipient", testRecipient));
        message.Subject = testSubject;

        var builder = new BodyBuilder
        {
            TextBody = @"Testing testing email job!"
        };
        
        // Now we just need to set the message body and we're done
        message.Body = builder.ToMessageBody();
        
        service.Send(message);

        // Assert
        var emails = server.ReceivedEmail;
        var mail = emails.First();

        Assert.Equal(expected: 1, emails.Length);
        Assert.Equal(testSubject, mail.Subject);
        Assert.Equal(testRecipient, mail.ToAddresses[0].Address);
    }
}