#!/usr/bin/env bash
# Stops only what the Nextudy scripts started: the web app process (from .nextudy/app.pid)
# and the nextudy-postgres container. Data in the nextudy_pgdata volume is kept.
# Usage: ./stop-local.sh [--keep-db]
# shellcheck source=scripts/common.sh
. "$(dirname "$0")/scripts/common.sh"

KEEP_DB=false
[ "${1:-}" = "--keep-db" ] && KEEP_DB=true
mkdir -p "$STATE_DIR"

step "Stopping the Nextudy web app"
if app_running; then
  pid="$(cat "$PID_FILE")"
  kill "$pid"
  for _ in $(seq 1 15); do kill -0 "$pid" 2>/dev/null || break; sleep 1; done
  kill -0 "$pid" 2>/dev/null && kill -9 "$pid"
  ok "Stopped Nextudy (PID $pid)."
else
  ok "Nextudy web app is not running (nothing started by these scripts)."
fi
rm -f "$PID_FILE" "$PORT_FILE"

if $KEEP_DB; then
  ok "Leaving PostgreSQL running (--keep-db)."
  exit 0
fi

if [ -f "$ROOT_DIR/.env" ]; then load_env; fi
if [ "${NEXTUDY_USE_DOCKER:-true}" = "true" ] && command -v docker >/dev/null 2>&1 && docker info >/dev/null 2>&1; then
  step "Stopping the Nextudy PostgreSQL container"
  if db_container_running; then
    compose stop db >/dev/null
    ok "Stopped '$CONTAINER_NAME'. Data is preserved in the 'nextudy_pgdata' volume."
  else
    ok "'$CONTAINER_NAME' is not running."
  fi
  rm -f "$DB_MARKER"
else
  ok "Not using Docker; your local PostgreSQL server was left untouched."
fi
