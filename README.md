# Nxa.Avalonia.Router

A path-based routing library for [Avalonia UI](https://avaloniaui.net/) that brings URL-style navigation to Avalonia applications.

`Nxa.Avalonia.Router` provides a composable navigation system that lets you map paths to Avalonia controls, extract route parameters, and embed independent routers within your application.

## Features

- **Path-based navigation** – Navigate between views using URL-like paths.
- **Route parameters** – Define dynamic routes such as `/users/{id}` and access extracted parameters.
- **Nested routing** – Embed independent routers using `RouterHost` to build hierarchical navigation structures.
- **Composable views** – Place router hosts inside existing application layouts.
- **Navigation guards** – Control whether a route can be activated.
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

Routes