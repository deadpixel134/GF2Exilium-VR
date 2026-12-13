// Generated from a paired native source build; do not substitute frozen release hashes.
#nullable enable
namespace GF2VR.Installer;
internal static class VariantProfiles
{
    internal const string CleanBuild="GF2VR-CLEAN-1318-RELEASE001";
    internal const string DirtyBuild="GF2VR-DIRTY-1318-RELEASE001";
    internal const string CleanHash="0BA32469D8E60005B7250C830C7CF5A6BDA96869461AC3BE591FEAC0EE189C6A";
    internal const string DirtyHash="8D5D6821C6DB309B4A1422C06DF766060F63E66A6D4B788232A6A1FC2077424F";
    internal const string CommonCoreSha256="2F47B13A93039EEF0193F6D824B40B91E88F51C4F8B491C7DFB2F4B5C4D93931";
    internal static bool IsVariant(string? id) => id is CleanBuild or DirtyBuild;
    internal static string? Flavor(string? id) => id == CleanBuild ? "Clean" : id == DirtyBuild ? "Dirty" : null;
}
