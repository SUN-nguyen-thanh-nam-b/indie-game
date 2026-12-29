#!/bin/bash
# Rebuilds every character asset: build_all.sh [--build f|m] [--only step,...] [--out <dir>]
# Steps, in this order: textures bodies items clips held unity. README.md says what has to be installed.
# --build  one build only; default is every build that has a character in character_builds.py
# --out    writes the models to <dir>/{Bodies,Items,Animation,Held}, not into the game; no textures, no Unity
set -euo pipefail

HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT="$(cd "$HERE/../../.." && pwd)"
KEPT="$ROOT/.cache/characters"
BLENDER="${BLENDER:-blender}"
UNITY="${UNITY:-unity}"
UAL1_GLB="${UAL1_GLB:-$KEPT/UAL1_Standard.glb}"
UAL2_GLB="${UAL2_GLB:-$KEPT/UAL2_Standard.glb}"
export BLENDER_USER_RESOURCES="${BLENDER_USER_RESOURCES:-$KEPT/mpfb}"
UAL1_SHA=69591853d817488edaa8fd9bf8fc1d821eaeaf789f8627b3cd23b41c4ed67997
UAL2_SHA=8cee20ab1bc55130092447e810e26df22dd2803eccc54f52137a7d54d7ab88a8
STEPS="textures bodies items clips held unity"
GENERATORS="CreateCharacterMaterials CreateCharacterCatalog CreatePlayerAndHouseScene CreateAtmosphere"
PARTS=4

builds="" only="" out=""
stop() { echo "build_all: $*" >&2; exit 1; }
usage() { sed -n '2,5s/^# //p' "${BASH_SOURCE[0]}" >&2; exit 2; }
while [ $# -gt 0 ]; do
    [ $# -ge 2 ] || usage
    case "$1" in
        --build) case "$2" in f|m) builds="$2" ;; *) usage ;; esac ;;
        --only) only="${2//,/ }" ;;
        --out) mkdir -p "$2"; out="$(cd "$2" && pwd)" ;;
        *) usage ;;
    esac
    shift 2
done
for step in $only; do case " $STEPS " in *" $step "*) ;; *) usage ;; esac; done
if [ -n "$out" ]; then
    case " $only " in *" textures "*|*" unity "*) stop "textures and unity always work on the game itself; leave out --out" ;; esac
    only="${only:-bodies items clips held}"
fi
only="${only:-$STEPS}"
wants() { case " $only " in *" $1 "*) return 0 ;; *) return 1 ;; esac; }

MODELS="${out:-$ROOT/Assets/Game/Art/Models/Characters}"
CLIPS="$ROOT/Assets/Game/Art/Animation"
[ -z "$out" ] || CLIPS="$out/Animation"
LOGS="$(mktemp -d)"
trap 'rm -rf "$LOGS"' EXIT
trap 'pkill -P "$(jobs -p | paste -sd, -)" 2>/dev/null; exit 130' INT TERM

run_blender() { "$BLENDER" -b --python-exit-code 1 "$@" </dev/null; }

