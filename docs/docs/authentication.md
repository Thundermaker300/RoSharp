> [!NOTE]
> The code samples provided in this document (and other documents going forward) will be using standard .ROBLOSECURITY-based authentication. Documentation using Cloud API keys will be released at a future date.

# Authentication - Sessions
This article goes over the authentication functionality of the RoSharp framework using **Sessions**. This article was last updated on the Version 2.0.0 release.

In RoSharp, a `Session` represents a form of authentication to the Roblox Web API. This can be either with a .ROBLOSECURITY token (which is the default behavior), or an Open Cloud Authentication key. Some API can be used without a session, but most of the API in the framework suggests or requires a session.

Sessions can be initialized directly and logged in using `LoginAsync` or `LoginWithAPIKeyAsync`. The following code sample will create and log into a session.
```cs
Session session = new Session();
await session.LoginAsync("<roblo security token here>");

Console.WriteLine(session.AuthUser.Username);
```

The session, declared `session`, will now be signed in to Roblox and can be used in API requests in the framework. The `LoginAsync` method will throw an error if authentication fails. The last line of code will log the username of the authenticated user.

> [!WARNING]
> You should NEVER store any sensitive information, including .ROBLOSECURITY tokens, directly in any production code. Anyone with access to the .ROBLOSECURITY token has access to the Roblox account it belongs to.

If you would like to log out of a session, use the `LogoutAsync` method.
```cs
session.LogoutAsync();
```

Some other session API are available as follows:
- `Session.API` - Provides some extended API specifically for the authenticated account (such as settings information, private messages, etc)
- `Session.AuthUser` - A `User` object for the authenticated user.
- `Session.Elapsed` - How long the session has been logged in for.
- `Session.LoggedIn` - True/false if the session is currently authenticated.
- `Session.Options` - Get/set custom options for the request.

## Session Options
The `Session` class has an `Options` property which can be set by initializing a `SessionOptions` class. This allows for configuration of the session.

Currently there is only one session option: `ProxyUrl`. When set, the default URL of all requests using this session changes from `roblox.com` to the provided URL. The following example sets the ProxyUrl.
```cs
SessionOptions options = new()
{
    ProxyUrl = "myproxyexample.com"
};

session.Options = options;
// All further requests will replace `roblox.com` with `myproxyexample.com`
```