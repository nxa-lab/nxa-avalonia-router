using System;

namespace Nxa.Avalonia.Router;

/// <summary>
/// Keeps a router and a URL history in sync in both directions.
/// Router navigation pushes a history entry; history changes
/// (back/forward, deep links) navigate the router.
/// </summary>
public sealed class RouterUrlSync : IDisposable
{
    private readonly Router _router;
    private readonly IRouteUrlHistory _history;
    private bool _syncing;
    private bool _disposed;

    public RouterUrlSync(Router router, IRouteUrlHistory history)
    {
        _router = router ?? throw new ArgumentNullException(nameof(router));
        _history = history ?? throw new ArgumentNullException(nameof(history));

        _router.UrlChanged += OnRouterUrlChanged;
        _history.PathChanged += OnHistoryPathChanged;
    }

    /// <summary>
    /// Navigates the router to the path currently in the history.
    /// Call once during startup. The current history entry is replaced
    /// with the resolved route so no extra entry is created.
    /// </summary>
    /// <param name="defaultPath">
    /// Route to use when the history is empty or at the site root.
    /// </param>
    public void Pull(string? defaultPath = null)
    {
        if (_disposed)
            return;

        var path = _history.GetCurrentPath();

        if (string.IsNullOrWhiteSpace(path) || (path == "/" && defaultPath is not null))
            path = defaultPath ?? "/";

        NavigateFromHistory(path);

        _history.Replace(_router.CurrentFullPath);
    }

    private void NavigateFromHistory(string path)
    {
        if (_syncing)
            return;

        _syncing = true;

        try
        {
            var navigated = _router.NavigateTo(path);

            if (!navigated && RouterUrl.ToPath(path) != "/")
                navigated = _router.NavigateTo("/");

            if (navigated &&
                !string.Equals(_router.CurrentFullPath, path, StringComparison.Ordinal))
            {
                _history.Replace(_router.CurrentFullPath);
            }
        }
        finally
        {
            _syncing = false;
        }
    }

    private void OnHistoryPathChanged(object? sender, string path)
        => NavigateFromHistory(path);

    private void OnRouterUrlChanged(string path)
    {
        if (_syncing || _disposed)
            return;

        if (string.Equals(_history.GetCurrentPath(), path, StringComparison.Ordinal))
            return;

        _history.Push(path);
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _router.UrlChanged -= OnRouterUrlChanged;
        _history.PathChanged -= OnHistoryPathChanged;
    }
}
