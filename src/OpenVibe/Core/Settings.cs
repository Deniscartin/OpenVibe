using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace OpenVibe.Core;

/// <summary>App settings. The API key is encrypted with DPAPI: only this Windows user can read it.</summary>
public sealed class Settings
{
    public string VodkaFolder { get; set; } = "";
    public string Engine { get; set; } = "api";
    public string Model { get; set; } = "claude-opus-5-6";
    public DateTime LinkedAt { get; set; }
    public double SpendLimit { get; set; } = 3.0;
    public string? ProtectedApiKey { get; set; }

    public static string DataDir { get; } =
        Environment.GetEnvironmentVariable("OPENVIBE_DATA") is { Length: > 0 } d ? d
        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "OpenVibe");

    static string FilePath => Path.Combine(DataDir, "settings.json");

    public static Settings Load()
    {
        try { if (File.Exists(FilePath)) return JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new(); }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException) { }
        return new();
    }

    public void Save()
    {
        Directory.CreateDirectory(DataDir);
        var tmp = FilePath + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(tmp, FilePath, true);
    }

    public string? GetApiKey()
    {
        if (string.IsNullOrEmpty(ProtectedApiKey)) return null;
        try { return Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(ProtectedApiKey), null, DataProtectionScope.CurrentUser)); }
        catch (Exception e) when (e is CryptographicException or FormatException) { return null; }
    }

    public void SetApiKey(string? key) => ProtectedApiKey = string.IsNullOrWhiteSpace(key) ? null
        : Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(key.Trim()), null, DataProtectionScope.CurrentUser));
}
