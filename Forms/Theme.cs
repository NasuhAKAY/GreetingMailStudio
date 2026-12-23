namespace GreetingMailStudio.Forms;

public static class ModernTheme
{
    public static readonly Color SlateBg = Color.FromArgb(241, 245, 249);
    public static readonly Color Surface = Color.White;
    public static readonly Color Border = Color.FromArgb(203, 213, 225);
    public static readonly Color HeaderDark = Color.FromArgb(15, 23, 42);
    public static readonly Color Navy = Color.FromArgb(30, 58, 138);
    public static readonly Color AccentOrange = Color.FromArgb(217, 119, 6);
    public static readonly Color Success = Color.FromArgb(21, 128, 61);
    public static readonly Color Warning = Color.FromArgb(202, 138, 4);
    public static readonly Color Danger = Color.FromArgb(185, 28, 28);
    public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
    public static readonly Color TextMuted = Color.FromArgb(71, 85, 105);
    public static readonly Color ConsoleBg = Color.FromArgb(11, 18, 32);
    public static readonly Color ConsoleText = Color.FromArgb(226, 232, 240);

    public static void StyleButton(Button btn, Color bg, Color fg, bool flat = true)
    {
        btn.BackColor = bg;
        btn.ForeColor = fg;
        btn.FlatStyle = flat ? FlatStyle.Flat : FlatStyle.Standard;
        if (flat)
        {
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(bg, 0.12f);
        }
        btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btn.Cursor = Cursors.Hand;
    }

    public static void StyleOutlineButton(Button btn)
    {
        btn.BackColor = Surface;
        btn.ForeColor = TextPrimary;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderColor = Border;
        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        btn.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btn.Cursor = Cursors.Hand;
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(226, 232, 240);
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersVisible = true;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(226, 232, 240);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = TextPrimary;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grid.ColumnHeadersHeight = 34;
        grid.RowTemplate.Height = 28;
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        grid.DefaultCellStyle.ForeColor = TextPrimary;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
        grid.RowHeadersVisible = false;
    }
}
