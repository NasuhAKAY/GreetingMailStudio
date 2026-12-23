using GreetingMailStudio.Models;
using GreetingMailStudio.Services;

namespace GreetingMailStudio.Forms;

public sealed class AccountManagerForm : Form
{
    private readonly List<MailAccount> _accounts;
    private readonly MailService _mailService = new();
    private readonly ListBox _lstAccounts = new();
    private readonly ComboBox _cmbTemplate = new();
    private readonly TextBox _txtName = new(), _txtSenderName = new(), _txtTitle = new(), _txtEmail = new(), _txtHost = new(), _txtUser = new(), _txtPass = new(), _txtSignature = new();
    private readonly NumericUpDown _numPort = new();
    private readonly CheckBox _chkSsl = new(), _chkDpapi = new(), _chkDefault = new();
    private readonly PictureBox _picLogo = new();
    private MailAccount? _current;
    private string? _logoBase64;
    public int? SelectedAccountId { get; private set; }

    public AccountManagerForm(List<MailAccount> accounts, int? currentSelectedId)
    {
        _accounts = accounts.Select(CloneAccount).ToList();
        SelectedAccountId = currentSelectedId;
        Text = "GreetingMail Studio — SMTP & Office 365 Hesap Yönetimi";
        Size = new Size(990, 565);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = ModernTheme.SlateBg;
        BuildUi();
        RefreshList();
        if (_accounts.Count > 0)
        {
            int idx = _accounts.FindIndex(a => a.Id == currentSelectedId);
            _lstAccounts.SelectedIndex = idx >= 0 ? idx : 0;
        }
    }

