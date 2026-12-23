import { dotnet } from './_framework/dotnet.js'

const is_browser = typeof window != "undefined";
if (!is_browser) throw new Error(`Expected to be running in a browser`);

const dotnetRuntime = await dotnet
    .withDiagnosticTracing(false)
    .create();

const config = dotnetRuntime.getConfig();

// Directory the app is served from, e.g. "" at the root or "/app".
const basePath = new URL('.', document.baseURI).pathname.replace(/\/$/, '');

await dotnetRuntime.runMain(config.mainAssemblyName, [basePath]);
