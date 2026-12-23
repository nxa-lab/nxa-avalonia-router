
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

Pass a URL received from the operating system to the router:

- **Windows / Linux** – the URL arrives as a command line argument.
- **macOS / mobile** – subscribe to the activatable lifetime.

```csharp
// Windows and Linux
var args = (Application.Current?.ApplicationLifetime
    as IClassicDesktopStyleApplicationLifetime)?.Args;

var url = RouterUrlActivation.FromArgs(args);

if (url != null)
    router.NavigateToUrl(url);

// macOS and mobile
RouterUrlActivation.Attach(
    Application.Current!,
    url => router.NavigateToUrl(url));
```

Registration snippets for the `nxa://` scheme are in
[`docs/deep-linking`](docs/deep-linking/README.md).

## Browser URL Sync

In an Avalonia browser (WebAssembly) app, keep the router in sync with the
address bar:

```csharp
var history = new BrowserRouteUrlHistory();
var sync = new RouterUrlSync(router, history);

// Apply the URL the page was opened with.
// The optional argument is used when the URL is the site root.
sync.Pull("/");
```

After that:

- Router navigation calls `history.pushState`.
- Browser back/forward (`popstate`) navigates the router.
- Redirects and startup use `history.replaceState`.

`BrowserRouteUrlHistory` is included in the browser target of the package. Any
other address bar (web view, in-app URL box) can implement `IRouteUrlHistory`
and use the same `RouterUrlSync`.

If the app is hosted under a sub path, pass it to the constructor:
`new BrowserRouteUrlHistory("/app")`.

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
