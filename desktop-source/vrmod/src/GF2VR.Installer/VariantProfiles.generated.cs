// Generated from a paired native source build; do not substitute frozen release hashes.
#nullable enable
namespace GF2VR.Installer;
internal static class VariantProfiles
{
    internal const string CleanBuild="GF2VR-CLEAN-1320-HISTORY002";
    internal const string DirtyBuild="GF2VR-DIRTY-1320-HISTORY002";
    internal const string CleanHash="7EE21BADE4922A40B14999772EBAEFCD477070C7AFB4762DBD61D235A979CDAB";
    internal const string DirtyHash="AE2951054BBDBFC7F57564D7A8B0127629BF2DD3F55D86F3952FF4E3752A60D8";
    internal const string CommonCoreSha256="62301F383EC62905EEA6440B0D894C9EB5308B0D53C54CFDD28CD95F19C7F709";
    internal static bool IsVariant(string? id) => id is CleanBuild or DirtyBuild;
    internal static string? Flavor(string? id) => id == CleanBuild ? "Clean" : id == DirtyBuild ? "Dirty" : null;
}
