#!/bin/bash
# Installs MPFB and its CC0 asset pack into a private Blender profile: mpfb_setup.sh <dir>
# Then run every script here with BLENDER_USER_RESOURCES=<dir>. MPFB itself (GPL) never enters this repository.
set -euo pipefail
dir="${1:?usage: mpfb_setup.sh <dir>}"
mkdir -p "$dir/download"

fetch() { # name url sha256
    local file="$dir/download/$1"
    [ -f "$file" ] || curl -fsSL -o "$file" "$2"
    echo "$3  $file" | shasum -a 256 -c -
}

fetch mpfb.zip https://github.com/makehumancommunity/mpfb2/archive/refs/tags/v2.0.18.zip \
    ada7c4ff11e79cf6ed9b441bccabc52c9359f2848b988f66e89c14c30b21fed7 &
fetch assets.zip https://files.makehumancommunity.org/asset_packs/makehuman_system_assets/makehuman_system_assets_cc0.zip \
    b542127a8e25547c7c29c19f2d1d2adb9a664c80396ecd694095dbc8028a0107 &
for job in $(jobs -p); do wait "$job"; done

unzip -q -o "$dir/download/mpfb.zip" -d "$dir/download/mpfb"
mkdir -p "$dir/extensions/user_default/mpfb" "$dir/extensions/.user/user_default/mpfb/data"
cp -R "$dir"/download/mpfb/mpfb2-*/src/mpfb/ "$dir/extensions/user_default/mpfb/"
unzip -q -o "$dir/download/assets.zip" -d "$dir/extensions/.user/user_default/mpfb/data"
echo "ready: export BLENDER_USER_RESOURCES=$dir"
