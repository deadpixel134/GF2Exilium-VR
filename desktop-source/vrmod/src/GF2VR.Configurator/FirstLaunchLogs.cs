using System.Text.Json;
using System.Text.RegularExpressions;

namespace GF2VR.Configurator;

internal static class FirstLaunchLogs
{
    // Keep these file and marker names identical to the bootstrap worker.
    private static readonly Regex Owned = new(
        @"\A(?:GF2VR-(?:CLEAN|DIRTY)-[A-Z0-9-]{1,96}|BOOTSTRAP-FLEX-001)(?:\.inventory)?\.jsonl\z",
        RegexOptions.CultureInvariant);

    private static void Check(string path)
    {
        for (var part = Path.GetFullPath(path); part != null; part = Path.GetDirectoryName(part))
        {
            try
            {
                if ((File.GetAttributes(part) & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("The log location contains a link.");
            }
            catch (FileNotFoundException) { }
            catch (DirectoryNotFoundException) { }
        }
    }

    internal static string Folder(string root)
    {
        string dir = Path.Combine(root, "vrmod", "logs", "bootstrap");
        Check(dir);
        Directory.CreateDirectory(dir);
        return dir;
    }

    private static void Atomic(string path, byte[] data)
    {
        Check(path);
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        using (var file = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            file.Write(data);
            file.Flush(true);
        }
        try { File.Move(temp, path, true); }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }

    // Change only the validated boolean token. Preserve the original BOM, spacing and unrelated fields.
    private static void Disable(string path)
    {
        Check(path);
        if (!File.Exists(path)) return;
        var bytes = File.ReadAllBytes(path);
        int bom = bytes.AsSpan().StartsWith(new byte[] { 239, 187, 191 }) ? 3 : 0;
        var reader = new Utf8JsonReader(bytes.AsSpan(bom));
        bool diagnostic = false;
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.PropertyName) continue;
            if (reader.CurrentDepth == 1) diagnostic = reader.ValueTextEquals("diagnostics");
            if (!diagnostic || reader.CurrentDepth != 2 || !reader.ValueTextEquals("loggingEnabled")) continue;
            if (!reader.Read() || reader.TokenType != JsonTokenType.True) return;
            int i = checked((int)reader.TokenStartIndex + bom);
            if (bytes.Length >= 4096) throw new InvalidDataException("Settings exceed the native size limit.");
            Atomic(path, [..bytes[..i], .."false"u8, ..bytes[(i+4)..]]);
            return;
        }
    }

    internal static void Initialize(SettingsStore store)
    {
        using var held = store.AcquireWriteLock();
        if (store.IsRunning()) return;
        string config = Path.Combine(store.Root, "vrmod", "config");
        string marker = Path.Combine(config, "logging-policy-v2.txt");
        Check(marker);
        if (File.Exists(marker) && File.ReadAllBytes(marker).AsSpan().SequenceEqual("complete"u8)) return;
        Directory.CreateDirectory(config);
        // The old installer made a one-time decision even for opt-ins and fresh installs.
        // Its receipt takes precedence over the absence of a new marker.
        string previous = Path.Combine(store.Root, "vrmod", "installer", "migrations", "runtime-logs-115.json");
        Check(previous);
        if (File.Exists(previous))
        {
            Atomic(marker, "complete"u8.ToArray());
            return;
        }
        Disable(Path.Combine(config, "controller_input.json"));
        string dir = Path.Combine(store.Root, "vrmod", "logs", "bootstrap");
        Check(dir);
        if (Directory.Exists(dir))
        {
            foreach (var file in Directory.EnumerateFiles(dir, "*.jsonl", SearchOption.TopDirectoryOnly))
            {
                if (!Owned.IsMatch(Path.GetFileName(file)) ||
                    (File.GetAttributes(file) & FileAttributes.ReparsePoint) != 0) continue;
                Check(file);
                File.Delete(file);
            }
        }
        Atomic(marker, "complete"u8.ToArray());
    }
}
