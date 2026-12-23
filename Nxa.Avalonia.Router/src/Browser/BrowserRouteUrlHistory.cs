using System;
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;

namespace Nxa.Avalonia.Router;

/// <summary>
/// URL history backed by the browser address bar.
/// Requires the browser target framework of the router package.
/// </summary>
[SupportedOSPlatform("browser")]
public sealed class BrowserRouteUrlHistory : IRouteUrlHistory, IDisposable
{
    private static readonly Action PopStateHandler = OnPopState;
    private static event EventHandler? PopState;
    private static bool _listening;

    private readonly string _basePath;
    private bool _disposed;

    /// <param name="basePath">
    /// Path the application is hosted under, for example <c>/app</c>.
    /// Defaults to the site root.
    /// </param>
    public BrowserRouteUrlHistory(string? basePath = null)
    {
        _basePath = NormalizeBasePath(basePath);

        if (!_listening)
        {
            BrowserInterop.AddEventListener("popstate", PopStateHandler);
            _listening = true;
        }

        PopState += HandlePopState;
    }

    public event EventHandler<string>? PathChanged;

    public string GetCurrentPath()
    {
        var parts = RouterUrl.Parse(BrowserInterop.GetLocationHref());
        var path = StripBasePath(parts.Path);

        return path
            + (string.IsNullOrEmpty(parts.Query) ? "" : "?" + parts.Query)
            + (string.IsNullOrEmpty(parts.Fragment) ? "" : "#" + parts.Fragment);
    }

    public void Push(string path) => SetState(push: true, path);

    public void Replace(string path) => SetState(push: false, path);

    private void SetState(bool push, string path)
    {
        if (string.Equals(GetCurrentPath(), path, StringComparison.Ordinal))
            return;

        var url = ApplyBasePath(path);

        if (push)
            BrowserInterop.PushState("", "", url);
        else
            BrowserInterop.ReplaceState("", "", url);
    }

    private void HandlePopState(object? sender, EventArgs args)
    {
        if (_disposed)
            return;

        PathChanged?.Invoke(this, GetCurrentPath());
    }

    private static void OnPopState() => PopState?.Invoke(null, EventArgs.Empty);

    private string StripBasePath(string path)
    {
        if (_basePath.Length == 0)
            return EnsureLeadingSlash(path);

        if (path.Equals(_basePath, StringComparison.OrdinalIgnoreCase))
            return "/";

        if (path.StartsWith(_basePath + "/", StringComparison.OrdinalIgnoreCase))
            return path[_basePath.Length..];

        return EnsureLeadingSlash(path);
    }

    private string ApplyBasePath(string path)
    {
        path = EnsureLeadingSlash(path);

        if (_basePath.Length == 0)
            return path;

        return path == "/" ? _basePath + "/" : _basePath + path;
    }

    private static string NormalizeBasePath(string? basePath)
    {
        if (string.IsNullOrWhiteSpace(basePath))
            return "";

        var path = RouterUrl.ToPath(basePath);

        return path == "/" ? "" : path.TrimEnd('/');
    }

    private static string EnsureLeadingSlash(string path)
        => string.IsNullOrEmpty(path)
            ? "/"
            : path.StartsWith('/') ? path : "/" + path;

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        PopState -= HandlePopState;
    }
}

internal static partial class BrowserInterop
{
    [JSImport("globalThis.location.toString")]
    internal static partial string GetLocationHref();

    [JSImport("globalThis.history.pushState")]
    internal static partial void PushState(string state, string unused, string url);

    [JSImport("globalThis.history.replaceState")]
    internal static partial void ReplaceState(string state, string unused, string url);

    [JSImport("globalThis.addEventListener")]
    internal static partial void AddEventListener(
        string type,
        [JSMarshalAs<JSType.Function>] Action listener);
}
