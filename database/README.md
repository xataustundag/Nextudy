# Database files

EF Core migrations in `Nextudy/Data/Migrations/` are the **single source of truth** for the schema. They are applied by
`./setup-local.sh`, by `dotnet run -- db migrate`, and automatically on startup in the LocalDemo and Development environments.
The SQL files below are generated from them; they never need to be run when the scripts are used.

| Path | What it is | When to use it |
|---|---|---|
| `init/01-create-test-database.sh` | Run **once** by the PostgreSQL Docker image when the `nextudy_pgdata` volume is first created. Creates the separate `nextudy_test` database used by the integration tests. | Automatic (Docker) |
| `schema/nextudy_schema.sql` | `dotnet ef migrations script --idempotent` output: all 14 tables, keys, indexes and check constraints. Every block checks `__EFMigrationsHistory`, and the script records the migration it applied. | Creating the schema without the .NET tools, or reviewing it. Safe to run twice; afterwards `db migrate` finds nothing to do. |
| `demo-data/nextudy_demo_data.sql` | `pg_dump --data-only --column-inserts` of a freshly reset LocalDemo database (December 3, 2026): 4 fictional users (password `Demo123!`, stored as PBKDF2 hashes), 19 sessions, 38 participations, 18 tasks, 36 events, 2 notifications, 2 metadata rows. | Loading example data into an **empty** schema without running the app. Dates are fixed to the snapshot day; prefer `./reset-demo.sh`, which reseeds with dates relative to today. |

```bash
# Example: empty database -> schema -> optional demo data
psql -h localhost -p 5433 -U nextudy_demo -d nextudy_local -f database/schema/nextudy_schema.sql
psql -h localhost -p 5433 -U nextudy_demo -d nextudy_local -f database/demo-data/nextudy_demo_data.sql
```

Verified on 2026-12-03: schema → data → schema again on an empty scratch database completed without errors; row counts matched the list above.

Regenerate after adding a migration:

```bash
cd Nextudy
dotnet ef migrations script --idempotent -o ../database/schema/nextudy_schema.sql
```

No real user data is stored in this repository. Database dumps (`*.dump`, `*.backup`, `backups/`) are git-ignored.
