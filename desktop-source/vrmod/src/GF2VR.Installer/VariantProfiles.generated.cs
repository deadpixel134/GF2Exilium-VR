// Generated from a paired native source build; do not substitute frozen release hashes.
#nullable enable
namespace GF2VR.Installer;
internal static class VariantProfiles
{
    internal const string CleanBuild="GF2VR-CLEAN-1319-RELEASE001";
    internal const string DirtyBuild="GF2VR-DIRTY-1319-RELEASE001";
    internal const string CleanHash="EDC20440FEB7EC28A25C452E166FECD286D80072E91B18A4E273432F54AF5152";
    internal const string DirtyHash="56205E043A2CB6B1F37A7022B1039B2E979193EE7F5017B26612141AE2B8EC10";
    internal const string CommonCoreSha256="2F47B13A93039EEF0193F6D824B40B91E88F51C4F8B491C7DFB2F4B5C4D93931";
    internal static bool IsVariant(string? id) => id is CleanBuild or DirtyBuild;
    internal static string? Flavor(string? id) => id == CleanBuild ? "Clean" : id == DirtyBuild ? "Dirty" : null;
}
