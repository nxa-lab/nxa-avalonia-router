# Nxa.Avalonia.Router

A path-based routing library for [Avalonia UI](https://avaloniaui.net/) that lets you build composable views using URL-like paths.

`Nxa.Avalonia.Router` provides a simple way to map paths to Avalonia controls and navigate between views using `RouterHost`.

## Features

- **Path-based navigation** – Map paths to views and navigate using URL-like strings.
- **Composable views** – Embed `RouterHost` controls in your application.
- **Navigation guards** – Optionally control whether a route can be activated.
- **Declarative UI support** – Works with both standard Avalonia XAML and Avalonia.Markup.Declarative.

## Installation

Install the NuGet package:

```bash
dotnet add package Nxa.Avalonia.Router
```

The package depends on Avalonia and `Nxa.Avalonia.Provider`.

## Basic usage

### 1. Create a router

Register routes by associating a path with a control factory.

```csharp
var router = new Router
{
    Routes =
    [
        new("/Home", () => new HomePage()),
        new("/Settings", () => new SettingsPage())
    ]
};
```

### 2. Add a RouterHost

A `RouterHost` displays the control produced by the router.

With XAML:

```xml
<router:RouterHost x:Name="MainRouter" />
```

Assign the router in the code-behind:

```csharp
MainRouter.Router = router;
```

With Avalonia.Markup.Declarative:

```csharp
new RouterHost
{
    Router = router
}
```

### 3. Navigate

Call `NavigateTo` with the desired path:

```csharp
router.NavigateTo("/Home");
router.NavigateTo("/Settings");
```

`NavigateTo` returns `true` when a matching route is found and navigation is allowed; otherwise, it returns `false`.

## Navigation guards

Routes can optionally define a navigation guard:

```csharp
var router = new Router
{
    Routes =
    [
        new("/Home", () => new HomePage()),
        new("/Admin", () => new AdminPage(), () => user.IsAdmin)
    ]
};
```

The guard is evaluated before navigation. If it returns `false`, navigation is rejected.

## Requirements

- .NET 10
- Avalonia UI 12.2 or later
- Nxa.Avalonia.Provider

## License

This project is licensed under the [MIT License](LICENSE).