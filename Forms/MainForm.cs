using System.ComponentModel;
using GreetingMailStudio.Models;
using GreetingMailStudio.Services;

namespace GreetingMailStudio.Forms;

public sealed class MainForm : Form
{
    private readonly LocalStorageService _storage = new();
    private readonly MailService _mailService = new();
    private readonly LocalizationService _localization = new();
    private AppSettings _settings;
    private readonly BindingList<RecipientRow> _recipients = new();
    private readonly List<string> _attachments = new();

    private readonly ComboBox _cmbSender = new();
    private readonly DataGridView _grid = new();
    private readonly Label _lblSummary = new(), _lblAttachments = new(), _lblInlineImages = new(), _lblSignaturePreview = new();
    private readonly TextBox _txtSubject = new(), _txtPrefix = new(), _txtBody = new();
    private readonly CheckBox _chkHtml = new(), _chkSignature = new();
    private readonly NumericUpDown _numDelay = new();
    private readonly RichTextBox _txtLog = new();
    private readonly ToolStripStatusLabel _statusLabel = new("Hazır");
    private readonly Button _btnSend = new(), _btnPause = new(), _btnStop = new();

    private SplitContainer? _split;
    private CancellationTokenSource? _cts;
    private volatile bool _isPaused;
    private bool _isSending;
    private bool _splitterAppliedOnce;
    private bool _userAdjustedSplitter;

    public MainForm()
    {
        _settings = _storage.LoadSettings();
        _localization.Load(_settings.Language);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "GreetingMail Studio — Kurumsal Tebrik & İlişki İletişimi";
        Size = new Size(1340, 800);
        MinimumSize = new Size(1024, 660);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        BackColor = ModernTheme.SlateBg;
        Font = new Font("Segoe UI", 9F);

        BuildLayout();
        ConfigureGridColumns();
        LoadFromSettings();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        BeginInvoke(new Action(() =>
        {
            if (_split != null)
            {
                _split.Panel1MinSize = 200;
                _split.Panel2MinSize = 320;
            }
            ApplyProportionalSplitter(force: true);
            _splitterAppliedOnce = true;
        }));

        if (!_settings.TermsAccepted)
        {
            using var terms = new TermsForm(false);
            if (terms.ShowDialog(this) == DialogResult.OK && terms.Accepted)
            {
                _settings.TermsAccepted = true;
                _storage.SaveSettings(_settings);
            }
            else
            {
                Close();
            }
        }
    }

    private void ApplyProportionalSplitter(bool force = false)
    {
        if (_split == null) return;
        if (!force && (_userAdjustedSplitter || !_splitterAppliedOnce)) return;

        int w = _split.ClientSize.Width;
        if (w <= 0) return;

        int min1 = _split.Panel1MinSize;
        int min2 = _split.Panel2MinSize;
        if (w < min1 + min2) return;

        int target = (int)(w * 0.50);
        _split.SplitterDistance = Math.Clamp(target, min1, w - min2);
    }

    private void BuildLayout()
    {
        // Dock sırası: önce Fill, sonra Top ve Bottom
        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            BackColor = ModernTheme.SlateBg,
            Padding = new Padding(8),
            FixedPanel = FixedPanel.None
        };
        split.SplitterMoved += (_, _) =>
        {
            if (_splitterAppliedOnce && split.Focused)
                _userAdjustedSplitter = true;
        };
        split.Resize += (_, _) => ApplyProportionalSplitter(force: false);
        _split = split;
        Controls.Add(split);

