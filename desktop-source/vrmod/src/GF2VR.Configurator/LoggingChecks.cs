using System.Text.Json.Nodes;
namespace GF2VR.Configurator;
internal static partial class SelfTest
{
    private static void LoggingChecks(SettingsStore store, string root)
    {
        var original=Fields.Clone(store.Documents);
        var f=Fields.All.Single(f=>f.Key=="loggingEnabled");
        Assert(!(bool)f.Default,"logging factory OFF");
        Assert(!Fields.Get(Fields.Defaults(),f)!.GetValue<bool>(),"logging default JSON OFF");
        foreach(bool enabled in new[]{true,false})
        {
            var requested=Fields.Clone(original);Fields.Set(requested,f,JsonValue.Create(enabled)!);
            requested[f.File]["futureLoggingMetadata"]=new JsonObject{["retain"]=42};
            store.Save(requested);var reloaded=new SettingsStore(root,true);reloaded.Load();
            Assert(Fields.Get(reloaded.Documents,f)!.GetValue<bool>()==enabled,"logging persisted and reloaded");
            Assert(reloaded.Documents[f.File]["futureLoggingMetadata"]!["retain"]!.GetValue<int>()==42,"unrelated metadata preserved");
            var profile=Path.Combine(root,"logging-profile.json");SettingsStore.Export(profile,requested);
            Assert(Fields.Get(SettingsStore.Import(profile),f)!.GetValue<bool>()==enabled,"logging profile round trip");
            var legacy=Fields.Clone(requested);legacy[f.File].Remove("diagnostics");SettingsStore.Export(profile,legacy);
            Assert(Fields.Get(SettingsStore.Import(profile,requested),f)!.GetValue<bool>()==enabled,"legacy profile preserves current logging");
            Assert(!Fields.Get(SettingsStore.Import(profile),f)!.GetValue<bool>(),"legacy without current defaults OFF");
        }
        foreach(JsonNode? value in new JsonNode?[]{null,JsonValue.Create(1),JsonValue.Create("true"),new JsonObject()})
        {
            var bad=Fields.Clone(original);bad[f.File]["diagnostics"]=new JsonObject{[f.Key]=value};
            Reject(()=>SettingsStore.Validate(bad),"invalid logging boolean");
            if(value is not JsonObject)
            {
                bad[f.File]["diagnostics"]=value?.DeepClone();
                Reject(()=>SettingsStore.Validate(bad),"invalid diagnostics object");
            }
        }
        var missing=Fields.Clone(original);missing[f.File].Remove("diagnostics");SettingsStore.Validate(missing);
        store.Save(original);
        BackupChecks(store, root);
        VrEditorChecks(store);
    }
    private static void BackupChecks(SettingsStore store, string root)
    {
        var original = Fields.Clone(store.Documents); string config = Path.Combine(root, "vrmod", "config");
        string foreign = Path.Combine(config, "world_scale.json.my-own-copy.bak"); File.WriteAllText(foreign, "KEEP");
        foreach (double value in new[] { 1.1, 1.2, 1.3, 1.4, 1.5, 1.6 })
        {
            var next = Fields.Clone(original); Fields.Set(next, Fields.All.Single(f => f.Key == "worldScale"), JsonValue.Create(value)!); store.Save(next);
        }
        var backups = Directory.GetFiles(config, "world_scale.json.*.bak").Where(p => p != foreign).ToArray();
        Assert(backups.Length == 3, "old settings backups removed, newest kept: " + backups.Length);
        Assert(backups.Any(p => File.ReadAllText(p).Contains("1.5")) && !backups.Any(p => File.ReadAllText(p).Contains("1.1")), "kept backups are the newest");
        Assert(File.ReadAllText(foreign) == "KEEP", "unrelated backup changed"); File.Delete(foreign);
        store.Save(original);
    }
    private static void VrEditorChecks(SettingsStore store)
    {
        using var editor = new VrSettingsEditor(store); editor.EnsureOpen();
        var world = Fields.All.Single(f => f.Key == "worldScale"); double before = Fields.Get(editor.Editing, world)!.GetValue<double>();
        void Click(int x, int y) { editor.Pointer(1, x, y); editor.Pointer(2, x, y); using var image = editor.Render(); }
        using (editor.Render()) { }
        Click(100, 150); Click(700, 200); // Group list, then World scale.
        Click(800, 198 + 94 + 40); // World scale value.
        Click(1100, 282 + 3 * 102 + 40); Click(400, 282 + 3 * 102 + 40); Click(500, 760); // Clear, 0, confirm.
        Assert(Fields.Get(editor.Editing, world)!.GetValue<double>() == before, "invalid world scale refused in VR editor");
        Click(400, 282 + 40); Click(1100, 282 + 3 * 102 + 40); Click(400, 282 + 2 * 102 + 40); Click(500, 760); // Clear, 1, confirm: keypad was still open.
        Assert(Fields.Get(editor.Editing, world)!.GetValue<double>() == 1, "valid world scale accepted after refusal");
        editor.Set(Fields.All.Single(f => f.Key == "linkStereoDepthToWorldScale"), JsonValue.Create(false)!); using (editor.Render()) { }
    }
}
