
#!/usr/bin/env bash
set -e

PROJECT="Nxa.Avalonia.Router/Nxa.Avalonia.Router.csproj"
OUTPUT="./release"

echo "Cleaning previous release..."
rm -rf "$OUTPUT"
mkdir -p "$OUTPUT"

echo "Building and packing..."
dotnet pack "$PROJECT" \
    --configuration Release \
    --output "$OUTPUT"

echo ""
echo "Package ready:"
ls -lh "$OUTPUT"/*.nupkg

echo ""
echo "Release folder: $OUTPUT"
