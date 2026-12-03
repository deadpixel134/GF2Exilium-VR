namespace GF2VR.Installer;

// Removes only update stages this product created and no longer needs: a stage whose
// update finished and has no unfinished follow-up, or an abandoned download. A failed
// update keeps its stage. Anything unrecognized, linked or in use is left alone.
internal static class UpdateStageCleanup
{
    private const string Deleting = ".deleting";
    private static readonly TimeSpan Abandoned = TimeSpan.FromDays(7);
    internal static string Folder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GF2VR", "updates");
    internal static int Run(string? folder = null)
    {
        int removed = 0;
        try
        {
            var top = new DirectoryInfo(folder ?? Folder);
            if (!top.Exists || Linked(top)) return 0;
            foreach (var stage in top.GetDirectories().Take(256))
                try
                {
                    bool started = stage.Name.EndsWith(Deleting, StringComparison.Ordinal);
                    if (!Guid.TryParseExact(started ? stage.Name[..^Deleting.Length] : stage.Name, "N", out _) || !Recognized(stage)) continue;
                    if (!started)
                    {
                        if (!Finished(stage)) continue;
                        // Fails as a whole while any file is open, such as a running helper.
                        stage.MoveTo(stage.FullName + Deleting);
                    }
                    stage.Delete(true); ++removed;
                }
                catch (Exception ex) when (Expected(ex)) { }
        }
        catch (Exception ex) when (Expected(ex)) { }
        return removed;
    }
    private static bool Expected(Exception ex) => ex is IOException or UnauthorizedAccessException or InstallError or
        System.Text.Json.JsonException or ArgumentException or InvalidOperationException or NotSupportedException or System.Security.SecurityException;
    private static bool Linked(FileSystemInfo entry) => (entry.Attributes & FileAttributes.ReparsePoint) != 0;
    private static bool Recognized(DirectoryInfo stage)
    {
        if (Linked(stage)) return false;
        foreach (var entry in stage.EnumerateFileSystemInfos())
            if (entry is DirectoryInfo ? entry.Name is not ("package" or "incoming-package") :
                entry.Name is not ("handoff.json" or "release-descriptor.json" or "update-result.json") &&
                !(entry.Name.StartsWith("GF2VR-Native-SelfContained-", StringComparison.Ordinal) && entry.Name.EndsWith(".zip", StringComparison.Ordinal))) return false;
        return !stage.EnumerateFileSystemInfos("*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = 0, IgnoreInaccessible = false }).Any(Linked);
    }
    private static bool Finished(DirectoryInfo stage)
    {
        byte[]? handoff = Paths.Bytes(Path.Combine(stage.FullName, "handoff.json"), 262144), result = Paths.Bytes(Path.Combine(stage.FullName, "update-result.json"), 262144);
        if (handoff == null)
            return result == null && stage.EnumerateFileSystemInfos().Append(stage).Max(e => e.LastWriteTimeUtc) < DateTime.UtcNow - Abandoned;
        if (result == null) return false;
        var h = Contract.Read<UpdateHandoff>(handoff); var r = Contract.Read<InstallationEngine.UpdateResult>(result);
        return r.Passed && r.Version == h.Version && !InstallationEngine.HasUnfinishedPostprocessing(h.Root, r.TransactionId);
    }
}
