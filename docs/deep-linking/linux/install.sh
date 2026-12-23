#!/usr/bin/env bash
# Registers a URL scheme for the current user on Linux.
# Usage: ./install.sh [scheme] [executable]
set -euo pipefail

SCHEME="${1:-nxa}"
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../../.." && pwd)"
EXEC="${2:-$ROOT/Playground.Xaml/bin/Debug/net10.0/Playground.Xaml}"

if [ ! -x "$EXEC" ]; then
    echo "Executable not found: $EXEC" >&2
    echo "Build Playground.Xaml first or pass the path as the second argument." >&2
    exit 1
fi

DATA_HOME="${XDG_DATA_HOME:-$HOME/.local/share}"
DESKTOP_FILE="${SCHEME}-router-playground.desktop"

mkdir -p "$DATA_HOME/applications"

cat > "$DATA_HOME/applications/$DESKTOP_FILE" <<EOF
[Desktop Entry]
Type=Application
Name=Nxa Router Playground
Exec=$EXEC %u
MimeType=x-scheme-handler/$SCHEME;
Terminal=false
EOF

update-desktop-database "$DATA_HOME/applications" 2>/dev/null || true
xdg-mime default "$DESKTOP_FILE" "x-scheme-handler/$SCHEME"

echo "Registered $SCHEME:// -> $EXEC"
echo "Try: xdg-open '$SCHEME://home'"
