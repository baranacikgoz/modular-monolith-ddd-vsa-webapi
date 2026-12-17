---
description: Add an EF Core migration with its committed SQL script, or remove and squash migrations safely.
argument-hint: "<Module> <MigrationName>"
allowed-tools: Read, Bash, Glob, Grep
---

`make ef-add-{Module} name=X`, then `make ef-script-{Module} from={Previous} to=X` (`from=0` for the first), then `make check-migration-drift`. Only the script under `migrations/{Module}/` reaches a deployed database, and a build does not see that folder.

- A change to a shared EF configuration (the `AuditLog` base, for example) needs a migration in every module that shares it, otherwise the host fails at startup with `PendingModelChangesWarning`.
- A generated `STORED` column (full-text search) rewrites every row under an `ACCESS EXCLUSIVE` lock. On a large table that is a maintenance window.
- A plain `CREATE INDEX` on a table with production data blocks writes. Use `CREATE INDEX CONCURRENTLY` through `migrationBuilder.Sql(..., suppressTransaction: true)`, and make sure the script runner does not wrap the file in a transaction.
- Read the generated files for unintended drops and renames.

## Removing, renaming or squashing

`check-migration-drift` matches only ids that exist in the model, so an orphaned script passes it and later applies a dead schema to a fresh database. Delete every `migrations/{Module}/*.sql` whose migration id has no file in `{Module}.Infrastructure/Persistence/Migrations/`, regenerate the scripts of the remaining migrations in order, and run the check again.
