# Shared by setup and capture-one. Keep private data outside the source tree.
data="${XDG_DATA_HOME:-$HOME/.local/share}/capture-one-22"
export WINEPREFIX="$data/prefix"
export WINEDLLOVERRIDES='winemenubuilder.exe,mshtml='
export WINEDEBUG="${WINEDEBUG:-fixme-all}"
unset DOTNET_STARTUP_HOOKS
drive="$WINEPREFIX/drive_c"
app="$drive/Program Files/Capture One 22"
