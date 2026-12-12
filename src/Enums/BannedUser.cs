using RoSharp.API;

namespace RoSharp.Enums
{
    /// <summary>
    /// Represents a user banned from a community.
    /// </summary>
    public readonly struct BannedUser
    {
        /// <summary>
        /// Gets the banned user.
        /// </summary>
        public Id<User> Banned { get; init; }

        /// <summary>
        /// Gets the user that banned the banned user.
        /// </summary>
        public Id<User> Actor { get; init; }

        /// <summary>
        /// Gets the time that the ban was added.
        /// </summary>
        public DateTime Created { get; init; }
    }
}
