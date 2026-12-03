namespace GF2VR.Installer;

internal sealed record UpdateCheckResult(ReleaseCandidate? Release, UpdateDescriptor? Descriptor, byte[]? Bytes,
    string State, string? DiscoveredVersion = null, string? PageUrl = null, InstallError? Refusal = null,
    string? ReleaseNotesBody = null);

internal sealed class UpdateService
{
    private readonly GithubOwnerClient client;
    internal UpdateService() : this(new GithubOwnerClient()) { }
    internal UpdateService(GithubOwnerClient client) { this.client = client; }
    internal async Task<UpdateCheckResult> Check(string root, CancellationToken token)
    {
        Receipt? receipt = null; InstallError? initial = null;
        try { receipt = new InstallationEngine().Inspect(root); }
        catch (InstallError e) { initial = e; }
        catch (Exception) { initial = new InstallError("fileError"); } // An unreadable receipt is not a release-list failure.
        string version = receipt?.Version ?? System.Reflection.Assembly.GetExecutingAssembly().GetName().Version!.ToString(3);
        if (!client.Available) return new(null, null, null, "updateAccess");
        byte[] catalog; string? discovered;
        // A failed release-list read is not a ZIP/descriptor problem and must not be reported as one.
        try { catalog = await client.Releases(token); discovered = UpdatePolicy.DiscoverVersion(catalog, version); }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
        catch (OperationCanceledException) { throw new InstallError("updateAccess"); }
        catch (Exception e) when (e is System.Net.Http.HttpRequestException or IOException) { throw new InstallError("updateAccess"); }
        catch (InstallError e) when (e.Key == "updateAccess") { throw; }
        catch (Exception) { throw new InstallError("updateCatalog"); }
        if (discovered == null) return new(null, null, null, "updateCurrent", Refusal: initial);
        string page = UpdatePolicy.ReleasePage(discovered);
        string? notes = UpdatePolicy.ReleaseBody(catalog, discovered);
        try
        {
            if (initial != null) throw initial;
            string? flavor = receipt?.BuildFlavor;
            var release = UpdatePolicy.Select(catalog, version, flavor) ?? throw new InstallError("updateInvalid");
            var bytes = await client.Metadata(release.Descriptor, token);
            var descriptor = UpdatePolicy.Descriptor(bytes, release);
            if (descriptor.BuildFlavor != flavor) throw new InstallError("updateVariantPending");
            await Task.Run(() =>
            {
                if (UpdateStaging.ManagedVersion(root, out var refusal) == null) throw refusal ?? new InstallError("notInstalled");
            }, token);
            return new(release, descriptor, bytes, "updateAvailable", discovered, page, ReleaseNotesBody: notes);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
        catch (Exception ex)
        {
            return new(null, null, null, "updateManual", discovered, page, Refusal(ex), notes);
        }
    }
    internal async Task<PreparedUpdate> Stage(string root, ReleaseCandidate release, UpdateDescriptor descriptor, byte[] bytes, CancellationToken token,
        IProgress<int>? progress = null, string? updatesFolder = null, TimeSpan? stall = null)
    {
        InstallationEngine.Stopped();
        var verified = UpdatePolicy.Descriptor(bytes, release);
        if (!Contract.Encode(verified).AsSpan().SequenceEqual(Contract.Encode(descriptor))) throw new InstallError("updateInvalid");
        if (UpdateStaging.ManagedVersion(root, out var refusal) == null) throw refusal ?? new InstallError("notInstalled");
        string folder = Path.Combine(updatesFolder ?? UpdateStageCleanup.Folder, Guid.NewGuid().ToString("N"));
        string archive = Paths.Contained(folder, release.Archive.Name); // Reject linked parents before any write.
        Directory.CreateDirectory(folder);
        try { await client.Download(release.Archive, archive, token, progress, stall); }
        catch (Exception ex)
        {
            // Only this call's own partial download; the folder must be empty to be removed.
            try { File.Delete(archive); Directory.Delete(folder); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            if (ex is OperationCanceledException && token.IsCancellationRequested) throw;
            throw Refusal(ex);
        }
        token.ThrowIfCancellationRequested();
        return await Task.Run(() => UpdateStaging.Extract(root, folder, archive, bytes, descriptor), token);
        // Keep a failed stage for inspection; UpdateStageCleanup removes only recognized finished or stale stages.
    }
    // A connection or disk problem must not be described as a damaged ZIP.
    internal static InstallError Refusal(Exception ex) => ex switch
    {
        InstallError e => e,
        OperationCanceledException or System.Net.Http.HttpRequestException or System.Net.Http.HttpIOException => new InstallError("updateAccess"),
        IOException or UnauthorizedAccessException => new InstallError("fileError"),
        _ => new InstallError("updateInvalid")
    };
}
