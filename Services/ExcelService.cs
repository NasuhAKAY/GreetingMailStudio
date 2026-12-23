using System.Net.Mail;
using System.Text;
using ClosedXML.Excel;
using GreetingMailStudio.Models;

namespace GreetingMailStudio.Services;

public static class ExcelService
{
    public static (List<RecipientRow> Added, int SkippedInvalid, int SkippedDuplicate) LoadRecipients(
        string filePath,
        IEnumerable<string> existingEmails,
        string defaultHitap)
    {
        var seen = new HashSet<string>(
            existingEmails.Where(e => !string.IsNullOrWhiteSpace(e)).Select(e => e.Trim().ToLowerInvariant()));

        var rows = Path.GetExtension(filePath).ToLowerInvariant() == ".csv"
            ? ReadCsv(filePath)
            : ReadXlsx(filePath);

        var added = new List<RecipientRow>();
        int invalid = 0;
        int dup = 0;

        foreach (var r in rows)
        {
            string email = r.Email.Trim();
            if (!IsValidEmail(email)) { invalid++; continue; }
            if (!seen.Add(email.ToLowerInvariant())) { dup++; continue; }

            string ad = r.Ad.Trim();
            string soyad = r.Soyad.Trim();
            if (string.IsNullOrWhiteSpace(ad) && !string.IsNullOrWhiteSpace(r.AdSoyad))
            {
                var parts = r.AdSoyad.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                ad = parts.Length > 0 ? parts[0] : "";
                soyad = parts.Length > 1 ? parts[1] : "";
            }

            added.Add(new RecipientRow
            {
                Hitap = string.IsNullOrWhiteSpace(r.Hitap) ? (string.IsNullOrWhiteSpace(defaultHitap) ? "Sayın" : defaultHitap) : r.Hitap.Trim(),
                Ad = ad,
                Soyad = soyad,
                EPosta = email,
                Unvan = r.Unvan.Trim(),
                Sirket = r.Sirket.Trim(),
                Durum = RecipientStatus.Bekliyor
            });
        }

        return (added, invalid, dup);
    }

    public static void CreateSampleTemplate(string filePath)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Alicilar");
        string[] headers = { "Hitap", "Ad", "Soyad", "E-Posta", "Ünvan", "Şirket" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
        }
        ws.Cell(2, 1).Value = "Sayın"; ws.Cell(2, 2).Value = "Ahmet"; ws.Cell(2, 3).Value = "Yılmaz";
        ws.Cell(2, 4).Value = "ahmet.yilmaz@ornekfirma.com"; ws.Cell(2, 5).Value = "Satın Alma Müdürü"; ws.Cell(2, 6).Value = "Örnek A.Ş.";
        ws.Columns().AdjustToContents();
        wb.SaveAs(filePath);
    }

    public static void ExportHistoryToExcel(string filePath, IEnumerable<SendHistoryRecord> records)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("GonderimRaporlari");
        string[] headers = { "Id", "SentAt", "SenderAccount", "RecipientEmail", "RecipientName", "Subject", "IsSuccess", "StatusMessage" };
        for (int i = 0; i < headers.Length; i++) { ws.Cell(1, i + 1).Value = headers[i]; ws.Cell(1, i + 1).Style.Font.Bold = true; }
        int row = 2;
        foreach (var rec in records)
        {
            ws.Cell(row, 1).Value = rec.Id; ws.Cell(row, 2).Value = rec.SentAt; ws.Cell(row, 3).Value = rec.SenderAccount;
            ws.Cell(row, 4).Value = rec.RecipientEmail; ws.Cell(row, 5).Value = rec.RecipientName; ws.Cell(row, 6).Value = rec.Subject;
            ws.Cell(row, 7).Value = rec.IsSuccess ? "Evet" : "Hayır"; ws.Cell(row, 8).Value = rec.StatusMessage;
            row++;
        }
        ws.Columns().AdjustToContents();
        wb.SaveAs(filePath);
    }

    private static List<RawRow> ReadXlsx(string filePath)
    {
        using var wb = new XLWorkbook(filePath);
        var ws = wb.Worksheets.First();
        var range = ws.RangeUsed();
        var list = new List<RawRow>();
        if (range == null) return list;

        var headerMap = new Dictionary<int, string>();
        int firstRow = range.FirstRow().RowNumber();
        int lastRow = range.LastRow().RowNumber();
        int lastCol = range.LastColumn().ColumnNumber();

        for (int c = 1; c <= lastCol; c++) headerMap[c] = ws.Cell(firstRow, c).GetString().Trim().ToLowerInvariant();
        for (int r = firstRow + 1; r <= lastRow; r++)
        {
            var raw = new RawRow();
            for (int c = 1; c <= lastCol; c++) AssignField(raw, headerMap.TryGetValue(c, out var h) ? h : "", ws.Cell(r, c).GetString().Trim());
            list.Add(raw);
        }
        return list;
    }

    private static List<RawRow> ReadCsv(string filePath)
    {
        var lines = File.ReadAllLines(filePath, Encoding.UTF8);
        var list = new List<RawRow>();
        if (lines.Length == 0) return list;
        char sep = lines[0].Contains(';') ? ';' : ',';
        var headers = SplitCsvLine(lines[0], sep).Select(h => h.Trim().ToLowerInvariant()).ToArray();
        for (int i = 1; i < lines.Length; i++)
        {
            var cols = SplitCsvLine(lines[i], sep);
            var raw = new RawRow();
            for (int c = 0; c < Math.Min(headers.Length, cols.Count); c++) AssignField(raw, headers[c], cols[c].Trim());
            list.Add(raw);
        }
        return list;
    }

    private static void AssignField(RawRow raw, string header, string val)
    {
        if (header is "e-posta" or "eposta" or "email" or "mail") raw.Email = val;
        else if (header is "ad") raw.Ad = val;
        else if (header is "soyad") raw.Soyad = val;
        else if (header is "ad soyad" or "adsoyad" or "ad / soyad") raw.AdSoyad = val;
        else if (header is "hitap") raw.Hitap = val;
        else if (header is "ünvan" or "unvan" or "görev" or "gorev" or "pozisyon") raw.Unvan = val;
        else if (header is "şirket" or "sirket" or "firma" or "kurum") raw.Sirket = val;
    }

    private static List<string> SplitCsvLine(string line, char sep)
    {
        var res = new List<string>();
        var sb = new StringBuilder();
        bool inQuotes = false;
        foreach (char ch in line)
        {
            if (ch == '"') inQuotes = !inQuotes;
            else if (ch == sep && !inQuotes) { res.Add(sb.ToString()); sb.Clear(); }
            else sb.Append(ch);
        }
        res.Add(sb.ToString());
        return res;
    }

    public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        try { var addr = new MailAddress(email.Trim()); return addr.Address == email.Trim() && email.Contains('@') && email.Contains('.'); }
        catch { return false; }
    }

    private sealed class RawRow
    {
        public string Hitap { get; set; } = "";
        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";
        public string AdSoyad { get; set; } = "";
        public string Email { get; set; } = "";
        public string Unvan { get; set; } = "";
        public string Sirket { get; set; } = "";
    }
}
