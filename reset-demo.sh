#!/usr/bin/env bash
# Clears and reseeds the LOCAL DEMO database (fresh, date-relative sample data).
# Safety: requires typing RESET (or --confirm), only accepts a loopback host and the database
# name 'nextudy_local', and the app itself re-verifies the target before deleting anything.
# Docker containers and volumes are never removed.
# shellcheck source=scripts/common.sh
. "$(dirname "$0")/scripts/common.sh"

require_cmd dotnet "Install the .NET 10 SDK."
load_env

case "$NEXTUDY_DB_HOST" in
  localhost|127.0.0.1|::1) ;;
  *) fail "Refusing to reset: database host '$NEXTUDY_DB_HOST' is not local." ;;
esac
[ "$NEXTUDY_DB_NAME" = "nextudy_local" ] || fail "Refusing to reset: database '$NEXTUDY_DB_NAME' is not the dedicated demo database 'nextudy_local'."

cat <<EOF
${C_YELLOW}${C_BOLD}This deletes ALL records in the local demo database${C_RESET}
  database: $NEXTUDY_DB_NAME on $NEXTUDY_DB_HOST:$NEXTUDY_DB_PORT
and recreates the four demo accounts and sample data with dates relative to today.
EOF

if [ "${1:-}" != "--confirm" ]; then
  printf 'Type RESET to continue: '
  read -r answer
  [ "$answer" = "RESET" ] || fail "Cancelled. Nothing was changed."
fi

ensure_db
build_app

step "Verifying the target database"
db_command verify || fail "Refusing to reset: the target is not verified as the dedicated local demo database."

step "Resetting and reseeding"
db_command reset --confirm || fail "Reset failed."
ok "Demo database was reset. Signed-in browsers will need to log in again."
