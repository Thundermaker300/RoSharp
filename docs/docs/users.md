# Users
This article goes over accessing information about users. This article was last updated on the Version 2.0.0 release.

In RoSharp, a `User` object represents any specific user on the platform. There are two methods to fetch a specific user: `User.FromId(id)` and `User.FromUsername(name)`.

The following code sample retrieves the user "Thundermaker300" (the creator of RoSharp) and logs his User ID.
> [!NOTE]
> The `session` in the example below should be replaced with your `Session` object to provide authentication to the requests. See [Authentication](authentication.md) for more information.
```cs
User u = await User.FromUsername("Thundermaker300", session);
Console.WriteLine(u.Id); // 39979813
```

The `User` object has many properties and methods to see information about users on the platform. For example, `HasBadgeAsync()` will tell you if a user has a badge, `Friends` will tell you how many friends the user has, etc.

Users, like other types in RoSharp, are refreshable objects. See [Refreshables](refreshables.md) for more information.