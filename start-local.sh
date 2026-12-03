#!/usr/bin/env bash
# Starts PostgreSQL (if needed) and the Nextudy web app on http://localhost.
# Usage: ./start-local.sh            run in the background (logs in .nextudy/app.log)
#        ./start-local.sh --foreground   run in this terminal (Ctrl+C to stop)
# shellcheck source=scripts/common.sh
. "$(dirname "$0")/scripts/common.sh"

FOREGROUND=false
[ "${1:-}" = "--foreground" ] && FOREGROUND=true

require_cmd dotnet "Install the .NET 10 SDK, then run ./setup-local.sh"
load_env

if app_running; then
  ok "Nextudy is already running (PID $(cat "$PID_FILE"))."
  print_demo_info "$(cat "$PORT_FILE" 2>/dev/null || echo "$NEXTUDY_APP_PORT")"
  exit 0
fi

step "Checking the database"
ensure_db

step "Building"
build_app
ok "Build is up to date."

PORT="$(choose_port)"
if [ "$PORT" != "$NEXTUDY_APP_PORT" ]; then
  warn "Port $NEXTUDY_APP_PORT is in use (on macOS usually AirPlay Receiver). Using port $PORT instead."
fi
export ASPNETCORE_URLS="http://localhost:$PORT"

if $FOREGROUND; then
  print_demo_info "$PORT"
  echo "Press Ctrl+C to stop."
  cd "$APP_DIR" && exec dotnet "$APP_DLL"
fi

step "Starting Nextudy on http://localhost:$PORT"
cd "$APP_DIR"
nohup dotnet "$APP_DLL" >"$LOG_FILE" 2>&1 </dev/null &
echo $! >"$PID_FILE"
cd "$ROOT_DIR"
echo "$PORT" >"$PORT_FILE"

for _ in $(seq 1 60); do
  if curl -fsS -o /dev/null "http://localhost:$PORT/Account/Login" 2>/dev/null; then
    ok "Nextudy is responding."
    print_demo_info "$PORT"
    exit 0
  fi
  if ! app_running; then
    tail -30 "$LOG_FILE" >&2
    rm -f "$PID_FILE"
    fail "Nextudy exited during startup (log above)."
  fi
  sleep 1
done
tail -30 "$LOG_FILE" >&2
fail "Nextudy did not respond within 60 seconds (log above)."