    private void BuildUi()
    {
        var grpList = new GroupBox { Text = "Kayıtlı E-Mail Hesapları", Location = new Point(12, 12), Size = new Size(195, 445), BackColor = ModernTheme.Surface };
        _lstAccounts.Dock = DockStyle.Fill; _lstAccounts.BorderStyle = BorderStyle.None; _lstAccounts.SelectedIndexChanged += (_, _) => OnSelectAccount();
        grpList.Controls.Add(_lstAccounts);
        var btnNew = new Button { Text = "+ Yeni Hesap", Location = new Point(12, 468), Size = new Size(120, 36) };
        ModernTheme.StyleOutlineButton(btnNew);
        btnNew.Click += (_, _) => AddNewAccount();

        var grpForm = new GroupBox { Text = "Hesap Bilgileri ve Sunucu Ayarları", Location = new Point(218, 12), Size = new Size(435, 445), BackColor = ModernTheme.Surface };
        int y = 28;
        _cmbTemplate.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbTemplate.Items.AddRange(new object[] { "Office 365 (Microsoft 365)", "Gmail (Google)", "Yandex Mail", "Özel SMTP (cPanel / Custom)" });
        _cmbTemplate.SelectedIndexChanged += (_, _) => ApplyTemplateDefaults();
        _numPort.Minimum = 1; _numPort.Maximum = 65535; _numPort.Value = 587;
        _chkSsl.Text = "SSL / TLS Kullan"; _chkSsl.Checked = true;
        _txtPass.UseSystemPasswordChar = true;
        _chkDpapi.Text = "Şifreyi Güvenli Sakla (DPAPI)"; _chkDpapi.Checked = true;
        _chkDefault.Text = "Varsayılan Gönderen Yap";

        AddRow(grpForm, "Hazır Şablon / Servis:", _cmbTemplate, ref y);
        AddRow(grpForm, "Hesap Tanımı:", _txtName, ref y);
        AddRow(grpForm, "Gönderen Ad Soyad:", _txtSenderName, ref y);
        AddRow(grpForm, "Gönderen Ünvan/Ek:", _txtTitle, ref y);
        AddRow(grpForm, "E-Posta Adresi:", _txtEmail, ref y);
        AddRow(grpForm, "SMTP Sunucusu:", _txtHost, ref y);

        var pnlPort = new Panel { Location = new Point(155, y), Size = new Size(265, 28) };
        _numPort.Location = new Point(0, 2); _numPort.Width = 80;
        _chkSsl.Location = new Point(92, 4); _chkSsl.Width = 165;
        pnlPort.Controls.AddRange(new Control[] { _numPort, _chkSsl });
        grpForm.Controls.Add(new Label { Text = "Port Numarası:", Location = new Point(12, y + 6), Width = 140 });
        grpForm.Controls.Add(pnlPort); y += 34;

        AddRow(grpForm, "Kullanıcı Adı:", _txtUser, ref y);
        AddRow(grpForm, "Şifre:", _txtPass, ref y);
        _chkDpapi.Location = new Point(155, y); _chkDpapi.Width = 250; grpForm.Controls.Add(_chkDpapi); y += 26;
        _chkDefault.Location = new Point(155, y); _chkDefault.Width = 250; grpForm.Controls.Add(_chkDefault);

        var btnTest = new Button { Text = "Bağlantıyı Test Et", Location = new Point(218, 468), Size = new Size(150, 36) };
        ModernTheme.StyleOutlineButton(btnTest);
        btnTest.Click += async (_, _) => await TestCurrentConnectionAsync();

        var grpSig = new GroupBox { Text = "İmza (mailin altına eklenir)", Location = new Point(664, 12), Size = new Size(300, 445), BackColor = ModernTheme.Surface };
        _txtSignature.Multiline = true; _txtSignature.ScrollBars = ScrollBars.Vertical;
        _txtSignature.Location = new Point(12, 26); _txtSignature.Size = new Size(276, 212);
        var btnLogo = new Button { Text = "Logo Seç", Location = new Point(12, 252), Size = new Size(92, 30) };
        ModernTheme.StyleOutlineButton(btnLogo);
        btnLogo.Click += (_, _) => PickLogo();
        var btnRemoveLogo = new Button { Text = "Kaldır", Location = new Point(12, 288), Size = new Size(92, 30) };
        ModernTheme.StyleOutlineButton(btnRemoveLogo);
        btnRemoveLogo.Click += (_, _) => { _logoBase64 = null; _picLogo.Image = null; };
        _picLogo.Location = new Point(114, 252); _picLogo.Size = new Size(174, 92);
        _picLogo.BorderStyle = BorderStyle.FixedSingle; _picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        grpSig.Controls.AddRange(new Control[] { _txtSignature, btnLogo, btnRemoveLogo, _picLogo });

        var btnDelete = new Button { Text = "Sil", Location = new Point(745, 468), Size = new Size(98, 36) };
        ModernTheme.StyleButton(btnDelete, ModernTheme.Danger, Color.White);
        btnDelete.Click += (_, _) => { if (_lstAccounts.SelectedIndex >= 0) { _accounts.RemoveAt(_lstAccounts.SelectedIndex); RefreshList(); } };
        var btnSave = new Button { Text = "Kaydet", Location = new Point(853, 468), Size = new Size(111, 36) };
        ModernTheme.StyleButton(btnSave, ModernTheme.Success, Color.White);
        btnSave.Click += (_, _) => SaveAndClose();

        Controls.AddRange(new Control[] { grpList, btnNew, grpForm, btnTest, grpSig, btnDelete, btnSave });
    }

    private static void AddRow(GroupBox grp, string label, Control ctrl, ref int y)
    {
        grp.Controls.Add(new Label { Text = label, Location = new Point(12, y + 5), Width = 140 });
        ctrl.Location = new Point(155, y); ctrl.Width = 262;
        grp.Controls.Add(ctrl); y += 34;
    }

    private void ApplyTemplateDefaults()
    {
        switch (_cmbTemplate.SelectedItem?.ToString())
        {
            case "Gmail (Google)": _txtHost.Text = "smtp.gmail.com"; _numPort.Value = 587; _chkSsl.Checked = true; break;
            case "Yandex Mail": _txtHost.Text = "smtp.yandex.com"; _numPort.Value = 465; _chkSsl.Checked = true; break;
            case "Office 365 (Microsoft 365)": _txtHost.Text = "smtp.office365.com"; _numPort.Value = 587; _chkSsl.Checked = true; break;
        }
    }

    private void PickLogo()
    {
        using var ofd = new OpenFileDialog { Filter = "Görseller|*.png;*.jpg;*.jpeg;*.gif" };
        if (ofd.ShowDialog() != DialogResult.OK) return;
        byte[] bytes = File.ReadAllBytes(ofd.FileName);
        _logoBase64 = Convert.ToBase64String(bytes);
        using var ms = new MemoryStream(bytes);
        _picLogo.Image = Image.FromStream(ms);
    }

