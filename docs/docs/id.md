# Id Type
Some members in the RoSharp framework return an <xref:RoSharp.API.Id`1> instead of a specific object. This article discusses the `Id<T>` type. This article was last updated on the Version 2.0.0 release.

## The Problem
Take a look at the <xref:RoSharp.API.Assets.Experiences.ExperienceAuditLog.UserId> property. Notice how it is not a `User`, but actually an `Id<User>`. Why is that?

When you instantiate a `User` object through the <xref:RoSharp.API.User.FromId*> or <xref:RoSharp.API.User.FromUsername*> methods, its `RefreshAsync` method is called automatically. This method requests a lot of data from the Roblox API, which slows down the program and takes up multiple API requests.

Historically, methods used to create `User` objects, among other objects, in the same way. As a result, the <xref:RoSharp.API.Assets.Experiences.DeveloperStats.GetAuditLogsAsync*> method, which is the only way to retrieve `ExperienceAuditLog` objects, would take a very long time to complete, even longer when paired with pausing for rate limits. Since the method can return up to 100 logs, that would equate to 100 users that all that data would be requested for. All of that work, and the code author might not even use that data at all!

GetAuditLogsAsync is just an example; this was the case for multiple methods in the framework until the introduction of the Id class.

## The Solution
The `Id<T>` class is nothing more than a unique identifier (ID) and a type (such as `User`, `Experience`, `Community`, etc). However, the `Id<T>` class can be expanded to the full type using the `GetInstanceAsync` method. This saves time and calling API unless you need it.

The following example will go through an experience's audit log, and log the usernames of each user.
> [!NOTE]
> The `session` in the example below should be replaced with your `Session` object to provide authentication to the requests. See [Authentication](authentication.md) for more information.

> [!WARNING]
> The following code sample does not account for Roblox rate limits.
```cs
Experience e = await Experience.FromPlaceId(1818, session);
ReadOnlyCollection<ExperienceAuditLog> logs = await e.Statistics.GetAuditLogsAsync();

foreach (var log in logs)
{
    Id<User> userId = log.UserId;
    User user = await userId.GetInstanceAsync(session); // Equivalent to calling `User.FromId(userId.UniqueId)`

    Console.WriteLine(user.Username);
}
```