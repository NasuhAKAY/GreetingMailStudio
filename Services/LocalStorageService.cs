using System.Text.Json;
using Microsoft.Data.Sqlite;
using GreetingMailStudio.Models;

namespace GreetingMailStudio.Services;

public sealed class LocalStorageService
{
    private readonly string _baseDir;
    private readonly string _settingsPath;
    private readonly string _dbPath;

    public LocalStorageService()
    {
        _baseDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GreetingMailStudio");
        Directory.CreateDirectory(_baseDir);
        _settingsPath = Path.Combine(_baseDir, "settings.json");
        _dbPath = Path.Combine(_baseDir, "history.db");
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "CREATE TABLE IF NOT EXISTS SendHistory (Id INTEGER PRIMARY KEY AUTOINCREMENT, SentAt TEXT NOT NULL, SenderAccount TEXT NOT NULL, RecipientEmail TEXT NOT NULL, RecipientName TEXT NOT NULL, Subject TEXT NOT NULL, IsSuccess INTEGER NOT NULL, StatusMessage TEXT NOT NULL);CREATE INDEX IF NOT EXISTS idx_history_email ON SendHistory(RecipientEmail);";
        cmd.ExecuteNonQuery();
    }

    public AppSettings LoadSettings()
    {
        if (!File.Exists(_settingsPath)) return new AppSettings();
        return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(_settingsPath)) ?? new AppSettings();
    }

    public void SaveSettings(AppSettings settings)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(_settingsPath, JsonSerializer.Serialize(settings, options));
    }

    public void InsertHistory(SendHistoryRecord record)
    {
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO SendHistory (SentAt, SenderAccount, RecipientEmail, RecipientName, Subject, IsSuccess, StatusMessage) VALUES ($sentAt, $sender, $email, $name, $subject, $ok, $msg);";
        cmd.Parameters.AddWithValue("$sentAt", record.SentAt);
        cmd.Parameters.AddWithValue("$sender", record.SenderAccount);
        cmd.Parameters.AddWithValue("$email", record.RecipientEmail);
        cmd.Parameters.AddWithValue("$name", record.RecipientName);
        cmd.Parameters.AddWithValue("$subject", record.Subject);
        cmd.Parameters.AddWithValue("$ok", record.IsSuccess ? 1 : 0);
        cmd.Parameters.AddWithValue("$msg", record.StatusMessage);
        cmd.ExecuteNonQuery();
    }

    public List<SendHistoryRecord> GetHistory(string? filter = null)
    {
        var list = new List<SendHistoryRecord>();
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        using var cmd = conn.CreateCommand();
        if (string.IsNullOrWhiteSpace(filter))
            cmd.CommandText = "SELECT Id, SentAt, SenderAccount, RecipientEmail, RecipientName, Subject, IsSuccess, StatusMessage FROM SendHistory ORDER BY Id DESC;";
        else
        {
            cmd.CommandText = "SELECT Id, SentAt, SenderAccount, RecipientEmail, RecipientName, Subject, IsSuccess, StatusMessage FROM SendHistory WHERE RecipientEmail LIKE $q OR RecipientName LIKE $q OR Subject LIKE $q OR SenderAccount LIKE $q OR StatusMessage LIKE $q ORDER BY Id DESC;";
            cmd.Parameters.AddWithValue("$q", $"%{filter.Trim()}%");
        }
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new SendHistoryRecord {
                Id = reader.GetInt64(0), SentAt = reader.GetString(1), SenderAccount = reader.GetString(2),
                RecipientEmail = reader.GetString(3), RecipientName = reader.GetString(4), Subject = reader.GetString(5),
                IsSuccess = reader.GetInt32(6) == 1, StatusMessage = reader.GetString(7)
            });
        }
        return list;
    }

    public void ClearHistory()
    {
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM SendHistory;";
        cmd.ExecuteNonQuery();
    }
}
