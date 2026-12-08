# Getting Started
This article goes over basic functionality of the RoSharp framework. This article was last updated on the Version 2.0.0 release.

## Sessions
In RoSharp, a `Session` represents a form of authentication to the Roblox Web API. This can be either with a .ROBLOSECURITY token (which is the default behavior), or an Open Cloud Authentication key. Some API can be used without a session, but most of the API in the framework suggests or requires a session.

Sessions can be initialized directly and logged in using `LoginAsync` or `LoginWithAPIKeyAsync`. The following code sample will create and log into a session.
```cs
Session s = new Session();
await s.LoginAsync("<roblo security token here>");

Console.WriteLine(session.AuthUser.Username);
```

The session, declared `s`, will now be signed in to Roblox and can be used in API requests in the framework. The `LoginAsync` method will throw an error if authentication fails. The last line of code will log the username of the authenticated user.
