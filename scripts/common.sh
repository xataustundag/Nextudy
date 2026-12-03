#!/usr/bin/env bash
# Shared helpers for the Nextudy local scripts (macOS / Linux). Sourced, not executed.
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
APP_DIR="$ROOT_DIR/Nextudy"
STATE_DIR="$ROOT_DIR/.nextudy"
PID_FILE="$STATE_DIR/app.pid"
PORT_FILE="$STATE_DIR/app.port"
LOG_FILE="$STATE_DIR/app.log"
DB_MARKER="$STATE_DIR/db-started-by-scripts"
APP_DLL="bin/Debug/net10.0/Nextudy.dll"
CONTAINER_NAME="nextudy-postgres"

if [ -t 1 ]; then
  C_RESET=$'\033[0m'; C_GREEN=$'\033[32m'; C_RED=$'\033[31m'; C_YELLOW=$'\033[33m'; C_BLUE=$'\033[34m'; C_BOLD=$'\033[1m'
else
  C_RESET=""; C_GREEN=""; C_RED=""; C_YELLOW=""; C_BLUE=""; C_BOLD=""
fi

step() { printf '%s==>%s %s\n' "$C_BLUE$C_BOLD" "$C_RESET" "$*"; }
ok()   { printf '  %s✔%s %s\n' "$C_GREEN" "$C_RESET" "$*"; }
warn() { printf '  %s!%s %s\n' "$C_YELLOW" "$C_RESET" "$*"; }
fail() { printf '%sERROR:%s %s\n' "$C_RED$C_BOLD" "$C_RESET" "$*" >&2; exit 1; }

require_cmd() {
  command -v "$1" >/dev/null 2>&1 || fail "'$1' is not installed or not on PATH. $2"
}

load_env() {
  [ -f "$ROOT_DIR/.env" ] || fail ".env not found. Run ./setup-local.sh first."
  set -a
  # shellcheck disable=SC1091
  . "$ROOT_DIR/.env"
  set +a
  NEXTUDY_USE_DOCKER="${NEXTUDY_USE_DOCKER:-true}"
  NEXTUDY_DB_HOST="${NEXTUDY_DB_HOST:-localhost}"
  NEXTUDY_DB_PORT="${NEXTUDY_DB_PORT:-5433}"
  NEXTUDY_DB_NAME="${NEXTUDY_DB_NAME:-nextudy_local}"
  NEXTUDY_DB_USER="${NEXTUDY_DB_USER:-nextudy_demo}"
  NEXTUDY_TEST_DB_NAME="${NEXTUDY_TEST_DB_NAME:-nextudy_test}"
  NEXTUDY_APP_PORT="${NEXTUDY_APP_PORT:-5000}"
  [ -n "${NEXTUDY_DB_PASSWORD:-}" ] || fail "NEXTUDY_DB_PASSWORD is empty in .env."
  export ASPNETCORE_ENVIRONMENT="LocalDemo"
  export ConnectionStrings__DefaultConnection="Host=$NEXTUDY_DB_HOST;Port=$NEXTUDY_DB_PORT;Database=$NEXTUDY_DB_NAME;Username=$NEXTUDY_DB_USER;Password=$NEXTUDY_DB_PASSWORD"
  mkdir -p "$STATE_DIR"
}

compose() {
  if docker compose version >/dev/null 2>&1; then
    docker compose --project-directory "$ROOT_DIR" -f "$ROOT_DIR/compose.yaml" --env-file "$ROOT_DIR/.env" "$@"
  elif command -v docker-compose >/dev/null 2>&1; then
    docker-compose --project-directory "$ROOT_DIR" -f "$ROOT_DIR/compose.yaml" --env-file "$ROOT_DIR/.env" "$@"
  else
    fail "Docker Compose is not available. Install Docker Desktop, or set NEXTUDY_USE_DOCKER=false in .env."
  fi
}

using_docker() { [ "${NEXTUDY_USE_DOCKER}" = "true" ]; }

check_docker() {
  require_cmd docker "Install Docker Desktop (https://www.docker.com/products/docker-desktop/) or set NEXTUDY_USE_DOCKER=false in .env."
  docker info >/dev/null 2>&1 || fail "Docker is installed but not running. Start Docker Desktop and try again."
}

db_container_running() {
  [ "$(docker inspect -f '{{.State.Running}}' "$CONTAINER_NAME" 2>/dev/null || true)" = "true" ]
}

