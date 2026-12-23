# Deep linking

These snippets register the `nxa://` scheme for the playground. Replace the
scheme and executable with your own.

| Platform | Registration | How the URL reaches the app |
| --- | --- | --- |
| Windows | `windows/register-url-handler.ps1` (HKCU) | Command line argument (`desktop.Args`) |
| Linux | `linux/install.sh` (`.desktop` + `xdg-mime`) | Command line argument (`desktop.Args`) |
| macOS | `macos/Info.plist.snippet.xml` in the `.app` bundle | `IActivatableLifetime.Activated` |

Pass URLs to the router with:

```csharp
// Windows and Linux
var url = RouterUrlActivation.FromArgs(desktop.Args);
if (url != null)
    router.NavigateToUrl(url);

// macOS and mobile
RouterUrlActivation.Attach(Application.Current!, url => router.NavigateToUrl(url));
```

`RouterUrl` converts `nxa://home/settings?tab=1` to the router path
`/home/settings?tab=1`; the host becomes the first path segment.

A second launch normally starts a second process. If you want the URL to be
handed to the already running instance, add a single-instance check (named
mutex plus named pipe or a DBus activation on Linux) before creating the
window, and forward the argument to the first process.
