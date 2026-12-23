using System.Net;
using System.Text;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Utils;
using GreetingMailStudio.Models;

namespace GreetingMailStudio.Services;

public sealed class MailService
{
    public static string RenderTemplate(string template, RecipientRow r, string salutationOverride, bool htmlEscape)
    {
        string hitap = !string.IsNullOrWhiteSpace(salutationOverride)
            ? salutationOverride.Trim()
            : (!string.IsNullOrWhiteSpace(r.Hitap) ? r.Hitap.Trim() : "Sayın");
        string Esc(string s) => htmlEscape ? WebUtility.HtmlEncode(s) : s;
        return template
            .Replace("{Hitap}", Esc(hitap)).Replace("{Ad}", Esc(r.Ad)).Replace("{Soyad}", Esc(r.Soyad))
            .Replace("{AdSoyad}", Esc(r.AdSoyad)).Replace("{Ünvan}", Esc(r.Unvan))
            .Replace("{Şirket}", Esc(r.Sirket)).Replace("{Sirket}", Esc(r.Sirket));
    }

    public async Task TestConnectionAsync(MailAccount account, CancellationToken ct = default)
    {
        using var client = await ConnectAndAuthenticateAsync(account, ct);
        await client.DisconnectAsync(true, ct);
    }

    public async Task SendAsync(
        MailAccount account, RecipientRow recipient, string subjectTemplate, string bodyTemplate,
        string salutationOverride, bool htmlMode, bool includeSignature, IReadOnlyList<string> attachments,
        CancellationToken ct = default)
    {
        var message = new MimeMessage();
        string fromName = string.IsNullOrWhiteSpace(account.SenderTitle) ? account.SenderName : $"{account.SenderName} - {account.SenderTitle}";
        message.From.Add(new MailboxAddress(fromName, account.SenderEmail));
        message.To.Add(new MailboxAddress(recipient.AdSoyad, recipient.EPosta.Trim()));
        message.Subject = RenderTemplate(subjectTemplate, recipient, salutationOverride, false);

        string renderedBody = RenderTemplate(bodyTemplate, recipient, salutationOverride, htmlMode);
        var builder = new BodyBuilder();

        if (htmlMode)
        {
            var sb = new StringBuilder(renderedBody.Replace("\r\n", "<br>").Replace("\n", "<br>"));
            if (includeSignature && !string.IsNullOrWhiteSpace(account.Signature))
            {
                string sigHtml = account.Signature.Contains('<') ? account.Signature : WebUtility.HtmlEncode(account.Signature).Replace("\n", "<br>");
                sb.Append($"<br><br><div style='color:#475569;font-size:12px;'>{sigHtml}</div>");
            }
            if (includeSignature && !string.IsNullOrWhiteSpace(account.LogoBase64))
            {
                byte[] logoBytes = Convert.FromBase64String(account.LogoBase64);
                var logoPart = builder.LinkedResources.Add("logo.png", logoBytes, ContentType.Parse("image/png"));
                logoPart.ContentId = MimeUtils.GenerateMessageId();
                sb.Append($"<br><img src='cid:{logoPart.ContentId}' alt='Logo' />");
            }
            builder.HtmlBody = sb.ToString();
        }
        else
        {
            var sb = new StringBuilder(renderedBody);
            if (includeSignature && !string.IsNullOrWhiteSpace(account.Signature))
            {
                string plainSig = System.Text.RegularExpressions.Regex.Replace(account.Signature, "<[^>]+>", "");
                sb.Append("\r\n\r\n--\r\n").Append(plainSig);
            }
            builder.TextBody = sb.ToString();
        }

        foreach (string file in attachments)
            if (File.Exists(file)) builder.Attachments.Add(file);

        message.Body = builder.ToMessageBody();

        Exception? lastError = null;
        for (int attempt = 1; attempt <= 2; attempt++)
        {
            try
            {
                using var client = await ConnectAndAuthenticateAsync(account, ct);
                await client.SendAsync(message, ct);
                await client.DisconnectAsync(true, ct);
                return;
            }
            catch (Exception ex) when (attempt == 1 && !ct.IsCancellationRequested)
            {
                lastError = ex;
                await Task.Delay(1500, ct);
            }
        }
        throw lastError ?? new Exception("SMTP gönderimi başarısız.");
    }

    private static async Task<SmtpClient> ConnectAndAuthenticateAsync(MailAccount account, CancellationToken ct)
    {
        var client = new SmtpClient { Timeout = 30000 };
        SecureSocketOptions socketOpt = account.Port == 465
            ? SecureSocketOptions.SslOnConnect
            : (account.UseSslTls ? SecureSocketOptions.StartTlsWhenAvailable : SecureSocketOptions.None);
        await client.ConnectAsync(account.SmtpHost.Trim(), account.Port, socketOpt, ct);
        string password = DpapiHelper.Unprotect(account.EncryptedPassword);
        if (!string.IsNullOrEmpty(account.Username))
            await client.AuthenticateAsync(account.Username.Trim(), password, ct);
        return client;
    }
}