# Starts the Nextudy PostgreSQL container (only this project's service) and waits for its health check.
start_db() {
  check_docker
  if db_container_running; then
    ok "PostgreSQL container '$CONTAINER_NAME' is already running."
  else
    step "Starting PostgreSQL (Docker, 127.0.0.1:$NEXTUDY_DB_PORT)"
    compose up -d db >/dev/null || fail "Could not start the PostgreSQL container. Is port $NEXTUDY_DB_PORT already in use? Change NEXTUDY_DB_PORT in .env."
    touch "$DB_MARKER"
  fi
  wait_for_db_healthy
}

wait_for_db_healthy() {
  local status=""
  for _ in $(seq 1 60); do
    status="$(docker inspect -f '{{.State.Health.Status}}' "$CONTAINER_NAME" 2>/dev/null || echo missing)"
    if [ "$status" = "healthy" ]; then ok "PostgreSQL is healthy."; return 0; fi
    sleep 1
  done
  fail "PostgreSQL did not become healthy (status: $status). Check: docker logs $CONTAINER_NAME"
}

# For a non-Docker PostgreSQL: check the TCP port answers.
check_external_db() {
  if command -v pg_isready >/dev/null 2>&1; then
    pg_isready -h "$NEXTUDY_DB_HOST" -p "$NEXTUDY_DB_PORT" -d "$NEXTUDY_DB_NAME" -U "$NEXTUDY_DB_USER" >/dev/null 2>&1 \
      || fail "PostgreSQL is not reachable at $NEXTUDY_DB_HOST:$NEXTUDY_DB_PORT. Start your local PostgreSQL server."
  else
    (exec 3<>"/dev/tcp/$NEXTUDY_DB_HOST/$NEXTUDY_DB_PORT") 2>/dev/null \
      || fail "PostgreSQL is not reachable at $NEXTUDY_DB_HOST:$NEXTUDY_DB_PORT. Start your local PostgreSQL server."
  fi
  ok "PostgreSQL is reachable at $NEXTUDY_DB_HOST:$NEXTUDY_DB_PORT."
}

ensure_db() {
  if using_docker; then start_db; else check_external_db; fi
}

port_in_use() {
  if command -v lsof >/dev/null 2>&1; then
    lsof -nP -iTCP:"$1" -sTCP:LISTEN >/dev/null 2>&1
  else
    (exec 3<>"/dev/tcp/127.0.0.1/$1") 2>/dev/null
  fi
}

choose_port() {
  local p
  for p in "$NEXTUDY_APP_PORT" 5050 5080 5081 5082 5090 5100 5200 5500; do
    if ! port_in_use "$p"; then echo "$p"; return 0; fi
  done
  fail "No free local port found. Set NEXTUDY_APP_PORT in .env to a free port."
}

app_running() {
  [ -f "$PID_FILE" ] || return 1
  local pid; pid="$(cat "$PID_FILE")"
  [ -n "$pid" ] && kill -0 "$pid" 2>/dev/null && ps -p "$pid" -o command= 2>/dev/null | grep "Nextudy.dll" >/dev/null
}

# Runs a maintenance command (migrate | seed | verify | reset --confirm) with the LocalDemo configuration.
db_command() {
  (cd "$APP_DIR" && dotnet "$APP_DLL" db "$@")
}

build_app() {
  dotnet build "$APP_DIR/Nextudy.csproj" -c Debug --nologo -v quiet -clp:ErrorsOnly >/dev/null 2>"$STATE_DIR/build.err" \
    || { cat "$STATE_DIR/build.err" >&2; dotnet build "$APP_DIR/Nextudy.csproj" -c Debug --nologo -clp:ErrorsOnly | tail -20; fail "Build failed (see errors above)."; }
}

print_demo_info() {
  local port="$1"
  cat <<EOF

${C_BOLD}Nextudy is running:${C_RESET}  ${C_GREEN}http://localhost:${port}${C_RESET}

${C_BOLD}Demo accounts${C_RESET} (password for all: Demo123!)
  Alex Morgan    alex@nextudy.demo
  Sarah Wilson   sarah@nextudy.demo
  Michael Chen   michael@nextudy.demo
  Emma Davis     emma@nextudy.demo
  Or use the "Sign In as Demo Student" button on the login page.

Logs:  $LOG_FILE
Stop:  ./stop-local.sh
EOF
}
