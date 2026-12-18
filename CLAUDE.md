# Modular monolith template

.NET 10 modular monolith, DDD on writes, vertical slices on reads. Products fork this repository, so nothing in it may know a product. `Products` is the plain module, `Inventory` holds the advanced patterns.

Rules live in `.claude/rules/`. The number in a file name is its section: a citation such as "CLAUDE.md §4" is `04-persistence.md`. Section 14 binds every task: @.claude/rules/14-architecture-decisions.md

## Never

- Never let a module project reference another module's project. Modules meet only in `Common.IntegrationEvents` and `Common.InterModuleRequests`.
- Never put business logic into `src/Common`.
- Never register a module by name in the host: modules load from `src/Host/Host/Configurations/modules.json`.
- Never add a bool parameter to a method in `src/Common` (`BoolParameterTests` holds the few that exist, and its list only shrinks).
- Never edit a test to make it pass, and never fix a bug without a test that failed first.
- Never edit a generated file by hand: `openapi/openapi.json` (`make openapi`), `scenarios/` (`make scenarios`), `build/knowledge/` (`make reference-docs`), `graphify-out/`.

## Facts

- Commands are in the `Makefile`. `make check-migration-drift` is the gate for a schema change, not `make build`. `make ef-update-all` is for the local database only.
- Local containers: `mm.postgres`, `mm.rabbitmq`, `mm.redis`, `mm.keycloak`, `mm.aspire-dashboard`.
- The IAM module has no database. `IdentitySchemeOptions.Scheme` is a one-time setup choice.
- `graphify query "<question>"`, `graphify path "<A>" "<B>"` and `graphify explain "<concept>"` search the knowledge graph in `graphify-out/`.
- What a module or a platform service does is stated by the names of its tests, and recorded per entry point under `scenarios/`. Why it is built that way: `docs/ARCHITECTURE.md`.
- Who may call what, what can be set, what each event and request is called by the business, and who produces, consumes, handles and schedules what: generated from the code by `make reference-docs` into `build/knowledge/`. `tools/ReferenceGenerators/ReferenceRun.cs` lists the generators.
