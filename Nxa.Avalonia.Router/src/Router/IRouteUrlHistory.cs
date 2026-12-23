using System;

namespace Nxa.Avalonia.Router;

/// <summary>
/// A URL history the router can stay in sync with
/// (a browser address bar, a web view or an in-app address bar).
/// </summary>
public interface IRouteUrlHistory
{
    /// <summary>
    /// Gets the current path, including query and fragment when present.
    /// </summary>
    string GetCurrentPath();

    /// <summary>
    /// Adds a new history entry.
    /// </summary>
    void Push(string path);

    /// <summary>
    /// Replaces the current history entry.
    /// </summary>
    void Replace(string path);

    /// <summary>
    /// Raised when the path changes outside the router
    /// (back/forward navigation or an external deep link).
    /// </summary>
    event EventHandler<string>? PathChanged;
}