    private void RefreshList() { _lstAccounts.Items.Clear(); foreach (var a in _accounts) _lstAccounts.Items.Add(a.DisplayLabel); }

    private void OnSelectAccount()
    {
        if (_lstAccounts.SelectedIndex < 0 || _lstAccounts.SelectedIndex >= _accounts.Count) return;
        _current = _accounts[_lstAccounts.SelectedIndex];
        _cmbTemplate.SelectedItem = _current.ProviderTemplate;
        _txtName.Text = _current.AccountName; _txtSenderName.Text = _current.SenderName; _txtTitle.Text = _current.SenderTitle;
        _txtEmail.Text = _current.SenderEmail; _txtHost.Text = _current.SmtpHost; _numPort.Value = Math.Clamp(_current.Port, 1, 65535);
        _chkSsl.Checked = _current.UseSslTls; _txtUser.Text = _current.Username; _txtPass.Text = DpapiHelper.Unprotect(_current.EncryptedPassword);
        _chkDpapi.Checked = _current.SaveWithDpapi; _chkDefault.Checked = _current.IsDefault; _txtSignature.Text = _current.Signature;
        _logoBase64 = _current.LogoBase64;
        if (!string.IsNullOrWhiteSpace(_logoBase64)) { using var ms = new MemoryStream(Convert.FromBase64String(_logoBase64)); _picLogo.Image = Image.FromStream(ms); }
        else _picLogo.Image = null;
    }

    private void AddNewAccount()
    {
        int nextId = (_accounts.Count == 0 ? 0 : _accounts.Max(a => a.Id)) + 1;
        _accounts.Add(new MailAccount { Id = nextId, AccountName = $"Yeni Hesap {nextId}", IsDefault = _accounts.Count == 0 });
        RefreshList();
        _lstAccounts.SelectedIndex = _accounts.Count - 1;
    }

    private MailAccount BuildFromForm() => new()
    {
        Id = _current?.Id ?? ((_accounts.Count == 0 ? 0 : _accounts.Max(a => a.Id)) + 1),
        ProviderTemplate = _cmbTemplate.SelectedItem?.ToString() ?? "Özel SMTP (cPanel / Custom)",
        AccountName = _txtName.Text.Trim(), SenderName = _txtSenderName.Text.Trim(), SenderTitle = _txtTitle.Text.Trim(),
        SenderEmail = _txtEmail.Text.Trim(), SmtpHost = _txtHost.Text.Trim(), Port = (int)_numPort.Value,
        UseSslTls = _chkSsl.Checked, Username = _txtUser.Text.Trim(),
        EncryptedPassword = DpapiHelper.Protect(_txtPass.Text, _chkDpapi.Checked),
        SaveWithDpapi = _chkDpapi.Checked, IsDefault = _chkDefault.Checked, Signature = _txtSignature.Text, LogoBase64 = _logoBase64
    };

    private async Task TestCurrentConnectionAsync()
    {
        try { await _mailService.TestConnectionAsync(BuildFromForm()); MessageBox.Show("SMTP bağlantısı başarılı.", "Test Başarılı"); }
        catch (Exception ex) { MessageBox.Show($"Bağlantı hatası: {ex.Message}", "Test Başarısız"); }
    }

    private void SaveAndClose()
    {
        if (_current != null && _lstAccounts.SelectedIndex >= 0)
        {
            var updated = BuildFromForm();
            if (updated.IsDefault) foreach (var a in _accounts) a.IsDefault = false;
            _accounts[_lstAccounts.SelectedIndex] = updated;
            SelectedAccountId = updated.Id;
        }
        DialogResult = DialogResult.OK; Close();
    }

    public List<MailAccount> GetResultAccounts() => _accounts;

    private static MailAccount CloneAccount(MailAccount a) => new()
    {
        Id = a.Id, ProviderTemplate = a.ProviderTemplate, AccountName = a.AccountName, SenderName = a.SenderName,
        SenderTitle = a.SenderTitle, SenderEmail = a.SenderEmail, SmtpHost = a.SmtpHost, Port = a.Port,
        UseSslTls = a.UseSslTls, Username = a.Username, EncryptedPassword = a.EncryptedPassword,
        SaveWithDpapi = a.SaveWithDpapi, IsDefault = a.IsDefault, Signature = a.Signature, LogoBase64 = a.LogoBase64
    };
}
