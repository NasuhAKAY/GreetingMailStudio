namespace GreetingMailStudio.Forms;

public sealed class TermsForm : Form
{
    public bool Accepted { get; private set; }

    public TermsForm(bool readOnly = false)
    {
        Text = "GreetingMail Studio — Kullanım Koşulları";
        Size = new Size(640, 440);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = ModernTheme.SlateBg;

        var txt = new TextBox
        {
            Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Top, Height = 320, BackColor = ModernTheme.Surface,
            Font = new Font("Segoe UI", 9.5F),
            Text = "GREETINGMAIL STUDIO — KULLANIM KOŞULLARI\r\n\r\n1. Yalnızca kurumsal kutlama ve tebrik iletişimleri içindir. Reklam/kampanya maili göndermeyin.\r\n2. 6563 sayılı Kanun, İYS ve 6698 sayılı KVKK mevzuatına uymak kullanıcının sorumluluğundadır.\r\n3. Sağlayıcı günlük gönderim limitlerine uyun.\r\n4. Açık kaynak / ücretsiz olarak 'olduğu gibi' sunulur."
        };
        var chk = new CheckBox { Text = "Kullanım Koşullarını okudum ve kabul ediyorum.", Location = new Point(16, 336), Width = 380, Checked = readOnly };
        var btnOk = new Button { Text = readOnly ? "Kapat" : "Kabul Et ve Devam Et", Location = new Point(435, 332), Size = new Size(180, 34), Enabled = readOnly };
        ModernTheme.StyleButton(btnOk, ModernTheme.Navy, Color.White);
        chk.CheckedChanged += (_, _) => { if (!readOnly) btnOk.Enabled = chk.Checked; };
        btnOk.Click += (_, _) => { Accepted = true; DialogResult = DialogResult.OK; Close(); };
        Controls.AddRange(new Control[] { txt, chk, btnOk });
    }
}
