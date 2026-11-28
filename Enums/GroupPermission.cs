namespace RoSharp.Enums
{
    /// <summary>
    /// Represents the permissions a community role can have.
    /// </summary>
    public enum GroupPermission
    {
        /// <summary>
        /// View the community wall.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        ViewWall,

        /// <summary>
        /// Post on the community wall.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        PostToWall,

        /// <summary>
        /// Delete posts from other users off the community wall.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        DeleteFromWall,

        /// <summary>
        /// View the community's status (shout).
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        ViewStatus,

        /// <summary>
        /// Post to the community's status (shout).
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        PostToStatus,

        /// <summary>
        /// Change other users' rank.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        ChangeRank,

        /// <summary>
        /// Accept/decline join requests to the community.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        InviteMembers,

        /// <summary>
        /// Remove (kick) members from the community.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        RemoveMembers,

        /// <summary>
        /// Ban/Unban members from the community.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        BanMembers,

        /// <summary>
        /// Manage community relationships (allies and enemies).
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        ManageRelationships,

        /// <summary>
        /// Manage the community's clan (no longer possible).
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        ManageClan,

        /// <summary>
        /// View the community's audit logs.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        ViewAuditLogs,

        /// <summary>
        /// Spend community funds (badges, ads, etc).
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        SpendGroupFunds,

        /// <summary>
        /// Advertise the community.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        AdvertiseGroup,

        /// <summary>
        /// Create community items (such as shirts).
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        CreateItems,

        /// <summary>
        /// Manage and modify community items (such as shirts).
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        ManageItems,

        /// <summary>
        /// Add community places.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        AddGroupPlaces,

        /// <summary>
        /// Manage and modify community experiences.
        /// </summary>
        ManageGroupGames,

        /// <summary>
        /// View community payouts.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        ViewGroupPayouts,

        /// <summary>
        /// View community analytics.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        ViewAnalytics,

        /// <summary>
        /// Use cloud authentication.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        UseCloudAuthentication,

        /// <summary>
        /// Grant cloud authentication permissions.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        AdministerCloudAuthentication,

        /// <summary>
        /// Manage blocked words.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        ManageKeywordBlockList,

        /// <summary>
        /// View blocked words.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        ViewKeywordBlockList,

        /// <summary>
        /// [Forum] Manage categories.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        ManageCategories,

        /// <summary>
        /// [Forum] Create posts.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        CreatePosts,

        /// <summary>
        /// [Forum] Remove posts.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        RemovePosts,

        /// <summary>
        /// [Forum] Lock posts.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        LockPosts,

        /// <summary>
        /// [Forum] Pin posts.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        PinPosts,

        /// <summary>
        /// [Forum] Create comments.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        CreateComments,

        /// <summary>
        /// [Forum] Remove comments.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        RemoveComments,

        /// <summary>
        /// [Forum] Bypass group slow mode settings.
        /// </summary>
        [Obsolete("Not used in the new group management system.")]
        BypassSlowMode,

        RoleAssigner,
        RoleManager,
        MemberInviter,
        MemberKicker,
        MemberBansManager,
        GroupConfigurer,
        AuditLogViewer,
        RelationshipManager,
        AnnouncementViewer,
        AnnouncementCreator,
        ForumCategoryManager,
        ForumPostCreator,
        ForumPostRemover,
        ForumPostLocksManager,
        ForumPostPinsManager,
        ForumCommentCreator,
        ForumCommentRemover,
        ForumBugReporter,
        ContentModerationManager,
        ContentModerationViewer,
        SlowmodeBypasser,
        CommunityAnalyticsViewer,
        UniversePlayer,
        UniverseEditor,
        UniversePublisher,
        ShareLinksManager,
        UniverseEventsManager,
        UniverseBansManager,
        UniverseMonetizationManager,
        UniverseSecretsManager,
        UniverseAnalyticsViewer,
        GroupRevenueViewer,
        GroupRevenueManager,
        AdManager,
        AvatarItemManager,
        AvatarItemCreator,
        ApiKeyManager,
        DevelopmentItemViewer,
        DevelopmentItemManager,
        DevelopmentItemPermissionsManager,
        DataStoresViewer,
        DataStoresEditor,
        DataStoresDeleter,
        WebhooksManager,
        AlertsManager,
        ManageGroupGames,
    }
}