        var actionBar = new Panel { Dock = DockStyle.Top, Height = 52, Padding = new Padding(12, 9, 12, 7), BackColor = ModernTheme.Surface };
        var actionFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, FlowDirection = FlowDirection.LeftToRight };
        actionFlow.Controls.Add(new Label { Text = "Gönderen Hesap:", AutoSize = true, Margin = new Padding(2, 8, 6, 0), ForeColor = ModernTheme.TextMuted });
        _cmbSender.DropDownStyle = ComboBoxStyle.DropDownList; _cmbSender.Width = 220; _cmbSender.Margin = new Padding(0, 3, 8, 0);

        var btnSmtp = new Button { Text = "SMTP / Office 365", Size = new Size(140, 32), Margin = new Padding(0, 1, 8, 0) };
        ModernTheme.StyleOutlineButton(btnSmtp);
        btnSmtp.Click += (_, _) => OpenAccountManager();

        var btnReports = new Button { Text = "Gönderim Raporları", Size = new Size(145, 32), Margin = new Padding(0, 1, 8, 0) };
        ModernTheme.StyleOutlineButton(btnReports);
        btnReports.Click += (_, _) => { using var f = new ReportsForm(_storage); f.ShowDialog(this); };

        var btnHelp = new Button { Text = "Nasıl Kullanılır", Size = new Size(128, 32), Margin = new Padding(0, 1, 12, 0) };
        ModernTheme.StyleButton(btnHelp, ModernTheme.AccentOrange, Color.White);
        btnHelp.Click += (_, _) => { using var f = new HelpForm(); f.ShowDialog(this); };

        var lblWarn = new Label { Text = "Yalnızca kutlama ve tebrik iletişimleri içindir.", AutoSize = true, Margin = new Padding(4, 8, 0, 0), ForeColor = ModernTheme.TextMuted };
        actionFlow.Controls.AddRange(new Control[] { _cmbSender, btnSmtp, btnReports, btnHelp, lblWarn });
        actionBar.Controls.Add(actionFlow);
        Controls.Add(actionBar);

        var brandBar = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = ModernTheme.HeaderDark, Padding = new Padding(14, 0, 14, 0) };
        brandBar.Controls.Add(new Label
        {
            Text = "GREETINGMAIL STUDIO",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            Location = new Point(14, 11),
            AutoSize = true
        });
        brandBar.Controls.Add(new Label
        {
            Text = "Yılbaşı · Bayram · Özel Gün İletişimi (Açık Kaynak)",
            ForeColor = Color.FromArgb(148, 163, 184),
            Font = new Font("Segoe UI", 9F),
            Location = new Point(235, 13),
            AutoSize = true
        });
        Controls.Add(brandBar);

        var statusStrip = new StatusStrip { BackColor = ModernTheme.Surface, Dock = DockStyle.Bottom };
        var linkTerms = new ToolStripStatusLabel("Kullanım Koşulları") { IsLink = true };
        linkTerms.Click += (_, _) => { using var f = new TermsForm(true); f.ShowDialog(this); };

        var currentLangName = LocalizationService.SupportedLanguages.First(x => x.Code == _localization.CurrentLanguage).Name;
        var langButton = new ToolStripDropDownButton($"🌐 {currentLangName}");
        foreach (var (code, name, rtl) in LocalizationService.SupportedLanguages)
        {
            var item = new ToolStripMenuItem(name) { Tag = code };
            item.Click += (_, _) => ChangeLanguage(code);
            langButton.DropDownItems.Add(item);
        }

        statusStrip.Items.AddRange(new ToolStripItem[] { _statusLabel, new ToolStripStatusLabel { Spring = true }, langButton, linkTerms });
        Controls.Add(statusStrip);

        var logCard = new Panel { Dock = DockStyle.Bottom, Height = 112, Padding = new Padding(8, 2, 8, 8), BackColor = ModernTheme.SlateBg };
        _txtLog.Dock = DockStyle.Fill;
        _txtLog.ReadOnly = true;
        _txtLog.BorderStyle = BorderStyle.None;
        _txtLog.BackColor = ModernTheme.ConsoleBg;
        _txtLog.ForeColor = ModernTheme.ConsoleText;
        _txtLog.Font = new Font("Consolas", 9F);
        logCard.Controls.Add(_txtLog);
        Controls.Add(logCard);

        // Sol Kart: Alıcı Listesi
        var leftCard = new Panel { Dock = DockStyle.Fill, BackColor = ModernTheme.Surface, Padding = new Padding(10) };
        split.Panel1.Controls.Add(leftCard);

        var leftToolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(0, 2, 0, 6) };
        var btnExcel = new Button { Text = "Excel Yükle", Size = new Size(115, 30) };
        ModernTheme.StyleButton(btnExcel, ModernTheme.Navy, Color.White);
        btnExcel.Click += (_, _) => ImportExcel();
        var btnAdd = new Button { Text = "+ Ekle", Size = new Size(74, 30) }; ModernTheme.StyleOutlineButton(btnAdd); btnAdd.Click += (_, _) => AddManualRecipient();
        var btnDel = new Button { Text = "Sil", Size = new Size(66, 30) }; ModernTheme.StyleOutlineButton(btnDel); btnDel.Click += (_, _) => DeleteSelectedRow();
        var btnClear = new Button { Text = "Temizle", Size = new Size(82, 30) }; ModernTheme.StyleOutlineButton(btnClear); btnClear.Click += (_, _) => ClearRecipients();
        leftToolbar.Controls.AddRange(new Control[] { btnExcel, btnAdd, btnDel, btnClear });

        ModernTheme.StyleGrid(_grid);
        _grid.Dock = DockStyle.Fill;
        _grid.AutoGenerateColumns = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.DataSource = _recipients;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.KeyDown += (_, e) => { if (e.KeyCode == Keys.Delete) DeleteSelectedRow(); };
        var ctxMenu = new ContextMenuStrip(); ctxMenu.Items.Add("Seçili Satırı Sil", null, (_, _) => DeleteSelectedRow());
        _grid.ContextMenuStrip = ctxMenu;

        _lblSummary.Dock = DockStyle.Bottom; _lblSummary.Height = 28; _lblSummary.ForeColor = ModernTheme.TextMuted;
        _lblSummary.Text = "Toplam: 0 | Bekleyen: 0 | Başarılı: 0 | Hata: 0";
        leftCard.Controls.Add(_grid);
        leftCard.Controls.Add(leftToolbar);
        leftCard.Controls.Add(_lblSummary);

        // Sağ Kart: TableLayoutPanel
        var rightCard = new Panel { Dock = DockStyle.Fill, BackColor = ModernTheme.Surface, Padding = new Padding(12) };
        split.Panel2.Controls.Add(rightCard);

        var tlp = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6
        };
        tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
        tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        rightCard.Controls.Add(tlp);

        // Satır 0: Konu
        var rowSub = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        rowSub.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
        rowSub.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        rowSub.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        rowSub.Controls.Add(new Label { Text = "E-Mail Konusu:", Anchor = AnchorStyles.Left | AnchorStyles.Bottom, ForeColor = ModernTheme.TextMuted }, 0, 0);
        _txtSubject.Dock = DockStyle.Fill; _txtSubject.Margin = new Padding(0, 5, 8, 5);
        _chkHtml.Text = "HTML Modu"; _chkHtml.AutoSize = true; _chkHtml.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        rowSub.Controls.Add(_txtSubject, 1, 0);
        rowSub.Controls.Add(_chkHtml, 2, 0);
        tlp.Controls.Add(rowSub, 0, 0);

        // Satır 1: Hitap
        var rowPre = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        rowPre.Controls.Add(new Label { Text = "Hitap Öneki (Sayın, Dear):", AutoSize = true, Margin = new Padding(0, 9, 8, 0), ForeColor = ModernTheme.TextMuted });
        _txtPrefix.Width = 160; _txtPrefix.Margin = new Padding(0, 4, 0, 0);
        rowPre.Controls.Add(_txtPrefix);
        tlp.Controls.Add(rowPre, 0, 1);

        // Satır 2: Değişkenler
        var varFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, AutoScroll = true };
        varFlow.Controls.Add(new Label { Text = "Değişkenler:", AutoSize = true, Margin = new Padding(0, 8, 8, 0), ForeColor = ModernTheme.TextMuted });
        foreach (string v in new[] { "{Hitap}", "{Ad}", "{Soyad}", "{AdSoyad}", "{Ünvan}", "{Şirket}" })
        {
            var b = new Button { Text = v, Size = new Size(76, 28), Margin = new Padding(0, 3, 5, 0) };
            ModernTheme.StyleOutlineButton(b);
            b.Click += (_, _) => InsertAtCursor(_txtBody, v);
            varFlow.Controls.Add(b);
        }
        tlp.Controls.Add(varFlow, 0, 2);

        // Satır 3: Gövde
        _txtBody.Dock = DockStyle.Fill; _txtBody.Multiline = true; _txtBody.ScrollBars = ScrollBars.Both;
        _txtBody.Font = new Font("Segoe UI", 9.5F);
        tlp.Controls.Add(_txtBody, 0, 3);

        // Satır 4: Ekler & İmza
        var rowMedia = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Padding = new Padding(0, 6, 0, 0) };
        rowMedia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        rowMedia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        rowMedia.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        rowMedia.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        var attachFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        var btnAttach = new Button { Text = "Ek Dosya Ekle", Size = new Size(125, 30), Margin = new Padding(0, 0, 8, 0) };
        ModernTheme.StyleOutlineButton(btnAttach); btnAttach.Click += (_, _) => PickAttachments();
        _lblAttachments.AutoSize = true; _lblAttachments.Margin = new Padding(0, 8, 0, 0); _lblAttachments.Text = "Ek Dosyalar: (Yok)"; _lblAttachments.ForeColor = ModernTheme.TextMuted;
        attachFlow.Controls.AddRange(new Control[] { btnAttach, _lblAttachments });

        var inlineFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        var btnInline = new Button { Text = "HTML İçi Resim", Size = new Size(125, 30), Margin = new Padding(0, 0, 8, 0) };
        ModernTheme.StyleOutlineButton(btnInline); btnInline.Click += (_, _) => InsertInlineImage();
        _lblInlineImages.AutoSize = true; _lblInlineImages.Margin = new Padding(0, 8, 0, 0); _lblInlineImages.Text = "HTML Görselleri: (Yok)"; _lblInlineImages.ForeColor = ModernTheme.TextMuted;
        inlineFlow.Controls.AddRange(new Control[] { btnInline, _lblInlineImages });

        var sigTopFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(10, 4, 0, 0) };
        _chkSignature.Text = "İmza ekle"; _chkSignature.AutoSize = true;
        var linkEditSig = new LinkLabel { Text = "İmzayı Düzenle", AutoSize = true, Margin = new Padding(8, 2, 0, 0) };
        linkEditSig.Click += (_, _) => OpenAccountManager();
        sigTopFlow.Controls.AddRange(new Control[] { _chkSignature, linkEditSig });

        _lblSignaturePreview.Dock = DockStyle.Fill; _lblSignaturePreview.Padding = new Padding(10, 2, 0, 0); _lblSignaturePreview.ForeColor = ModernTheme.TextMuted;

        rowMedia.Controls.Add(attachFlow, 0, 0);
        rowMedia.Controls.Add(inlineFlow, 0, 1);
        rowMedia.Controls.Add(sigTopFlow, 1, 0);
        rowMedia.Controls.Add(_lblSignaturePreview, 1, 1);
        tlp.Controls.Add(rowMedia, 0, 4);

        // Satır 5: Gecikme & Gönder (dar panellerde bile kırpılmayan kompakt butonlar)
        var rowSend = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0) };
        var delayFlow = new FlowLayoutPanel { Dock = DockStyle.Left, WrapContents = false, AutoSize = true };
        delayFlow.Controls.Add(new Label { Text = "Gecikme (sn):", AutoSize = true, Margin = new Padding(0, 8, 6, 0), ForeColor = ModernTheme.TextMuted });
        _numDelay.Minimum = 0; _numDelay.Maximum = 300; _numDelay.Width = 62; _numDelay.Margin = new Padding(0, 3, 0, 0);
        delayFlow.Controls.Add(_numDelay);

        var btnFlow = new FlowLayoutPanel { Dock = DockStyle.Right, WrapContents = false, FlowDirection = FlowDirection.RightToLeft, AutoSize = true };
        _btnStop.Text = "Durdur"; _btnStop.Size = new Size(92, 36); _btnStop.Enabled = false; _btnStop.Margin = new Padding(6, 0, 0, 0);
        ModernTheme.StyleButton(_btnStop, ModernTheme.Danger, Color.White);
        _btnStop.Click += (_, _) => _cts?.Cancel();

        _btnPause.Text = "Duraklat"; _btnPause.Size = new Size(96, 36); _btnPause.Enabled = false; _btnPause.Margin = new Padding(6, 0, 0, 0);
        ModernTheme.StyleButton(_btnPause, ModernTheme.Warning, Color.White);
        _btnPause.Click += (_, _) => TogglePause();

        _btnSend.Text = "Gönder"; _btnSend.Size = new Size(104, 36); _btnSend.Margin = new Padding(0, 0, 0, 0);
        ModernTheme.StyleButton(_btnSend, ModernTheme.Success, Color.White);
        _btnSend.Click += async (_, _) => await StartSendingAsync();

        btnFlow.Controls.AddRange(new Control[] { _btnStop, _btnPause, _btnSend });
        rowSend.Controls.AddRange(new Control[] { delayFlow, btnFlow });
        tlp.Controls.Add(rowSend, 0, 5);
    }

    private void ConfigureGridColumns()
    {
        _grid.Columns.Clear();
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(RecipientRow.Hitap), HeaderText = "Hitap", FillWeight = 12 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(RecipientRow.Ad), HeaderText = "Ad", FillWeight = 16 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(RecipientRow.Soyad), HeaderText = "Soyad", FillWeight = 16 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(RecipientRow.EPosta), HeaderText = "E-Posta", FillWeight = 28 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(RecipientRow.Sirket), HeaderText = "Şirket", FillWeight = 18 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(RecipientRow.Durum), HeaderText = "Durum", FillWeight = 10 });
    }

    private void LoadFromSettings()
    {
        _txtSubject.Text = _settings.Subject; _chkHtml.Checked = _settings.HtmlMode; _txtPrefix.Text = _settings.SalutationPrefix;
        _txtBody.Text = _settings.Body; _chkSignature.Checked = _settings.IncludeSignature; _numDelay.Value = Math.Clamp(_settings.DelaySeconds, 0, 300);
        RefreshAccountCombo();
    }

    private void RefreshAccountCombo()
    {
        _cmbSender.Items.Clear();
        foreach (var acc in _settings.Accounts) _cmbSender.Items.Add(acc.DisplayLabel);
        if (_settings.Accounts.Count > 0)
        {
            int idx = _settings.Accounts.FindIndex(a => a.Id == _settings.SelectedAccountId);
            if (idx < 0) idx = _settings.Accounts.FindIndex(a => a.IsDefault);
            _cmbSender.SelectedIndex = idx >= 0 ? idx : 0;
            _lblSignaturePreview.Text = _settings.Accounts[_cmbSender.SelectedIndex].Signature;
        }
        else _lblSignaturePreview.Text = "";
    }

    private void OpenAccountManager()
    {
        using var dlg = new AccountManagerForm(_settings.Accounts, _settings.SelectedAccountId);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            _settings.Accounts = dlg.GetResultAccounts(); _settings.SelectedAccountId = dlg.SelectedAccountId;
            _storage.SaveSettings(_settings); RefreshAccountCombo();
        }
    }

    private void ImportExcel()
    {
        using var ofd = new OpenFileDialog { Filter = "Excel ve CSV|*.xlsx;*.csv" };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;
        var (added, invalid, dup) = ExcelService.LoadRecipients(ofd.FileName, _recipients.Select(r => r.EPosta), _txtPrefix.Text);
        foreach (var r in added) _recipients.Add(r);
        UpdateSummary();
        Log($"Excel yüklendi: +{added.Count} eklendi, {invalid} geçersiz, {dup} mükerrer atlandı.");
    }

    private void AddManualRecipient()
    {
        string email = Microsoft.VisualBasic.Interaction.InputBox("Alıcı E-Posta Adresi:", "Yeni Alıcı Ekle", "");
        if (!ExcelService.IsValidEmail(email)) { MessageBox.Show("Geçerli e-posta girin."); return; }
        if (_recipients.Any(r => r.EPosta.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase))) { MessageBox.Show("Adres zaten listede var."); return; }
        string ad = Microsoft.VisualBasic.Interaction.InputBox("Ad:", "Yeni Alıcı Ekle", "");
        string soyad = Microsoft.VisualBasic.Interaction.InputBox("Soyad:", "Yeni Alıcı Ekle", "");
        _recipients.Add(new RecipientRow { Hitap = string.IsNullOrWhiteSpace(_txtPrefix.Text) ? "Sayın" : _txtPrefix.Text.Trim(), Ad = ad.Trim(), Soyad = soyad.Trim(), EPosta = email.Trim() });
        UpdateSummary();
    }

    private void DeleteSelectedRow() { if (_grid.CurrentRow?.DataBoundItem is RecipientRow row) { _recipients.Remove(row); UpdateSummary(); } }

    private void ClearRecipients()
    {
        if (_recipients.Count == 0) return;
        if (MessageBox.Show("Tüm alıcı listesini temizlemek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes) { _recipients.Clear(); UpdateSummary(); }
    }

    private void PickAttachments() { using var ofd = new OpenFileDialog { Multiselect = true }; if (ofd.ShowDialog(this) == DialogResult.OK) { _attachments.AddRange(ofd.FileNames); _lblAttachments.Text = $"Ek Dosyalar: {_attachments.Count} dosya"; } }

    private void InsertInlineImage()
    {
        using var ofd = new OpenFileDialog { Filter = "Görseller|*.png;*.jpg;*.jpeg;*.gif" };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;
        InsertAtCursor(_txtBody, Environment.NewLine + $"<img src=\"{ofd.FileName}\" alt=\"Tebrik Kartı\" style=\"max-width:600px;\" />");
        _lblInlineImages.Text = $"HTML Görselleri: {Path.GetFileName(ofd.FileName)}";
        _chkHtml.Checked = true;
    }

    private static void InsertAtCursor(TextBox box, string text) { int pos = box.SelectionStart; box.Text = box.Text.Insert(pos, text); box.SelectionStart = pos + text.Length; box.Focus(); }

    private void TogglePause() { _isPaused = !_isPaused; _btnPause.Text = _isPaused ? "Devam Et" : "Duraklat"; _statusLabel.Text = _isPaused ? "Duraklatıldı" : "Gönderiliyor..."; }

    private async Task StartSendingAsync()
    {
        if (_isSending || _cmbSender.SelectedIndex < 0 || _recipients.Count == 0) return;
        _settings.Subject = _txtSubject.Text; _settings.HtmlMode = _chkHtml.Checked; _settings.SalutationPrefix = _txtPrefix.Text;
        _settings.Body = _txtBody.Text; _settings.IncludeSignature = _chkSignature.Checked; _settings.DelaySeconds = (int)_numDelay.Value;
        _settings.SelectedAccountId = _settings.Accounts[_cmbSender.SelectedIndex].Id;
        _storage.SaveSettings(_settings);

        var account = _settings.Accounts[_cmbSender.SelectedIndex];
        _cts = new CancellationTokenSource(); _isPaused = false; _isSending = true; SetSendingButtons(true);

        try
        {
            for (int i = 0; i < _recipients.Count; i++)
            {
                var row = _recipients[i];
                if (row.Durum == RecipientStatus.Gonderildi) { row.Durum = RecipientStatus.Atlandi; _grid.Refresh(); continue; }
                while (_isPaused && !_cts.IsCancellationRequested) await Task.Delay(250, _cts.Token);
                if (_cts.IsCancellationRequested) break;

                row.Durum = RecipientStatus.Gonderiliyor; _statusLabel.Text = $"Gönderiliyor: {row.EPosta} ({i + 1}/{_recipients.Count})"; _grid.Refresh(); UpdateSummary();

                try
                {
                    await _mailService.SendAsync(account, row, _txtSubject.Text, _txtBody.Text, _txtPrefix.Text, _chkHtml.Checked, _chkSignature.Checked, _attachments, _cts.Token);
                    row.Durum = RecipientStatus.Gonderildi; row.HataDetay = "";
                    _storage.InsertHistory(new SendHistoryRecord { SentAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), SenderAccount = account.SenderEmail, RecipientEmail = row.EPosta, RecipientName = row.AdSoyad, Subject = MailService.RenderTemplate(_txtSubject.Text, row, _txtPrefix.Text, false), IsSuccess = true, StatusMessage = "Gönderildi" });
                    Log($"Başarılı: {row.EPosta}");
                }
                catch (OperationCanceledException) { row.Durum = RecipientStatus.Atlandi; break; }
                catch (Exception ex)
                {
                    row.Durum = RecipientStatus.Basarisiz; row.HataDetay = ex.Message;
                    _storage.InsertHistory(new SendHistoryRecord { SentAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), SenderAccount = account.SenderEmail, RecipientEmail = row.EPosta, RecipientName = row.AdSoyad, Subject = MailService.RenderTemplate(_txtSubject.Text, row, _txtPrefix.Text, false), IsSuccess = false, StatusMessage = ex.Message });
                    Log($"Hata ({row.EPosta}): {ex.Message}");
                }

                _grid.Refresh(); UpdateSummary();
                if (i + 1 < _recipients.Count && _settings.DelaySeconds > 0 && !_cts.IsCancellationRequested)
                    await Task.Delay(TimeSpan.FromSeconds(_settings.DelaySeconds), _cts.Token);
            }
        }
        catch (OperationCanceledException) { Log("Gönderim kullanıcı tarafından durduruldu."); }
        finally { _isSending = false; _isPaused = false; SetSendingButtons(false); _statusLabel.Text = "Hazır"; UpdateSummary(); }
    }

    private void SetSendingButtons(bool sending) { _btnSend.Enabled = !sending; _btnPause.Enabled = sending; _btnStop.Enabled = sending; _btnPause.Text = "Duraklat"; }
    private void UpdateSummary() => _lblSummary.Text = $"Toplam: {_recipients.Count} | Bekleyen: {_recipients.Count(r => r.Durum == RecipientStatus.Bekliyor)} | Başarılı: {_recipients.Count(r => r.Durum == RecipientStatus.Gonderildi)} | Hata: {_recipients.Count(r => r.Durum == RecipientStatus.Basarisiz)}";
    private void Log(string msg) => _txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}{Environment.NewLine}");

    private void ChangeLanguage(string langCode)
    {
        _localization.Load(langCode);
        _settings.Language = langCode;
        _storage.SaveSettings(_settings);

        var (code, langName, rtl) = LocalizationService.SupportedLanguages.First(x => x.Code == langCode);

        // Update language button in status bar
        if (Controls.OfType<StatusStrip>().FirstOrDefault() is StatusStrip statusBar)
        {
            if (statusBar.Items.OfType<ToolStripDropDownButton>().FirstOrDefault() is ToolStripDropDownButton langBtn)
            {
                langBtn.Text = $"🌐 {langName}";
            }
        }

        // Update other UI elements that have localized text
        _statusLabel.Text = "Hazır";
        UpdateSummary();

        var result = MessageBox.Show(
            $"Dil değiştirildi: {langName}\n\nTüm metinleri güncelle için uygulamayı yeniden başlatmak ister misiniz?",
            "Dil Seçimi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Information);

        if (result == DialogResult.Yes)
        {
            Application.Restart();
        }
    }
}



