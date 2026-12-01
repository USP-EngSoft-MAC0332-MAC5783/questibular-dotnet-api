namespace Portfolio.Api.Features.Auth.Handlers;

public sealed class SendPasswordResetEmailHandler : IDomainEventHandler<PasswordResetRequestedEvent>
{
    private readonly IEmailSender _emailSender;
    private readonly IConfiguration _configuration;
    private readonly ILogger<SendPasswordResetEmailHandler> _logger;

    public SendPasswordResetEmailHandler(
        IEmailSender emailSender,
        IConfiguration configuration,
        ILogger<SendPasswordResetEmailHandler> logger)
    {
        _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task HandleAsync(PasswordResetRequestedEvent evt, CancellationToken ct = default)
    {
        var rawBaseUrl = _configuration["FRONTEND_BASE_URL"]
            ?? _configuration["Frontend:BaseUrl"]
            ?? "http://localhost:5173";

        var frontendBaseUrl = rawBaseUrl.TrimEnd('/');
        var resetUrl = $"{frontendBaseUrl}/reset-password?token={Uri.EscapeDataString(evt.RawToken)}";

        var subject = "Recuperação de senha — Questibular";
        var htmlBody = $"""
            <p>Olá, <strong>{WebUtility.HtmlEncode(evt.Name)}</strong>,</p>
            <p>Recebemos uma solicitação para redefinir a sua senha (válida até {evt.ExpiresAt:dd/MM/yyyy HH:mm} UTC).</p>
            <p>Copie o código abaixo e cole na aba <strong>"Já tenho um código"</strong> na tela de recuperação:</p>
            <p style="font-size: 16px; font-weight: bold; letter-spacing: 0.5px; background: #f0f2f8; padding: 12px 16px; border-radius: 8px; display: inline-block;">
                {WebUtility.HtmlEncode(evt.RawToken)}
            </p>
            <p>Ou, se preferir, acesse diretamente: <a href="{resetUrl}">{resetUrl}</a></p>
            <p>Se você não solicitou essa alteração, ignore este e-mail.</p>
            """;

        var message = new EmailMessage(
            To: evt.Email,
            Subject: subject,
            Body: htmlBody,
            IsHtml: true);

        await _emailSender.SendAsync(message, ct);
        _logger.LogInformation("E-mail de recuperação de senha enviado para {UserId}", evt.UserId);
    }
}