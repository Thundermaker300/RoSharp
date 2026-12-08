using RoSharp.API;

namespace RoSharp.Enums
{
    /// <summary>
    /// Represents the permissions a community role can have.
    /// </summary>
    public enum GroupPermission
    {
        /// <summary>
        /// Users with this permission can assign lower roles to other users.
        /// </summary>
        RoleAssigner,

        /// <summary>
        /// Users with this permission can modify lower roles.
        /// </summary>
        RoleManager,

        /// <summary>
        /// Users with this permission can invite users and accept join requests.
        /// </summary>
        MemberInviter,

        /// <summary>
        /// Users with this permission can kick lower users.
        /// </summary>
        MemberKicker,

        /// <summary>
        /// Users with this permission can manage community bans.
        /// </summary>
        MemberBansManager,

        /// <summary>
        /// Users with this permission can configure the community.
        /// </summary>
        GroupConfigurer,

        /// <summary>
        /// Users with this permission can view the community's audit log.
        /// </summary>
        AuditLogViewer,

        /// <summary>
        /// Users with this permission can manage the community's allies and enemies.
        /// </summary>
        RelationshipManager,

        /// <summary>
        /// Users with this permission can view announcements.
        /// </summary>
        AnnouncementViewer,

        /// <summary>
        /// Users with this permission can create announcements.
        /// </summary>
        AnnouncementCreator,

        /// <summary>
        /// Users with this permission can manage forum categories.
        /// </summary>
        ForumCategoryManager,

        /// <summary>
        /// Users with this permission can create forum posts.
        /// </summary>
        ForumPostCreator,

        /// <summary>
        /// Users with this permission can delete forum posts.
        /// </summary>
        ForumPostRemover,

        /// <summary>
        /// Users with this permission can lock and unlock forum posts.
        /// </summary>
        ForumPostLocksManager,

        /// <summary>
        /// Users with this permission can pin and unpin forum posts.
        /// </summary>
        ForumPostPinsManager,

        /// <summary>
        /// Users with this permission can reply to posts.
        /// </summary>
        ForumCommentCreator,

        /// <summary>
        /// Users with this permission can delete post replies.
        /// </summary>
        ForumCommentRemover,

        /// <summary>
        /// Unknown.
        /// </summary>
        ForumBugReporter,

        /// <summary>
        /// Users with this permission can manage the content moderation of the community.
        /// </summary>
        ContentModerationManager,

        /// <summary>
        /// Users with this permission can view the content moderation settings of the community.
        /// </summary>
        ContentModerationViewer,

        /// <summary>
        /// Users with this permission can bypass slow mode.
        /// </summary>
        SlowmodeBypasser,

        /// <summary>
        /// Users with this permission can view community analytics.
        /// </summary>
        CommunityAnalyticsViewer,

        /// <summary>
        /// Users with this permission can playtest experiences that are not accessible to the public.
        /// </summary>
        UniversePlayer,

        /// <summary>
        /// Users with this permission can edit experiences in the community.
        /// </summary>
        UniverseEditor,

        /// <summary>
        /// Users with this permission can publish experiences in the community.
        /// </summary>
        UniversePublisher,

        /// <summary>
        /// Users with this permission can manage share links in the community.
        /// </summary>
        ShareLinksManager,

        /// <summary>
        /// Users with this permission can manage virtual events in the community.
        /// </summary>
        /// <seealso cref="VirtualEvent"/>
        UniverseEventsManager,

        /// <summary>
        /// Users with this permission can view and manage experience bans in the community. Users with this permission can also moderate experiences (view chat from all users).
        /// </summary>
        UniverseBansManager,

        /// <summary>
        /// Users with this permission can manage experience monetization settings.
        /// </summary>
        UniverseMonetizationManager,

        /// <summary>
        /// Users with this permission can manage experience secrets.
        /// </summary>
        UniverseSecretsManager,

        /// <summary>
        /// Users with this permission can view experience analytics.
        /// </summary>
        UniverseAnalyticsViewer,

        /// <summary>
        /// Users with this permission can view the community's revenue.
        /// </summary>
        GroupRevenueViewer,

        /// <summary>
        /// Users with this permission can modify the community's revenue settings.
        /// </summary>
        GroupRevenueManager,

        /// <summary>
        /// Users with this permission can manage ads in the community.
        /// </summary>
        AdManager,

        /// <summary>
        /// Users with this permission can manage avatar items sold by the community.
        /// </summary>
        AvatarItemManager,

        /// <summary>
        /// Users with this permission can create avatar items to be sold by the community.
        /// </summary>
        AvatarItemCreator,

        /// <summary>
        /// Users with this permission can manage community API keys.
        /// </summary>
        ApiKeyManager,

        /// <summary>
        /// Users with this permission can view development assets in the community.
        /// </summary>
        DevelopmentItemViewer,

        /// <summary>
        /// Users with this permission can manage development assets in the community.
        /// </summary>
        DevelopmentItemManager,

        /// <summary>
        /// Users with this permission can manage the access permission of development assets in the community.
        /// </summary>
        DevelopmentItemPermissionsManager,

        /// <summary>
        /// Users with this permission can view data store information for experiences in the community.
        /// </summary>
        DataStoresViewer,

        /// <summary>
        /// Users with this permission can edit data stores for experiences in the community.
        /// </summary>
        DataStoresEditor,

        /// <summary>
        /// Users with this permission can delete data stores for experiences in the community.
        /// </summary>
        DataStoresDeleter,

        /// <summary>
        /// Users with this permission can manage webhooks for the community.
        /// </summary>
        WebhooksManager,

        /// <summary>
        /// Users with this permission can access alerts for experiences in the community.
        /// </summary>
        AlertsManager,
    }
}
