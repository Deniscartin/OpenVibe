using System.IO;
using System.IO.Compression;
using System.Text.RegularExpressions;

namespace OpenVibe.Core;

/// <summary>Adds a Lua mod from a zip, and packs one to share. Never writes outside the mod's own folder.</summary>
public static class ModZip
{
    const long MaxBytes = 300_000_000;
    const int MaxFiles = 2000;
    static readonly string[] Allowed = [".lua", ".ini", ".json", ".txt", ".md", ".csv", ".wav", ".mp3", ".ogg", ".flac", ".png", ".jpg", ".jpeg", ".bmp"];
    static readonly string[] Programs = [".asi", ".dll", ".exe", ".bat", ".cmd", ".ps1", ".vbs", ".js", ".msi", ".scr", ".com"];

    static string Ext(string name) => Path.GetExtension(name).ToLowerInvariant();

    /// <summary>Returns the mod's folder name. An existing mod is never overwritten.</summary>
    public static string Add(Vodka v, string zipFile)
    {
        using var zip = ZipFile.OpenRead(zipFile);
        var files = zip.Entries.Select(e => (e, path: e.FullName.Replace('\\', '/'))).Where(x => !x.path.EndsWith('/')).ToList();
        var mains = files.Where(x => x.path == "main.lua" || x.path.EndsWith("/main.lua")).Select(x => x.path[..^"main.lua".Length]).ToList();
        // A main.lua inside another mod's folder belongs to that mod.
        var roots = mains.Where(r => !mains.Any(o => o != r && r.StartsWith(o, StringComparison.Ordinal))).ToList();
        if (roots.Count == 0) throw new InvalidOperationException("There is no main.lua in this zip, so it is not a Lua mod.");
        if (roots.Count > 1) throw new InvalidOperationException("This zip has more than one mod. Unzip it and make one zip for each mod.");
        if (files.FirstOrDefault(x => Programs.Contains(Ext(x.path))).path is { } program)
            throw new InvalidOperationException($"This zip also contains a program ({program}). OpenVibe adds only Lua mods: follow the author's instructions instead.");

        var root = roots[0];
        var raw = root == "" ? Path.GetFileNameWithoutExtension(zipFile) : root.TrimEnd('/').Split('/')[^1];
        var id = Regex.Replace(raw, "[^A-Za-z0-9_-]+", "_").Trim('_');
        if (id.Length > 40) id = id[..40];
        var to = new ModStore(v).Dir(id, true);
        if (Directory.Exists(to)) throw new InvalidOperationException($"You already have a mod in the folder \"{id}\". Rename or remove that folder first.");

        var mine = files.Where(x => x.path.StartsWith(root, StringComparison.Ordinal) && Allowed.Contains(Ext(x.path))).ToList();
        if (mine.Count > MaxFiles) throw new InvalidOperationException("This zip has too many files.");
        // Unpacked beside "scripts" and moved at the end, so the game never sees half a mod.
        var tmp = Path.Combine(v.Mods, "OpenVibe-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tmp);
        try
        {
            long total = 0; var buffer = new byte[81920];
            foreach (var (e, path) in mine)
            {
                var full = Path.GetFullPath(Path.Combine(tmp, path[root.Length..]));
                if (!full.StartsWith(tmp + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) || full[tmp.Length..].Contains(':'))
                    throw new InvalidOperationException("This zip has an invalid file path: " + path);
                Directory.CreateDirectory(Path.GetDirectoryName(full)!);
                using var from = e.Open();
                using var file = new FileStream(full, FileMode.CreateNew);
                for (int n; (n = from.Read(buffer)) > 0; file.Write(buffer, 0, n))
                    if ((total += n) > MaxBytes) throw new InvalidOperationException("This zip is too large.");
            }
            Directory.CreateDirectory(v.Scripts);
            Directory.Move(tmp, to);
        }
        finally { if (Directory.Exists(tmp)) Directory.Delete(tmp, true); }
        return id;
    }

    /// <summary>Packs the mod as folder/main.lua, folder/..., the layout ViceHook's guide asks for.</summary>
    public static int Pack(string modDir, string zipFile)
    {
        var name = Path.GetFileName(modDir);
        var files = Directory.GetFiles(modDir, "*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint | FileAttributes.Hidden })
            .Where(f => Allowed.Contains(Ext(f)) && !string.Equals(Path.GetFullPath(f), Path.GetFullPath(zipFile), StringComparison.OrdinalIgnoreCase)).ToList();
        var tmp = zipFile + ".tmp";
        try
        {
            using (var zip = new ZipArchive(File.Create(tmp), ZipArchiveMode.Create))
                foreach (var f in files) zip.CreateEntryFromFile(f, name + "/" + Path.GetRelativePath(modDir, f).Replace('\\', '/'));
            File.Move(tmp, zipFile, true);
        }
        finally { File.Delete(tmp); }
        return files.Count;
    }
}
