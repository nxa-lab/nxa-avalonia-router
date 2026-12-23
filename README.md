
# Nxa.Avalonia.Router

A path-based routing library for [Avalonia UI](https://avaloniaui.net/) that brings URL-style navigation to Avalonia applications.

`Nxa.Avalonia.Router` provides a composable navigation system that lets you map paths to Avalonia controls, extract route parameters, and embed independent routers within your application.

## Features

- **Path-based navigation** – Navigate between views using URL-like paths.
- **Route parameters** – Define dynamic routes such as `/users/{id}` and access extracted parameters.
- **Nested routing** – Build hierarchical navigation structures using `RouterHost` and `RouterOutlet`.
- **Composable views** – Place router hosts inside existing application layouts.
- **Navigation guards** – Control whether a route can be activated or redirect navigation.
- **URL navigation** – Route application and web URLs such as `nxa://home/settings?tab=1`.
- **Deep linking** – Receive URLs from the operating system on Windows, Linux and macOS.
- **Browser URL sync** – Keep the router and the browser address bar in sync in WebAssembly apps.
- **Declarative UI support** – Compatible with standard Avalonia XAML and Avalonia.Markup.Declarative.

## Installation

Install the NuGet package:

```bash
dotnet add package Nxa.Avalonia.Router
```

The package depends on Avalonia and `Nxa.Avalonia.Provider`.

## Basic Usage

### 1. Create a Router

Create a router and register routes by associating paths with control factories.

```csharp
var router = new Router
{
    InitialRoute = "/",
    Routes =
    [
        new()
        {
            Path = "/",
            PageFactory = ctx => new HomePage()
        },
        new()
        {
            Path = "/Settings",
            PageFactory = ctx => new SettingsPage()
        }
    ]
};
```

### 2. Add a RouterHost

A `RouterHost` displays the view associated with the current route.

**XAML**

```xml
<router:RouterHost x:Name="MainRouter" />
```

Assign the router in code-behind:

```csharp
MainRouter.Router = router;
```

**Avalonia.Markup.Declarative**

```csharp
new RouterHost
{
    Router = router
}
```

### 3. Navigate

Use `NavigateTo` to navigate to a registered path.

```csharp
router.NavigateTo("/");
router.NavigateTo("/Settings");
```

`NavigateTo` returns `true` when navigation succeeds and `false` when no matching route is found or navigation is rejected.

## Route Parameters

Routes support dynamic path segments using curly braces.

```csharp
var router = new Router
{
    Routes =
    [
        new()
        {
            Path = "/users/{id}",
            PageFactory = ctx =>
                new UserPage(ctx.Parameters["id"])
        }
    ]
};
```

Navigate using a concrete value:

```csharp
router.NavigateTo("/users/42");
```

The parameter is available through the route context:

```csharp
PageFactory = ctx =>
{
    var id = ctx.Parameters["id"];
    return new UserPage(id);
};
```

Route parameters are URL-decoded before being added to the parameter dictionary.

The route context also exposes:

- `Parameters` – Extracted path parameters.
- `Data` – Optional data passed to `NavigateTo`.
- `FullPath` – The requested path.

You can pass additional data during navigation:

```csharp
router.NavigateTo("/users/42", userObject);
```

Access it through:

```csharp
PageFactory = ctx =>
{
    var user = ctx.Data as User;
    return new UserPage(user);
};
```

## Nested Routing

Nested routing allows you to create hierarchical navigation structures while keeping parent layouts alive during child navigation.

A route with children acts as a layout route. Its page must contain a `RouterOutlet`, which defines where the child router will display its content.

### 1. Define Nested Routes

```csharp
var router = new Router
{
    InitialRoute = "/dashboard/profile",
    Routes =
    [
        new()
        {
            Path = "/dashboard",
            PageFactory = _ => new DashboardPage(),
            Children =
            [
                new()
                {
                    Path = "/profile",
                    PageFactory = _ => new ProfilePage()
                },
                new()
                {
                    Path = "/settings",
                    PageFactory = _ => new SettingsPage()
                }
            ]
        }
    ]
};
```

### 2. Add a RouterOutlet

Your layout page must contain a `RouterOutlet`.

```csharp
public class DashboardPage : UserControl
{
    public DashboardPage()
    {
        Content = new StackPanel
        {
            Children =
            {
                new TextBlock { Text = "Dashboard" },
                new RouterOutlet()
            }
        };
    }
}
```

### 3. How It Works

When navigating to `/dashboard/profile`:

1. The root router matches `/dashboard`.
2. It builds `DashboardPage`.
3. It creates a child router using the route's `Children`.
4. The child `RouterHost` is placed inside the `RouterOutlet`.
5. The child router resolves `/profile` and displays `ProfilePage`.

Each nested `RouterHost` manages its own routing level.

This allows multiple levels of nesting:

```text
RouterHost
└── DashboardPage
    └── RouterOutlet
        └── RouterHost
            └── ProfileLayout
                └── RouterOutlet
                    └── RouterHost
                        └── ProfilePage
```

Parent layouts remain alive while navigating between their child routes.

## Navigation Guards

Routes can define a navigation guard to control navigation.

A guard returns:

- `null` – Allow navigation.
- A path – Redirect navigation to another route.

Example:

```csharp
new()
{
    Path = "/admin",
    NavigationGuard = () =>
        isAuthenticated ? null : "/login",
    PageFactory = _ => new AdminPage()
}
```

If the guard returns `/login`, navigation is redirected to that path.

## URL Navigation

`Router` can route application and web URLs directly. For custom schemes the URI
host becomes the first path segment:

```csharp
router.NavigateToUrl("nxa://home/settings?tab=1");
// same as router.NavigateTo("/home/settings?tab=1");

router.NavigateToUrl("https://example.com/home/settings");
// web URLs ignore the host -> /home/settings
```

Matched route contexts expose the query string and fragment:

```csharp
PageFactory = ctx =>
{
    var tab = ctx.Query["tab"];   // from ?tab=1
    var section = ctx.Fragment;   // from #details
    return new SettingsPage(tab, section);
};
```

## Deep Linking

Deep linking lets a URL such as `nxa://home/settings` start the app and
navigate to `/home/settings`.

### 1. Pick a scheme

Use a scheme unique to your app, for example `nxa` or `my-app`.

### 2. Register the scheme with the OS

Ready-to-use snippets for the playground are in
[`docs/deep-linking`](docs/deep-linking/README.md):

| Platform | Registration | How the URL arrives |
| --- | --- | --- |
| Linux | `docs/deep-linking/linux/install.sh` writes a `.desktop` file and calls `xdg-mime` | command line argument |
| Windows | `docs/deep-linking/windows/register-url-handler.ps1` writes `HKCU\Software\Classes\nxa` | command line argument |
| macOS | add `CFBundleURLTypes` from `docs/deep-linking/macos/Info.plist.snippet.xml` to the `.app` bundle | `IActivatableLifetime.Activated` |

On Linux the registration can be checked with:

```bash
xdg-mime query default x-scheme-handler/nxa
xdg-open 'nxa://home'
```

### 3. Receive the URL in the app

Windows and Linux pass the URL as an argument. macOS and mobile deliver it
through the activatable lifetime, both on cold start and while running.

```csharp
// Windows / Linux
var args = (Application.Current?.ApplicationLifetime
    as IClassicDesktopStyleApplicationLifetime)?.Args;

var launchUrl = RouterUrlActivation.FromArgs(args);

if (launchUrl != null)
    router.NavigateToUrl(launchUrl);

// macOS / mobile
RouterUrlActivation.Attach(
    Application.Current!,
    url => router.NavigateToUrl(url));
```

`RouterHost` renders a route that was already navigated, so assigning the
router and handling the URL can happen in either order.

`NavigateToUrl` returns `false` when no route matches. Fall back to a known
route when needed:

```csharp
if (!router.NavigateToUrl(url))
    router.NavigateTo("/");
```

### 4. Optional: single instance

By default every URL launch starts a new process. If you want a single window,
forward the URL to the running instance with a named mutex plus a named pipe
(or DBus activation on Linux) before creating the window.

## Browser URL Sync

In an Avalonia browser (WebAssembly) app the address bar is the URL source of
truth. `BrowserRouteUrlHistory` and `RouterUrlSync` keep it and the router in
sync in both directions.

### 1. Reference the browser target

The package contains `lib/net10.0-browser1.0`, so a project targeting
`net10.0-browser` (with `Avalonia.Browser`) gets `BrowserRouteUrlHistory`
automatically.

### 2. Configure the page

`wwwroot/index.html` needs a `<base>` tag that matches where the app is
hosted, so relative assets still load on deep links:

```html
<!-- hosted at the site root -->
<base href="/" />

<!-- hosted under /app -->
<base href="/app/" />
```

`main.js` reads the same value to configure the router base path:

```js
const basePath = new URL('.', document.baseURI).pathname.replace(/\/$/, '');
await dotnetRuntime.runMain(config.mainAssemblyName, [basePath]);
```

The host must also serve `index.html` for unknown paths (SPA fallback),
otherwise refreshing `/dashboard/profile` returns 404.

### 3. Connect the router

```csharp
public MainView()
{
    var router = CreateRouter();

    // Use "/app" when hosted under /app.
    var history = new BrowserRouteUrlHistory();
    var sync = new RouterUrlSync(router, history);

    Content = new RouterHost { Router = router };

    // Apply the URL the page was opened with.
    // The argument is the fallback for the site root.
    sync.Pull("/");
}
```

### 4. What happens next

| Action | Result |
| --- | --- |
| `router.NavigateTo("/settings")` | `history.pushState` for `/settings` |
| Browser back / forward | `popstate` calls `router.NavigateTo(url)` |
| Startup, redirects, unknown paths | `history.replaceState` |

`RouterUrlSync` ignores the router event it caused itself, so a back/forward
navigation does not add another history entry.

Nested routers work too: the root router raises `UrlChanged` with the combined
path (see [Nested URL Paths](#nested-url-paths)).

### 5. Other address bars

Implement `IRouteUrlHistory` (`GetCurrentPath`, `Push`, `Replace`,
`PathChanged`) to sync any other URL source, such as a WebView or an in-app
address box, and reuse `RouterUrlSync`:

```csharp
var sync = new RouterUrlSync(router, myHistory);
sync.Pull();
```

A complete example is in `Playground.Browser`.

## Nested URL Paths

Nested routers report their combined path through `Router.CurrentFullPath`,
and the root router raises `UrlChanged` whenever any level navigates. This is
what lets a nested layout route such as `/dashboard/profile` stay in sync with
the address bar.

## Tests

```bash
dotnet test --project Nxa.Avalonia.Router.Tests/Nxa.Avalonia.Router.Tests.csproj
```

## Declarative UI Support

`Nxa.Avalonia.Router` works with Avalonia.Markup.Declarative.

You can compose router hosts and outlets directly inside your declarative views.

```csharp
new StackPanel()
    .Children([
        new TextBlock().Text("Application"),
        new RouterHost { Router = router }
    ]);
```

For nested layouts:

```csharp
new StackPanel()
    .Children([
        new TextBlock().Text("Dashboard"),
        new RouterOutlet()
    ]);
```

## License

MIT License.
