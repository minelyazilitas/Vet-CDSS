using System.Net;
using System.Net.Mail;

namespace VetCDSS.Infrastructure.ExternalServices;

public class EmailService
{
    private readonly string _host;
    private readonly int _port;
    private readonly string _fromAddress;
    private readonly string _password;

    public EmailService(string host, int port, string fromAddress, string password)
    {
        _host = host;
        _port = port;
        _fromAddress = fromAddress;
        _password = password;
    }

    public async Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default)
    {
        using var client = new SmtpClient(_host, _port)
        {
            Credentials = new NetworkCredential(_fromAddress, _password),
            EnableSsl = true
        };

        var message = new MailMessage(_fromAddress, to, subject, htmlBody)
        {
            IsBodyHtml = true
        };

        await client.SendMailAsync(message, ct);
    }
}
