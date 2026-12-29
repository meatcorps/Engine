#!/bin/bash
# Run in a clean, self-contained macOS publish folder.
# Usage: bash package-tailer.sh [path/to/icon.icns]
set -euo pipefail

app=Tailer.app
exe=Meatcorps.Engine.Tailer
icon=${1:-./icon.icns}
if [[ "$icon" != /* ]]; then icon="$PWD/$icon"; fi

for file in "$exe" "$exe.dll" "$exe.deps.json" "$exe.runtimeconfig.json" \
    libcoreclr.dylib Assets/Fonts/unscii-16.ttf Assets/icon.png "$icon"; do
    if [[ ! -f "$file" || ! -s "$file" ]]; then
        printf 'Missing or empty file: %s\n' "$file" >&2
        exit 1
    fi
done

stage=$(mktemp -d "./.tailer-build.XXXXXXXX")
trap 'rm -rf "$stage"' EXIT
contents="$stage/$app/Contents"
mkdir -p "$contents/MacOS" "$contents/Resources"

# Preserve the publish layout, including native dependencies and locale folders.
shopt -s dotglob nullglob
for item in ./*; do
    case "$item" in
        ./*.app|./.tailer-build.*|./*.icns|./*.sh|./.DS_Store) continue ;;
    esac
    cp -R "$item" "$contents/MacOS/"
done
chmod +x "$contents/MacOS/$exe"
cp "$icon" "$contents/Resources/Tailer.icns"

cp -R "./Assets" "$contents/Resources/"

cat > "$contents/Info.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>CFBundleDevelopmentRegion</key><string>en</string>
  <key>CFBundleExecutable</key><string>$exe</string>
  <key>CFBundleIdentifier</key><string>com.meatcorps.tailer</string>
  <key>CFBundleInfoDictionaryVersion</key><string>6.0</string>
  <key>CFBundleName</key><string>Tailer</string>
  <key>CFBundleDisplayName</key><string>Tailer</string>
  <key>CFBundlePackageType</key><string>APPL</string>
  <key>CFBundleShortVersionString</key><string>1.0.0</string>
  <key>CFBundleVersion</key><string>1</string>
  <key>CFBundleIconFile</key><string>Tailer.icns</string>
  <key>NSHighResolutionCapable</key><true/>
</dict>
</plist>
PLIST

plutil -lint "$contents/Info.plist"
if [[ -e "$app" || -L "$app" ]]; then
    backup="Tailer-previous-$(date +%Y%m%d-%H%M%S)-$$.app"
    mv "$app" "$backup"
    printf 'Previous app saved as %s\n' "$backup"
fi
mv "$stage/$app" "$app"
printf 'Ready: %s/%s\n' "$PWD" "$app"
