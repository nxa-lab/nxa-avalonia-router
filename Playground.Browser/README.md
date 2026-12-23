# Browser playground

Avalonia.Browser host for the router, with real address bar sync.

```bash
dotnet run --project Playground.Browser
```

Open the printed URL. Navigating in the app updates the browser URL
(`pushState`); browser back and forward navigate the router (`popstate`).

The URL is applied at startup through `RouterUrlSync.Pull`, so opening
`/dashboard/profile` directly works as a deep link.

When publishing:

- `<base href="/" />` in `wwwroot/index.html` must match the hosting path
  (`/app/` when hosted under `/app`). `main.js` reads it to configure the router.
- The host must fall back to `index.html` for unknown paths, otherwise a
  refresh on a deep link returns 404 instead of starting the app.
