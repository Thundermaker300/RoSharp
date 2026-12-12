using RoSharp.API.Communities;

namespace RoSharp.Enums
{
    /// <summary>
    /// Represents a tier level for a <see cref="Community"/>.
    /// </summary>
    public enum CommunityTier
    {
        /// <summary>
        /// Unknown tier level.
        /// </summary>
        Unknown,

        /// <summary>
        /// Share updates and info with your members.
        /// </summary>
        Basic,

        /// <summary>
        /// Give your followers social capabilities
        /// </summary>
        Social,

        /// <summary>
        /// Expand social features to 13+ and more
        /// </summary>
        Professional,
    }
}
