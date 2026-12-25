using System.Diagnostics;
using System.IO;

namespace OpenVibe.Core;

/// <summary>The paths of a Vodka installation.</summary>
public sealed class Vodka(string folder)
{
    public string Folder { get; } = Path.GetFullPath(folder);
    public string Exe => Path.Combine(Folder, "vodka.exe");
    public string Launcher => Path.Combine(Folder, "vodka-launcher.exe");
    public string Mods => Path.Combine(Folder, "mods");
    public string Scripts => Path.Combine(Mods, "scripts");
    public string LogFile => Path.Combine(Mods, "ViceHook.log");
    public string Ini => Path.Combine(Mods, "ViceHook.ini");
    public string BackupRoot => Path.Combine(Folder, "OpenVibe-backup");

    /// <summary>Also accepts the folder that contains "vodka", or its "mods" folder.</summary>
    public static Vodka? Find(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path)) return null;
        string[] tries = [path, Path.Combine(path, "vodka"), Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(path)) ?? path];
        return tries.Where(t => File.Exists(Path.Combine(t, "vodka.exe"))).Select(t => new Vodka(t)).FirstOrDefault();
    }

    public bool GameRunning => Running("vodka", Exe);
    public bool LauncherRunning => Running("vodka-launcher", Launcher);

    static bool Running(string name, string exe)
    {
        foreach (var p in Process.GetProcessesByName(name))
            using (p)
            {
                try { if (string.Equals(p.MainModule?.FileName, exe, StringComparison.OrdinalIgnoreCase)) return true; }
                catch (Exception e) when (e is System.ComponentModel.Win32Exception) { return true; } // not readable: safer to assume it is open
                catch (InvalidOperationException) { }
            }
        return false;
    }
}
