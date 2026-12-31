#!/usr/bin/env bash
# Builds RelicShare.dll (every game-version build in one DLL) into out/.
# Needs lib/ with sts2.dll, 0Harmony.dll and GodotSharp.dll copied from the NEWEST game version
# (Slay the Spire 2/data_sts2_windows_x86_64/). Older-version code reaches members that changed by reflection.
set -e
cd "$(dirname "$0")"
dotnet build RelicShare.csproj -c Release -p:GameLibs="$(pwd)/lib" -o out
echo "Install: copy out/RelicShare.dll and RelicShare.json into mods/RelicShare/ (delete any old RelicShare.V1xx.dll files there)"
