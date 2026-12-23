using GreetingMailStudio.Models;
using GreetingMailStudio.Services;

namespace GreetingMailStudio.Forms;

public sealed class ReportsForm : Form
{
    private readonly LocalStorageService _storage;
    private readonly TextBox _txtSearch = new();
    private readonly Label _lblCount = new();
    private readonly DataGridView _grid = new();
    private List<SendHistoryRecord> _currentRows = new();

    public ReportsForm(LocalStorageService storage)
    {
        _storage = storage;
        Text = "GreetingMail Studio — Gönderim Geçmişi ve Raporlar";
        Size = new Size(1080, 565);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = ModernTheme.SlateBg;

        var top = new Panel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(12), BackColor = ModernTheme.Surface };
        top.Controls.Add(new Label { Text = "Arama:", Location = new Point(14, 18), Width = 55, ForeColor = ModernTheme.TextMuted });
        _txtSearch.Location = new Point(72, 14); _txtSearch.Width = 280;
        _txtSearch.TextChanged += (_, _) => LoadData();
        _lblCount.Location = new Point(380, 18); _lblCount.Width = 260; _lblCount.ForeColor = ModernTheme.TextMuted;
        var btnClear = new Button { Text = "Geçmişi Temizle", Location = new Point(715, 11), Size = new Size(145, 34) };
        ModernTheme.StyleOutlineButton(btnClear);
        btnClear.Click += (_, _) => { _storage.ClearHistory(); LoadData(); };
        var btnExport = new Button { Text = "Excel'e Aktar", Location = new Point(870, 11), Size = new Size(180, 34) };
        ModernTheme.StyleButton(btnExport, ModernTheme.Success, Color.White);
        btnExport.Click += (_, _) => ExportExcel();
        top.Controls.AddRange(new Control[] { _txtSearch, _lblCount, btnClear, btnExport });

        ModernTheme.StyleGrid(_grid);
        _grid.Dock = DockStyle.Fill; _grid.ReadOnly = true; _grid.AllowUserToAddRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        Controls.AddRange(new Control[] { _grid, top });
        LoadData();
    }

    private void LoadData() { _currentRows = _storage.GetHistory(_txtSearch.Text); _grid.DataSource = _currentRows; _lblCount.Text = $"Toplam {_currentRows.Count} kayıt listeleniyor."; }

    private void ExportExcel()
    {
        using var sfd = new SaveFileDialog { Filter = "Excel Dosyası|*.xlsx", FileName = $"GreetingMail_Rapor_{DateTime.Now:yyyyMMdd_HHmm}.xlsx" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        ExcelService.ExportHistoryToExcel(sfd.FileName, _currentRows);
        MessageBox.Show("Rapor Excel dosyasına aktarıldı.", "Bilgi");
    }
}
