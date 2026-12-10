# Refreshable Classes
In RoSharp, most properties and methods are static; in other words, once the API is executed, the data is cached and no new value will be outputted for subsequent executions. This is OK in most cases. However, sometimes you might be expecting data to change.

Most classes that provide information (including `User`, `Community`, etc) are refreshable, which means that their data can be refreshed by calling the `RefreshAsync()` method. Every class that can be refreshed inherits from the `IRefreshable` interface.

For example, let's say you are monitoring the amount of followers a user has. The following example checks a user's followers every 30 seconds, and refreshes to ensure the most accurate numbers.

> [!NOTE]
> The `session` in the example below should be replaced with your `Session` object to provide authentication to the requests. See [Authentication](authentication.md) for more information.
```cs
User u = await User.FromUsername("Shedletsky", session);
while (true)
{
    await u.RefreshAsync();
    Console.WriteLine(u.Followers);

    await Task.Delay(30000);
}
```

If `RefreshAsync` is not called, `u.Followers` in the example above will always output the exact same number. This is because its data does not change until `RefreshAsync` is called.