// Generated from a paired native source build; do not substitute frozen release hashes.
#nullable enable
namespace GF2VR.Installer;
internal static class VariantProfiles
{
    internal const string CleanBuild="GF2VR-CLEAN-1316-RELEASE001";
    internal const string DirtyBuild="GF2VR-DIRTY-1316-RELEASE001";
    internal const string CleanHash="CDF679809590F7E2CBA19A18D86FF45B0961C7F777FF58BA37CEFED432730CF4";
    internal const string DirtyHash="5F60B756C230E5AF6937F725CC9BAE90DB1ABF96B38644EF7A081DF5736609A1";
    internal const string CommonCoreSha256="2F47B13A93039EEF0193F6D824B40B91E88F51C4F8B491C7DFB2F4B5C4D93931";
    internal static bool IsVariant(string? id) => id is CleanBuild or DirtyBuild;
    internal static string? Flavor(string? id) => id == CleanBuild ? "Clean" : id == DirtyBuild ? "Dirty" : null;
}
