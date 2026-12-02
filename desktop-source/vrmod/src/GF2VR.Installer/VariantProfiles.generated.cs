// Generated from a paired native source build; do not substitute frozen release hashes.
#nullable enable
namespace GF2VR.Installer;
internal static class VariantProfiles
{
    internal const string CleanBuild="GF2VR-CLEAN-BILI-001";
    internal const string DirtyBuild="GF2VR-DIRTY-BILI-001";
    internal const string CleanHash="F8AA1C157B5782CF1F53ECD7A511CFB90F0C396B5B6B52EC92C0518938506BC1";
    internal const string DirtyHash="0E9D06C718EB838D9CA3EBA9D514F877B00750E4D890C5105537397C658E38BB";
    internal const string CommonCoreSha256="89F322B7ADFFAE757634FDA1BD3C0F596D4ABC76C4B952A09E7D1FC8F84B9921";
    internal static bool IsVariant(string? id) => id is CleanBuild or DirtyBuild;
    internal static string? Flavor(string? id) => id == CleanBuild ? "Clean" : id == DirtyBuild ? "Dirty" : null;
}
