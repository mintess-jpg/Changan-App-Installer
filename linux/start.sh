#!/bin/sh
set -eu
dir=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
if [ -z "$DISPLAY" ]; then
 echo "An X11 display is required. On Wayland enable XWayland." >&2
 exit 1
fi
if ! command -v adb >/dev/null 2>&1; then
 echo "USB ADB unavailable. Install adb or android-tools. Signing still works." >&2
fi
exec "$dir/Changan735" "$@"
