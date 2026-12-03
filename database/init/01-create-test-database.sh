#!/bin/sh
# Runs once, when the Docker volume is first initialised.
# Creates a separate database for destructive integration tests so they never touch the demo data.
set -e
TEST_DB="${NEXTUDY_TEST_DB_NAME:-nextudy_test}"
EXISTS=$(psql -tA --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" -c "SELECT 1 FROM pg_database WHERE datname = '$TEST_DB'")
if [ "$EXISTS" != "1" ]; then
  psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" -c "CREATE DATABASE \"$TEST_DB\" OWNER \"$POSTGRES_USER\""
fi
echo "Nextudy: test database '$TEST_DB' is ready."
