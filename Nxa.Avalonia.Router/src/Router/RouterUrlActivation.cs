using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;

namespace Nxa.Avalonia.Router;

/// <summary>
/// Helpers for receiving URLs that launched or activated the application.
/// </summary>
public static class RouterUrlActivation
{
    private const string UrlArgumentPrefix = "--url=";

    /// <summary>
    /// Returns the first URL found in command line arguments, if any.
    /// </summary>
    public static string? FromArgs(IEnumerable<string>? args)
    {
        if (args is null)
            return null;

        foreach (var arg in args)
        {
            if (string.IsNullOrWhiteSpace(arg))
                continue;

            if (arg.StartsWith(UrlArgumentPrefix, StringComparison.OrdinalIgnoreCase))
            {
                var value = arg[UrlArgumentPrefix.Length..];

                if (RouterUrl.IsUrl(value))
                    return value;

                continue;
            }

            if (RouterUrl.IsUrl(arg))
                return arg;
        }

        return null;
    }

    /// <summary>
    /// Invokes <paramref name="onUrl"/> for URLs passed on the command line.
    /// </summary>
    public static IDisposable AttachArgs(
        IEnumerable<string>? args,
        Action<string> onUrl)
    {
        ArgumentNullException.ThrowIfNull(onUrl);

        var url = FromArgs(args);

        if (url is null)
            return EmptyDisposable.Instance;

        onUrl(url);

        return EmptyDisposable.Instance;
    }

    /// <summary>
    /// Listens for URL activations of an activatable application lifetime.
    /// Currently raised on macOS and mobile platforms.
    /// </summary>
    public static IDisposable Attach(
        IActivatableLifetime lifetime,
        Action<string> onUrl)
    {
        ArgumentNullException.ThrowIfNull(lifetime);
        ArgumentNullException.ThrowIfNull(onUrl);

        void Handler(object? sender, ActivatedEventArgs args)
        {
            if (args.Kind != ActivationKind.OpenUri)
                return;

            if (args is ProtocolActivatedEventArgs protocol &&
                protocol.Uri is not null)
            {
                onUrl(protocol.Uri.OriginalString);
            }
        }

        lifetime.Activated += Handler;

        return new ActionDisposable(() => lifetime.Activated -= Handler);
    }

    /// <summary>
    /// Listens for URL activations on the application, if its lifetime supports it.
    /// </summary>
    public static IDisposable Attach(
        Application application,
        Action<string> onUrl)
    {
        ArgumentNullException.ThrowIfNull(application);

        if (application.TryGetFeature(typeof(IActivatableLifetime)) is IActivatableLifetime lifetime)
            return Attach(lifetime, onUrl);

        return EmptyDisposable.Instance;
    }

    private sealed class ActionDisposable(Action action) : IDisposable
    {
        private Action? _action = action;

        public void Dispose()
        {
            var current = _action;
            _action = null;
            current?.Invoke();
        }
    }

    private sealed class EmptyDisposable : IDisposable
    {
        public static readonly EmptyDisposable Instance = new();

        public void Dispose()
        {
        }
    }
}
