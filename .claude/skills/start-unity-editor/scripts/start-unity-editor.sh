#!/bin/bash
# Usage: bash start-unity-editor.sh [--restart]
# Exit codes: 0 ready, 2 unsaved scenes block the restart, 3 editor hung, 4 editor did not become ready.
PROJECT="$(cd "$(dirname "$0")/../../../.." && pwd)"
RESTART=0
[ "$1" = "--restart" ] && RESTART=1
cd "$PROJECT" || exit 1

editor_pid() {
  ps -axo pid=,args= | grep "Unity.app/Contents/MacOS/Unity -projectpath $PROJECT" | grep -v grep | awk '{print $1}' | head -1
}

editor_state() {
  unity command script eval --timeout 20 --code 'return UnityEditor.EditorApplication.isCompiling || UnityEditor.EditorApplication.isUpdating ? "busy" : "ready";' 2>/dev/null \
    | grep -v claude-code-hint | tail -1 | cut -f3
}

wait_ready() {
  for i in $(seq 1 72); do
    [ "$(editor_state)" = "ready" ] && return 0
    sleep 5
  done
  return 1
}

PID=$(editor_pid)
if [ -n "$PID" ]; then
  STATE=$(editor_state)
  if [ "$RESTART" = 0 ] && [ "$STATE" = "ready" ]; then
    echo "already running: pid=$PID"
  else
    if [ -z "$STATE" ]; then
      echo "editor pid=$PID does not answer commands; trying to close it"
    else
      echo "closing editor pid=$PID"
    fi
    if ! unity close "$PROJECT" --timeout 60; then
      if [ -n "$(editor_pid)" ] && [ -z "$STATE" ]; then
        echo "BLOCKED_HUNG: editor pid=$PID did not close. Ask the user before killing it."
        exit 3
      fi
      if [ -n "$(editor_pid)" ]; then
        echo "BLOCKED_UNSAVED: the editor has unsaved scenes or Prefab Stage edits. Ask the user: save (unity close --save) or discard (unity close --discard)."
        exit 2
      fi
    fi
    PID=""
  fi
fi

if [ -z "$PID" ]; then
  echo "opening editor"
  unity open "$PROJECT" 2>&1 | grep -v claude-code-hint | grep -v "Hub project registry"
fi

if ! wait_ready; then
  echo "NOT_READY: editor did not answer within 6 minutes (pid=$(editor_pid))"
  exit 4
fi

echo "pid: $(editor_pid)"
unity command console get 2>&1 | grep -v claude-code-hint | grep -E "^counts:"
unity command console get 2>&1 | grep -v claude-code-hint | grep -oE '"compilationFailed":(true|false)'
claude mcp list 2>/dev/null | grep -i "unity-editor-mcp" | sed 's/ - / | /'
echo "git status:"
git status --short