# start <label> <command...> runs a job beside at most PARTS - 1 others; finish waits for the rest.
pids=() labels=()
start() {
    local label="$1"; shift
    [ ${#pids[@]} -lt $PARTS ] || finish
    "$@" >"$LOGS/$label.log" 2>&1 &
    pids+=($!) labels+=("$label")
}
show_error() { # the Python traceback, or the end of the log
    if grep -q '^Traceback' "$1"; then
        awk '/^Traceback/ { on = 1 } on { print } on && /^[A-Za-z_.]+: / { exit }' "$1" >&2
    else
        tail -15 "$1" >&2
    fi
}
finish() {
    local i failed=""
    [ ${#pids[@]} -gt 0 ] || return 0
    for i in "${!pids[@]}"; do
        if wait "${pids[$i]}"; then
            grep -E '^(ITEM|BODY|CLIP|exported) ' "$LOGS/${labels[$i]}.log" || true
        else
            failed="$failed ${labels[$i]}"
            echo "---- ${labels[$i]} failed" >&2
            show_error "$LOGS/${labels[$i]}.log"
        fi
    done
    pids=() labels=()
    [ -z "$failed" ] || stop "failed:$failed"
}

check_pack() { # file sha256 page variable
    [ -f "$1" ] || stop "missing $1
  Get the free Standard version from $3, unzip it,
  and copy its Unreal-Godot/$(basename "$1") there, or set $4 to where it is."
    [ "$(shasum -a 256 "$1" | cut -d' ' -f1)" = "$2" ] || stop "$1 is not the version the clips were made from (SHA-256 $2)"
}

check_tools() {
    local version
    if wants textures || wants bodies || wants items || wants clips || wants held; then
        command -v "$BLENDER" >/dev/null || stop "Blender 5.3 is missing: get it from blender.org, or set BLENDER to the program"
        version="$("$BLENDER" --version | sed -n '1s/^Blender //p')"
        case "$version" in 5.3|5.3.*) ;; *) stop "Blender 5.3.x is needed, this is ${version:-unknown}" ;; esac
    fi
    if wants textures || wants bodies || wants items || wants clips; then
        [ -f "$BLENDER_USER_RESOURCES/extensions/user_default/mpfb/blender_manifest.toml" ] &&
            [ -d "$BLENDER_USER_RESOURCES/extensions/.user/user_default/mpfb/data/skins" ] || stop "no MPFB in $BLENDER_USER_RESOURCES
  Run tools/blender/characters/mpfb_setup.sh $KEPT/mpfb, or set BLENDER_USER_RESOURCES to a folder it made."
    fi
    if wants clips; then
        check_pack "$UAL1_GLB" $UAL1_SHA https://quaternius.itch.io/universal-animation-library UAL1_GLB
        check_pack "$UAL2_GLB" $UAL2_SHA https://quaternius.itch.io/universal-animation-library-2 UAL2_GLB
    fi
    if wants textures; then
        [ -d "$ROOT/.cache/polyhaven/stretch_poplin" ] || stop "the cloth photos are missing: run python3 tools/art/fetch_polyhaven.py"
    fi
}

faces() { # the characters of one build
    (cd "$HERE" && python3 -B -c "from character_builds import FACES; print(*(name for name, face in FACES.items() if face['build'] == '$1'))")
}

make_textures() {
    local script
    for script in "$HERE"/*_textures.py; do
        start "$(basename "$script" .py)" run_blender -P "$script"
    done
    finish
}

make_bodies() {
    local build name
    for build in $builds; do
        for name in $(faces "$build"); do
            start "body_$name" run_blender -P "$HERE/build_body.py" -- "$name" "$MODELS/Bodies/$name.fbx"
        done
    done
    finish
}

make_items() {
    local build part list
    for build in $builds; do
        run_blender --python-expr "import sys; sys.path.insert(0, '$HERE'); from build_wardrobe import fits; print('IDS', *fits('$build'))" >"$LOGS/ids" 2>&1 ||
            { show_error "$LOGS/ids"; stop "cannot read the wardrobe"; }
        for part in $(seq 1 $PARTS); do
            list="$(sed -n 's/^IDS //p' "$LOGS/ids" | tr ' ' '\n' | awk -v n=$PARTS -v k="$part" '(NR - 1) % n == k - 1' | paste -sd, -)"
            [ -z "$list" ] || start "items_${build}_$part" run_blender -P "$HERE/build_wardrobe.py" -- --build "$build" --items "$list" --out "$MODELS/Items"
        done
    done
    finish
}

make_clips() {
    local build
    for build in $builds; do
        start "clips_$build" run_blender -P "$HERE/convert_clips.py" -- "$build" "$UAL1_GLB" "$UAL2_GLB" "$CLIPS/clips_$build.fbx"
    done
    finish
}

make_held() {
    start held run_blender --factory-startup -P "$HERE/build_held_items.py" -- "$MODELS/Held"
    finish
}

in_unity() { "$UNITY" command script "$@" --wait --timeout 300; }

make_unity() {
    local name code=0
    cd "$ROOT"
    command -v "$UNITY" >/dev/null || { echo "unity: skipped, the unity command line is not installed"; return 0; }
    "$UNITY" command editor status >"$LOGS/unity" 2>&1 || code=$?
    if [ $code -eq 12 ]; then
        echo "unity: skipped, no Editor is connected. Open the project, then run build_all.sh --only unity"
        return 0
    fi
    [ $code -eq 0 ] || { cat "$LOGS/unity" >&2; stop "the Editor does not answer (exit $code)"; }
    in_unity eval --code '{ if (UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode) throw new System.Exception("leave play mode first"); UnityEditor.AssetDatabase.Refresh(); return "imported"; }'
    in_unity recompile
    for name in $GENERATORS; do
        echo "$name"
        in_unity run --file "tools/unity/$name.cs" --entry "$name.Run" || stop "$name failed"
    done
    # saving the prefab once more writes its network id
    in_unity eval --code '{ var player = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/Game/Prefabs/Player.prefab"); UnityEditor.EditorUtility.SetDirty(player.GetComponent<Unity.Netcode.NetworkObject>()); UnityEditor.AssetDatabase.SaveAssetIfDirty(player); return player.name; }'
}

check_tools
if [ -z "$builds" ]; then
    for build in f m; do [ -z "$(faces $build)" ] || builds="$builds $build"; done
fi
for step in $STEPS; do
    if wants "$step"; then
        echo "== $step"
        "make_$step"
    fi
done
echo "done: ${out:-the game}"
