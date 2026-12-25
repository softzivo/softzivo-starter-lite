using System.Net;
using System.Net.Mail;
using System.Threading.Channels;

namespace Starter.Api.Email;

public record Message(string To, string Subject, string Body);

/// <summary>
/// Put a message in and carry on. <see cref="MailSender"/> delivers it, so a
/// slow mail server never holds up a request.
/// </summary>
public class Mailbox
{
    private readonly Channel<Message> _messages = Channel.CreateBounded<Message>(1000);

    public bool Post(Message message) => _messages.Writer.TryWrite(message);

    public IAsyncEnumerable<Message> ReadAll(CancellationToken ct) => _messages.Reader.ReadAllAsync(ct);
}

/// <summary>Sends by SMTP. Without <c>Email:Host</c> it writes the message to the log instead.</summary>
public class MailSender(Mailbox mailbox, IConfiguration config, ILogger<MailSender> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        await foreach (var message in mailbox.ReadAll(ct))
        {
            try
            {
                await Send(message, ct);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                log.LogError(e, "The email \"{Subject}\" could not be sent.", message.Subject);
            }
        }
    }

    private async Task Send(Message message, CancellationToken ct)
    {
        var host = config["Email:Host"];
        if (string.IsNullOrEmpty(host))
        {
            log.LogWarning("Email:Host is not set, so this email was not sent.\nTo: {To}\nSubject: {Subject}\n\n{Body}", message.To, message.Subject, message.Body);
            return;
        }

        using var client = new SmtpClient(host, config.GetValue("Email:Port", 587));
        client.EnableSsl = config.GetValue("Email:UseTls", true);
        if (config["Email:User"] is { Length: > 0 } user)
        {
            client.Credentials = new NetworkCredential(user, config["Email:Password"]);
        }

        using var mail = new MailMessage(config["Email:From"] ?? throw new InvalidOperationException("Set Email:From."), message.To, message.Subject, message.Body);
        await client.SendMailAsync(mail, ct);
    }
}
