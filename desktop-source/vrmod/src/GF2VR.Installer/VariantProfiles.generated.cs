// Generated from a paired native source build; do not substitute frozen release hashes.
#nullable enable
namespace GF2VR.Installer;
internal static class VariantProfiles
{
    internal const string CleanBuild="GF2VR-CLEAN-1317-RELEASE001";
    internal const string DirtyBuild="GF2VR-DIRTY-1317-RELEASE001";
    internal const string CleanHash="6655B56BD12CE63C20B04845C3B2B3C0BD369DEAD8C90693F14D2F193F985357";
    internal const string DirtyHash="7E18EB0B5A908C7576213B578830692189BD9076D08F1F219800A45EA89839CC";
    internal const string CommonCoreSha256="2F47B13A93039EEF0193F6D824B40B91E88F51C4F8B491C7DFB2F4B5C4D93931";
    internal static bool IsVariant(string? id) => id is CleanBuild or DirtyBuild;
    internal static string? Flavor(string? id) => id == CleanBuild ? "Clean" : id == DirtyBuild ? "Dirty" : null;
}
