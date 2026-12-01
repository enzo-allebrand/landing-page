using System.Net;
using System.Net.Mail;
using System.Text;
using EnzoAllebrand.Models;
using Microsoft.Extensions.Options;

namespace EnzoAllebrand.Services;

public sealed record ContactSendResult(bool EmailSent, bool StoredLocally, string FeedbackMessage);

public interface IContactEmailSender
{
    Task<ContactSendResult> SendAsync(ContactFormInput input, CancellationToken cancellationToken = default);
}

public sealed class SmtpContactEmailSender : IContactEmailSender
{
    private readonly EmailSettings _settings;
    private readonly IContactMessageStore _store;
    private readonly ILogger<SmtpContactEmailSender> _logger;

    public SmtpContactEmailSender(
        IOptions<EmailSettings> options,
        IContactMessageStore store,
        ILogger<SmtpContactEmailSender> logger)
    {
        _settings = options.Value;
        _store = store;
        _logger = logger;
    }

    public async Task<ContactSendResult> SendAsync(ContactFormInput input, CancellationToken cancellationToken = default)
    {
        await _store.SaveAsync(input, cancellationToken);

        if (!_settings.IsConfigured)
        {
            _logger.LogWarning(
                "Envio SMTP não configurado (defina Email:SmtpUser e Email:SmtpPassword via user-secrets ou variáveis de ambiente). Mensagem de {SenderEmail} salva apenas localmente em App_Data/contact-messages.jsonl.",
                input.Email);

            return new ContactSendResult(
                EmailSent: false,
                StoredLocally: true,
                FeedbackMessage: "O envio automático de e-mail ainda não está configurado neste ambiente. Sua mensagem foi salva localmente, ou você pode enviar diretamente para enzoedu445@gmail.com."
            );
        }

        var fromAddress = string.IsNullOrWhiteSpace(_settings.FromEmail) ? _settings.SmtpUser : _settings.FromEmail;
        var safeName = SanitizeHeaderValue(input.Name);
        var safeEmail = SanitizeHeaderValue(input.Email);

        using var mail = new MailMessage
        {
            From = new MailAddress(fromAddress, _settings.FromName, Encoding.UTF8),
            Subject = $"[Landing Page] Nova mensagem de {safeName}",
            SubjectEncoding = Encoding.UTF8,
            BodyEncoding = Encoding.UTF8,
            IsBodyHtml = false,
            Body = BuildBody(input)
        };

        mail.To.Add(new MailAddress(_settings.ToEmail));
        mail.ReplyToList.Add(new MailAddress(safeEmail, safeName, Encoding.UTF8));

        using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
        {
            EnableSsl = _settings.EnableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(_settings.SmtpUser, _settings.SmtpPassword),
            Timeout = 15000
        };

        try
        {
            await client.SendMailAsync(mail, cancellationToken);
            _logger.LogInformation("E-mail de contato enviado com sucesso via SMTP para {ToEmail} (remetente: {SenderEmail}).", _settings.ToEmail, input.Email);

            return new ContactSendResult(
                EmailSent: true,
                StoredLocally: true,
                FeedbackMessage: "Mensagem enviada com sucesso para meu e-mail. Obrigado pelo contato — responderei o quanto antes!"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao enviar e-mail de contato via SMTP ({Host}:{Port}).", _settings.SmtpHost, _settings.SmtpPort);

            return new ContactSendResult(
                EmailSent: false,
                StoredLocally: true,
                FeedbackMessage: "Não foi possível entregar o e-mail agora devido a uma falha no servidor SMTP. Se preferir, envie diretamente para enzoedu445@gmail.com."
            );
        }
    }

    private static string SanitizeHeaderValue(string value) 
        => value.Replace("\r", string.Empty).Replace("\n", string.Empty).Trim();

    private static string BuildBody(ContactFormInput input)
    {
        var agora = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo"));

        var sb = new StringBuilder();
        sb.AppendLine("Nova mensagem enviada pela sua Landing Page:");
        sb.AppendLine();
        sb.AppendLine($"Nome: {input.Name.Trim()}");
        sb.AppendLine($"E-mail: {input.Email.Trim()}");
        sb.AppendLine($"Data: {agora:dd/MM/yyyy HH:mm:ss}");
        sb.AppendLine();
        sb.AppendLine("Mensagem:");
        sb.AppendLine(input.Message.Trim());
        return sb.ToString();
    }
}
