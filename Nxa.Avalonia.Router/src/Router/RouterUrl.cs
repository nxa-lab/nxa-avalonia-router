using System;
using System.Collections.Generic;

namespace Nxa.Avalonia.Router;

/// <summary>
/// A router URL split into its path, query and fragment parts.
/// </summary>
public sealed record RouterUrlParts(string Path, string Query, string Fragment)
{
    public string PathAndQuery =>
        string.IsNullOrEmpty(Query) ? Path : Path + "?" + Query;

    public string Full =>
        Path
        + (string.IsNullOrEmpty(Query) ? "" : "?" + Query)
        + (string.IsNullOrEmpty(Fragment) ? "" : "#" + Fragment);
}

/// <summary>
/// Helpers for turning application and web URLs into router paths.
/// </summary>
public static class RouterUrl
{
    /// <summary>
    /// Splits a URL into path, query and fragment.
    /// Custom schemes treat the URI host as the first path segment,
    /// so <c>nxa://home/settings?tab=1</c> becomes <c>/home/settings</c>.
    /// Web URLs (<c>http</c>/<c>https</c>) ignore the host.
    /// </summary>
    public static RouterUrlParts Parse(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return new RouterUrlParts("/", "", "");

        url = url.Trim();

        if (TryParseAbsolute(url, out var absolute))
            return absolute;

        var fragment = "";

        var hashIndex = url.IndexOf('#');

        if (hashIndex >= 0)
        {
            fragment = url[(hashIndex + 1)..];
            url = url[..hashIndex];
        }

        var query = "";

        var queryIndex = url.IndexOf('?');

        if (queryIndex >= 0)
        {
            query = url[(queryIndex + 1)..];
            url = url[..queryIndex];
        }

        return new RouterUrlParts(NormalizePath(url), query, fragment);
    }

    /// <summary>
    /// Returns only the router path of a URL.
    /// </summary>
    public static string ToPath(string? url) => Parse(url).Path;

    /// <summary>
    /// Returns the router path and query of a URL.
    /// </summary>
    public static string ToPathAndQuery(string? url) => Parse(url).PathAndQuery;

    /// <summary>
    /// Combines an absolute base path with a path relative to it.
    /// </summary>
    public static string Combine(string? basePath, string? path)
    {
        var baseParts = Parse(basePath);
        var pathParts = Parse(path);

        var prefix = baseParts.Path == "/"
            ? ""
            : baseParts.Path.TrimEnd('/');

        var relative = pathParts.Path == "/"
            ? ""
            : pathParts.Path.TrimStart('/');

        var combined = string.IsNullOrEmpty(prefix)
            ? "/" + relative
            : prefix + "/" + relative;

        if (combined.Length > 1)
            combined = combined.TrimEnd('/');

        if (combined.Length == 0)
            combined = "/";

        return combined
            + (string.IsNullOrEmpty(pathParts.Query) ? "" : "?" + pathParts.Query)
            + (string.IsNullOrEmpty(pathParts.Fragment) ? "" : "#" + pathParts.Fragment);
    }

    /// <summary>
    /// Parses a query string into a case-insensitive dictionary.
    /// </summary>
    public static Dictionary<string, string> ParseQuery(string? query)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrEmpty(query))
            return result;

        query = query.TrimStart('?');

        foreach (var pair in query.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var index = pair.IndexOf('=');
            var key = index < 0 ? pair : pair[..index];
            var value = index < 0 ? "" : pair[(index + 1)..];

            result[Decode(key)] = Decode(value);
        }

        return result;
    }

    /// <summary>
    /// Returns true when the value looks like an absolute URL
    /// (for example <c>nxa://home</c> or <c>https://example.com/home</c>).
    /// </summary>
    public static bool IsUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var colon = value.IndexOf(':');

        // A single letter scheme is a Windows drive (C:\...), not a URL.
        return colon > 1 && IsScheme(value[..colon]);
    }

    private static bool TryParseAbsolute(string url, out RouterUrlParts parts)
    {
        parts = new RouterUrlParts("/", "", "");

        var colon = url.IndexOf(':');

        if (colon <= 1 || !IsScheme(url[..colon]))
            return false;

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            string.IsNullOrEmpty(uri.Scheme))
            return false;

        var isWeb = uri.Scheme.Equals("http", StringComparison.OrdinalIgnoreCase) ||
                    uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase);

        var path = uri.AbsolutePath;

        if (!isWeb && !string.IsNullOrEmpty(uri.Host))
            path = "/" + uri.Host + path;

        parts = new RouterUrlParts(
            NormalizePath(path),
            uri.Query.TrimStart('?'),
            uri.Fragment.TrimStart('#'));

        return true;
    }

    private static bool IsScheme(string value)
    {
        if (value.Length < 2 || !char.IsLetter(value[0]))
            return false;

        foreach (var c in value)
        {
            if (!char.IsLetterOrDigit(c) && c is not ('+' or '-' or '.'))
                return false;
        }

        return true;
    }

    private static string NormalizePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return "/";

        path = path.Trim();

        return path.StartsWith('/') ? path : "/" + path;
    }

    private static string Decode(string value)
    {
        try
        {
            return Uri.UnescapeDataString(value.Replace('+', ' '));
        }
        catch (UriFormatException)
        {
            return value;
        }
    }
}
