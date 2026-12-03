// Generated from a paired native source build; do not substitute frozen release hashes.
#nullable enable
namespace GF2VR.Installer;
internal static class VariantProfiles
{
    internal const string CleanBuild="GF2VR-CLEAN-1314-RELEASE001";
    internal const string DirtyBuild="GF2VR-DIRTY-1314-RELEASE001";
    internal const string CleanHash="DE307D5962CB6F37B93457F2CCE393AC12FAD878DDA2315B82F195BE6ED602C5";
    internal const string DirtyHash="4EA31B65303B6A904D271415A6ABB4CEF2E92EEEF73959142D5F0853224AD3E3";
    internal const string CommonCoreSha256="5D2F4913E895B7976031CC969CBC022BC9CF27DA4D8EDCCC911D5ACDEF95FE3B";
    internal static bool IsVariant(string? id) => id is CleanBuild or DirtyBuild;
    internal static string? Flavor(string? id) => id == CleanBuild ? "Clean" : id == DirtyBuild ? "Dirty" : null;
}
