#!/usr/bin/env bash
# Prepares Nextudy for local demos: checks tools, creates .env, restores packages, starts PostgreSQL,
# applies migrations, seeds demo data and builds the app. Safe to run more than once.
# shellcheck source=scripts/common.sh
. "$(dirname "$0")/scripts/common.sh"

step "Checking required tools"
require_cmd dotnet "Install the .NET 10 SDK from https://dotnet.microsoft.com/download/dotnet/10.0"
dotnet --list-sdks | grep '^10\.' >/dev/null || fail ".NET 10 SDK not found. Installed SDKs: $(dotnet --list-sdks | tr '\n' ' ')"
ok ".NET SDK $(dotnet --list-sdks | grep '^10\.' | tail -1 | cut -d' ' -f1)"

if [ ! -f "$ROOT_DIR/.env" ]; then
  step "Creating .env from .env.example"
  if command -v openssl >/dev/null 2>&1; then
    password="nx_$(openssl rand -hex 16)"
  else
    password="nx_$(od -An -N16 -tx1 /dev/urandom | tr -d ' \n')"
  fi
  sed "s/^NEXTUDY_DB_PASSWORD=.*/NEXTUDY_DB_PASSWORD=$password/" "$ROOT_DIR/.env.example" > "$ROOT_DIR/.env"
  chmod 600 "$ROOT_DIR/.env"
  ok "Created .env with a random local-only database password."
else
  ok ".env already exists (kept as is)."
fi
load_env

if using_docker; then
  check_docker
  ok "Docker $(docker version --format '{{.Server.Version}}' 2>/dev/null) is running."
  if ! db_container_running && port_in_use "$NEXTUDY_DB_PORT"; then
    fail "Port $NEXTUDY_DB_PORT is already in use by another program. Set NEXTUDY_DB_PORT in .env to a free port (e.g. 5434)."
  fi
else
  warn "NEXTUDY_USE_DOCKER=false: using an existing PostgreSQL server at $NEXTUDY_DB_HOST:$NEXTUDY_DB_PORT."
fi

step "Restoring .NET packages (needs internet the first time)"
dotnet restore "$ROOT_DIR/Nextudy.sln" --nologo -v quiet || fail "dotnet restore failed. Check your internet connection for the first setup."
ok "Packages restored."

ensure_db

step "Building Nextudy"
build_app
ok "Build succeeded."

step "Applying database migrations"
db_command migrate || fail "Migrations failed. Check the database settings in .env."
ok "Database schema is up to date."

step "Creating demo data (idempotent)"
db_command seed || fail "Seeding failed."
ok "Demo accounts and sample records are present."

cat <<EOF

${C_GREEN}${C_BOLD}Setup complete.${C_RESET}
  Start the app:   ./start-local.sh
  Stop it:         ./stop-local.sh
  Reset demo data: ./reset-demo.sh
EOF
