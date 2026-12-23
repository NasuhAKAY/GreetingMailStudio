using GreetingMailStudio.Services;

namespace GreetingMailStudio.Forms;

public sealed class HelpForm : Form
{
    public HelpForm()
    {
        Text = "GreetingMail Studio — Nasıl Kullanılır";
        Size = new Size(780, 560);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = ModernTheme.SlateBg;

        var txt = new TextBox
        {
            Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill,
            BackColor = ModernTheme.Surface, Font = new Font("Segoe UI", 9.5F),
            Text = "1. Gönderen hesabı ekleyin ve Bağlantıyı Test Et ile deneyin.\r\n2. Excel Yükle ile .xlsx/.csv seçin veya Örnek Excel Oluştur kullanın.\r\n3. {Hitap} {Ad} {Soyad} {AdSoyad} {Ünvan} {Şirket} değişkenlerini kullanın.\r\n4. HTML İçi Resim ve Ek Dosya Ekle ile içerik ekleyin.\r\n5. İmzayı hesap penceresinden düzenleyin.\r\n6. Gecikme süresi için en az 3-5 saniye önerilir.\r\n7. Önce test gönderin; Duraklat ve Durdur ile süreci yönetin.\r\n8. Gönderim Raporları üzerinden geçmişi inceleyin ve Excel'e aktarın."
        };
        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 54, BackColor = ModernTheme.Surface };
        var btnSample = new Button { Text = "Örnek Excel Oluştur", Location = new Point(14, 12), Size = new Size(180, 32) };
        ModernTheme.StyleButton(btnSample, ModernTheme.Navy, Color.White);
        btnSample.Click += (_, _) =>
        {
            using var sfd = new SaveFileDialog { Filter = "Excel Dosyası|*.xlsx", FileName = "Ornek_Alici_Listesi.xlsx" };
            if (sfd.ShowDialog() == DialogResult.OK) { ExcelService.CreateSampleTemplate(sfd.FileName); MessageBox.Show("Örnek Excel oluşturuldu.", "Bilgi"); }
        };
        bottom.Controls.Add(btnSample);
        Controls.AddRange(new Control[] { txt, bottom });
    }
}
