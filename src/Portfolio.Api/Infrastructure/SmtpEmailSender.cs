using System.Net.Mail;

namespace Portfolio.Api.Infrastructure;

public sealed class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IConfiguration configuration, ILogger<SmtpEmailSender> logger)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        var host = _configuration["Smtp:Host"];

        // Fallback sem Docker: se Smtp:Host não estiver definido, apenas loga no console
        if (string.IsNullOrWhiteSpace(host))
        {
            _logger.LogInformation(
                "[SIMULAÇÃO E-MAIL] Para: {To} | Assunto: {Subject} | Corpo: {Body}",
                message.To, message.Subject, message.Body);
            return;
        }

        var port = _configuration.GetValue("Smtp:Port", 1025);
        var from = _configuration["Smtp:From"] ?? "noreply@questibular.local";

        using var mail = new MailMessage(from, message.To, message.Subject, message.Body)
        {
            IsBodyHtml = message.IsHtml
        };

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = _configuration.GetValue("Smtp:EnableSsl", false)
        };

        await client.SendMailAsync(mail, ct);
        _logger.LogInformation("E-mail enviado via SMTP ({Host}:{Port}) para {To}", host, port, message.To);
    }
}