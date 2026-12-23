using Nxa.Avalonia.Router;
using Xunit;

namespace Nxa.Avalonia.Router.Tests;

public class RouterUrlTests
{
    [Theory]
    [InlineData("nxa://home/settings?tab=1#section", "/home/settings", "tab=1", "section")]
    [InlineData("nxa:///home/settings", "/home/settings", "", "")]
    [InlineData("nxa:home/settings", "/home/settings", "", "")]
    [InlineData("https://example.com/users/42?q=a", "/users/42", "q=a", "")]
    [InlineData("http://example.com/", "/", "", "")]
    [InlineData("/plain/path?x=1", "/plain/path", "x=1", "")]
    [InlineData("relative/path", "/relative/path", "", "")]
    public void Parse_SplitsPathQueryAndFragment(
        string url,
        string path,
        string query,
        string fragment)
    {
        var parts = RouterUrl.Parse(url);

        Assert.Equal(path, parts.Path);
        Assert.Equal(query, parts.Query);
        Assert.Equal(fragment, parts.Fragment);
    }

    [Fact]
    public void Parse_Null_ReturnsRoot()
    {
        var parts = RouterUrl.Parse(null);

        Assert.Equal("/", parts.Path);
        Assert.Equal("", parts.Query);
        Assert.Equal("", parts.Fragment);
    }

    [Theory]
    [InlineData("nxa://home", true)]
    [InlineData("https://example.com", true)]
    [InlineData("/home/settings", false)]
    [InlineData("C:\\temp\\file.txt", false)]
    [InlineData("home", false)]
    public void IsUrl_DetectsAbsoluteUrls(string value, bool expected)
    {
        Assert.Equal(expected, RouterUrl.IsUrl(value));
    }

    [Theory]
    [InlineData("", "/home", "/home")]
    [InlineData("/", "/home", "/home")]
    [InlineData("/dashboard", "/profile", "/dashboard/profile")]
    [InlineData("/dashboard", "/", "/dashboard")]
    [InlineData("/dashboard/", "profile?x=1", "/dashboard/profile?x=1")]
    public void Combine_JoinsPaths(string basePath, string path, string expected)
    {
        Assert.Equal(expected, RouterUrl.Combine(basePath, path));
    }

    [Fact]
    public void FromArgs_FindsUrl()
    {
        var url = RouterUrlActivation.FromArgs(["--flag", "nxa://home/settings"]);

        Assert.Equal("nxa://home/settings", url);
    }

    [Fact]
    public void FromArgs_AcceptsUrlArgumentPrefix()
    {
        var url = RouterUrlActivation.FromArgs(["--url=nxa://settings"]);

        Assert.Equal("nxa://settings", url);
    }

    [Fact]
    public void FromArgs_IgnoresPathsAndFlags()
    {
        Assert.Null(RouterUrlActivation.FromArgs(["/home", "--debug", "C:\\temp"]));
    }

    [Fact]
    public void ParseQuery_DecodesKeysAndValues()
    {
        var query = RouterUrl.ParseQuery("?name=Hello+World&path=%2Fhome");

        Assert.Equal("Hello World", query["name"]);
        Assert.Equal("/home", query["path"]);
    }
}
