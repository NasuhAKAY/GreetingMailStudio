namespace GreetingMailStudio.Models;

public enum RecipientStatus
{
    Bekliyor,
    Gonderiliyor,
    Gonderildi,
    Basarisiz,
    Atlandi
}

public sealed class RecipientRow
{
    public string Hitap { get; set; } = "Sayın";
    public string Ad { get; set; } = "";
    public string Soyad { get; set; } = "";
    public string EPosta { get; set; } = "";
    public string Unvan { get; set; } = "";
    public string Sirket { get; set; } = "";
    public RecipientStatus Durum { get; set; } = RecipientStatus.Bekliyor;
    public string HataDetay { get; set; } = "";

    public string AdSoyad => $"{Ad} {Soyad}".Trim();
}

public sealed class MailAccount
{
    public int Id { get; set; }
    public string ProviderTemplate { get; set; } = "Office 365 (Microsoft 365)";
    public string AccountName { get; set; } = "";
    public string SenderName { get; set; } = "";
    public string SenderTitle { get; set; } = "";
    public string SenderEmail { get; set; } = "";
    public string SmtpHost { get; set; } = "smtp.office365.com";
    public int Port { get; set; } = 587;
    public bool UseSslTls { get; set; } = true;
    public string Username { get; set; } = "";
    public string EncryptedPassword { get; set; } = "";
    public bool SaveWithDpapi { get; set; } = true;
    public bool IsDefault { get; set; }
    public string Signature { get; set; } = "";
    public string? LogoBase64 { get; set; }

    public string DisplayLabel => string.IsNullOrWhiteSpace(AccountName)
        ? $"{SenderName} <{SenderEmail}>"
        : AccountName;
}

public sealed class SendHistoryRecord
{
    public long Id { get; set; }
    public string SentAt { get; set; } = "";
    public string SenderAccount { get; set; } = "";
    public string RecipientEmail { get; set; } = "";
    public string RecipientName { get; set; } = "";
    public string Subject { get; set; } = "";
    public bool IsSuccess { get; set; }
    public string StatusMessage { get; set; } = "";
}

public sealed class AppSettings
{
    public bool TermsAccepted { get; set; }
    public int? SelectedAccountId { get; set; }
    public string Language { get; set; } = "en";
    public string Subject { get; set; } = "{Hitap} {AdSoyad}, Yeni Yılınız Kutlu Olsun";
    public string SalutationPrefix { get; set; } = "Sayın";
    public bool HtmlMode { get; set; } = true;
    public string Body { get; set; } =
        "{Hitap} {AdSoyad},\r\n\r\nYeni yılın size, ailenize ve {Şirket} ailesine sağlık, mutluluk ve başarı getirmesini dileriz.\r\n\r\nSaygılarımızla,";
    public bool IncludeSignature { get; set; } = true;
    public int DelaySeconds { get; set; } = 5;
    public List<MailAccount> Accounts { get; set; } = new();
}
