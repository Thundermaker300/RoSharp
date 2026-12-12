# Communities
This article goes over community management. This article was last updated on the Version 2.0.0 release.

Communities can be accessed using the <xref:RoSharp.API.Communities.Community> class.

> [!NOTE]
> The `session` in the examples below should be replaced with your `Session` object to provide authentication to the requests. See [Authentication](authentication.md) for more information.
```cs
Community community = await Community.FromId(1, session);
Console.WriteLine(community.Name); // RobloHunks
```

Two of the main features of community management reside under their own classes: <xref:RoSharp.API.Communities.MemberManager> and <xref:RoSharp.API.Communities.RoleManager>.
* The `MemberManager` is for managing community members, including retrieving members, removing members, and modifying members' rank(s).
* The `RoleManager` is for retrieving and managing community roles.

The instances can be accessed using the following API:
```cs
MemberManager memberManager = await community.GetMemberManagerAsync();
RoleManager roleManager = await community.GetRoleManagerAsync();
```

These two classes will be used for further examples.

## Group Members
### Join Requests
Join requests can be accepted or declined using the `MemberManager`. The following example accepts Thundermaker300 into the community.
```cs
MemberManager memberManager = await community.GetMemberManagerAsync();
await memberManager.ModifyJoinRequestAsync("Thundermaker300", JoinRequestAction.Accept);
```

Username can be substituted for user ID or <xref:RoSharp.API.User> objects directly, as in the below example that would reject Thundermaker300.
```cs
MemberManager memberManager = await community.GetMemberManagerAsync();

User user = await User.FromUsername("Thundermaker300", session);
await memberManager.ModifyJoinRequestAsync(user, JoinRequestAction.Decline);
```

The following example loops through each request and declines all of them.
```cs
MemberManager memberManager = await community.GetMemberManagerAsync();
foreach (Id<User> user in (await memberManager.GetPendingRequestsAsync()).Value)
{
    // Optional: Add additional logic to filter requests automatically.
    await memberManager.ModifyJoinRequestAsync(user.UniqueId, JoinRequestAction.Decline);
}
```

### Removing Members
Members can be removed from the community using the `MemberManager`.

The following example kicks Thundermaker300.
```cs
MemberManager memberManager = await community.GetMemberManagerAsync();

User user = await User.FromUsername("Thundermaker300", session);
await memberManager.KickMemberAsync(user);
```

### Modifying Member Roles
Roles can be added or removed from users using the `MemberManager` and `RoleManager`.

First, the <xref:RoSharp.API.Communities.Role> object must be obtained using the `RoleManager`. Next, the role can be added using the `MemberManager`. The following example adds a role to Thundermaker300.
```cs
MemberManager memberManager = await community.GetMemberManagerAsync();
RoleManager roleManager = await community.GetRoleManagerAsync();

Role? role = roleManager.GetRole("My Role Name");
if (role is not null)
{
    await memberManager.AddRoleAsync("Thundermaker300", role);
}
```
Username can be substituted for user ID or <xref:RoSharp.API.User> objects directly, as in the below example that would remove a role from Thundermaker300.
```cs
User user = await User.FromUsername("Thundermaker300", session);
Role? role = roleManager.GetRole("Role Name to Remove");
if (role is not null)
{
    await memberManager.RemoveRoleAsync(user, role);
}
```

## Data
### List Roles
The following example uses the `RoleManager` to list all the roles in the group.
```cs
RoleManager roleManager = await community.GetRoleManagerAsync();

foreach (Role role in roleManager.Roles)
{
    Console.WriteLine($"Role: {role.Name} || Description: {role.Description} || Rank: {role.Rank}");
    Console.WriteLine($"Permissions: {string.Join(", ", role.Permissions)}"); // Note: Role.Permissions will be an empty string array unless the authenticated user can access group configuration.
}
```