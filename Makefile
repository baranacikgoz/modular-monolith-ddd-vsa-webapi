# Makefile: single entry point for all developer commands

# Include the .env file (SonarQube vars)
-include .env

# Temporary solution filter that excludes docker-compose.dcproj
SLNF_BUILD = ModularMonolith.Build.slnf

.PHONY: build test test-common test-host test-iam test-products test-inventory test-outbox test-notifications test-backgroundjobs test-behavior-tracer test-reference-generators test-scenario-audit sonar \
        ef-add-Notifications ef-add-Products ef-add-Inventory ef-add-Outbox ef-update-all \
        ef-script-Notifications ef-script-Products ef-script-Inventory ef-script-Outbox ef-script-all \
        check-migration-drift openapi scenarios behavior-cards reference-docs scenario-audit scenario-audit-seed \
        perf perf-smoke perf-down \
        perf-rider perf-rider-smoke perf-rider-down
# ── Build & Test ──────────────────────────────────────────────────────────────

build:
	@echo "Building all projects (excluding docker-compose.dcproj)..."
	@PROJECTS=$$(find src -name "*.csproj" | awk '{print "\"" $$0 "\""}' | paste -sd "," -); \
	echo '{"solution":{"path":"ModularMonolith.sln","projects":['"$$PROJECTS"']}}' > $(SLNF_BUILD); \
	dotnet build $(SLNF_BUILD); \
	EXIT_CODE=$$?; \
	rm -f $(SLNF_BUILD); \
	exit $$EXIT_CODE

test-common:
	@echo "▶️ Testing Common..."
	dotnet test --project src/Common/Common.Tests/Common.Tests.csproj

test-host:
	@echo "▶️ Testing Host..."
	dotnet test --project src/Host/Host.Tests/Host.Tests.csproj

test-iam:
	@echo "▶️ Testing IAM..."
	dotnet test --project src/Modules/IAM/IAM.Tests/IAM.Tests.csproj

test-products:
	@echo "▶️ Testing Products..."
	dotnet test --project src/Modules/Products/Products.Tests/Products.Tests.csproj

test-inventory:
	@echo "▶️ Testing Inventory..."
	dotnet test --project src/Modules/Inventory/Inventory.Tests/Inventory.Tests.csproj

test-outbox:
	@echo "▶️ Testing Outbox..."
	dotnet test --project src/Modules/Outbox/Outbox.Tests/Outbox.Tests.csproj

test-notifications:
	@echo "▶️ Testing Notifications..."
	dotnet test --project src/Modules/Notifications/Notifications.Tests/Notifications.Tests.csproj

test-backgroundjobs:
	@echo "▶️ Testing BackgroundJobs..."
	dotnet test --project src/Modules/BackgroundJobs/BackgroundJobs.Tests/BackgroundJobs.Tests.csproj

test-behavior-tracer:
	@echo "▶️ Testing BehaviorTracer..."
	dotnet test --project tools/BehaviorTracer.Tests/BehaviorTracer.Tests.csproj

test-reference-generators:
	@echo "▶️ Testing ReferenceGenerators..."
	dotnet test --project tools/ReferenceGenerators.Tests/ReferenceGenerators.Tests.csproj

test-scenario-audit:
	@echo "▶️ Testing ScenarioAudit..."
	dotnet test --project tools/ScenarioAudit.Tests/ScenarioAudit.Tests.csproj

test: test-common test-host test-iam test-products test-inventory test-outbox test-notifications test-backgroundjobs test-behavior-tracer test-reference-generators test-scenario-audit
	@echo "=========================================================="
	@echo "✅ All tests completed successfully!"

sonar:
	@echo "Beginning SonarQube analysis..."
	@dotnet sonarscanner begin /k:"$(SonarProjectName)" /d:sonar.login="$(SonarToken)" /d:sonar.host.url="$(SonarHostUrl)"
	@$(MAKE) build
	@dotnet sonarscanner end /d:sonar.login="$(SonarToken)"
	@echo "Finished SonarQube analysis."

# ── EF Migration Targets ─────────────────────────────────────────────────────
# Usage: make ef-add-Products name=AddProductSku

ef-add-Notifications:
	dotnet ef migrations add $(name) \
		--project src/Modules/Notifications/Notifications.Infrastructure \
		--startup-project src/Host/Host \
		--context NotificationsDbContext \
		--output-dir Persistence/Migrations \
		--namespace Notifications.Infrastructure.Migrations

ef-add-Products:
	dotnet ef migrations add $(name) \
		--project src/Modules/Products/Products.Infrastructure \
		--startup-project src/Host/Host \
		--context ProductsDbContext \
		--output-dir Persistence/Migrations \
		--namespace Products.Infrastructure.Migrations

ef-add-Inventory:
	dotnet ef migrations add $(name) \
		--project src/Modules/Inventory/Inventory.Infrastructure \
		--startup-project src/Host/Host \
		--context InventoryDbContext \
		--output-dir Persistence/Migrations \
		--namespace Inventory.Infrastructure.Migrations

ef-add-Outbox:
	dotnet ef migrations add $(name) \
		--project src/Modules/Outbox/Outbox \
		--startup-project src/Host/Host \
		--context OutboxDbContext \
		--output-dir Persistence/Migrations \
		--namespace Outbox.Migrations

# Usage: make ef-update-all
# Local development only: creates the database if missing and applies every module's migrations to
# DatabaseOptions.ConnectionString. Shared environments apply the reviewed SQL scripts instead.

ef-update-all:
	dotnet ef database update \
		--project src/Modules/Outbox/Outbox \
		--startup-project src/Host/Host \
		--context OutboxDbContext
	dotnet ef database update \
		--project src/Modules/Notifications/Notifications.Infrastructure \
		--startup-project src/Host/Host \
		--context NotificationsDbContext
	dotnet ef database update \
		--project src/Modules/Products/Products.Infrastructure \
		--startup-project src/Host/Host \
		--context ProductsDbContext
	dotnet ef database update \
		--project src/Modules/Inventory/Inventory.Infrastructure \
		--startup-project src/Host/Host \
		--context InventoryDbContext

# Usage: make ef-script-Products
# Generates an idempotent SQL script committed under migrations/{Module}/

ef-script-Notifications:
	@mkdir -p migrations/Notifications
	@output_name=$$(echo "$(to)" | sed 's/^[0-9_]*//'); \
	dotnet ef migrations script $(or $(from),0) $(to) \
		--project src/Modules/Notifications/Notifications.Infrastructure \
		--startup-project src/Host/Host \
		--context NotificationsDbContext \
		--idempotent \
		--output "migrations/Notifications/$$output_name.sql"
	@echo "Script written to migrations/Notifications/"

ef-script-Products:
	@mkdir -p migrations/Products
	@output_name=$$(echo "$(to)" | sed 's/^[0-9_]*//'); \
	dotnet ef migrations script $(or $(from),0) $(to) \
		--project src/Modules/Products/Products.Infrastructure \
		--startup-project src/Host/Host \
		--context ProductsDbContext \
		--idempotent \
		--output "migrations/Products/$$output_name.sql"
	@echo "Script written to migrations/Products/"

ef-script-Inventory:
	@mkdir -p migrations/Inventory
	@output_name=$$(echo "$(to)" | sed 's/^[0-9_]*//'); \
	dotnet ef migrations script $(or $(from),0) $(to) \
		--project src/Modules/Inventory/Inventory.Infrastructure \
		--startup-project src/Host/Host \
		--context InventoryDbContext \
		--idempotent \
		--output "migrations/Inventory/$$output_name.sql"
	@echo "Script written to migrations/Inventory/"

ef-script-Outbox:
	@mkdir -p migrations/Outbox
	@output_name=$$(echo "$(to)" | sed 's/^[0-9_]*//'); \
	dotnet ef migrations script $(or $(from),0) $(to) \
		--project src/Modules/Outbox/Outbox \
		--startup-project src/Host/Host \
		--context OutboxDbContext \
		--idempotent \
		--output "migrations/Outbox/$$output_name.sql"
	@echo "Script written to migrations/Outbox/"

ef-script-all: ef-script-Notifications ef-script-Products ef-script-Inventory ef-script-Outbox
	@echo "All migration scripts generated."

check-migration-drift:
	@bash scripts/check-migration-drift.sh

# Regenerates openapi/openapi.json, the API document of the modules that Configurations/modules.json enables.
# Needs Docker: the test boots the host. SwaggerContractTests compares the committed file with a fresh one.
openapi:
	OPENAPI_UPDATE=1 dotnet test --project src/Host/Host.Tests/Host.Tests.csproj --filter-method "*OpenApiDocument_MatchesTheCommittedFile"

# Regenerates scenarios/: for every act a test marks with Act(), what its entry point changed, raised and answered
# (Common.Tests/Scenarios). A project is run with SCENARIOS_UPDATE=1 after its folder under scenarios/ is removed, so
# the scenarios of tests that are gone leave with it. Every test project runs; name one to run only it, for example
# `make scenarios project=Products.Tests`. Needs Docker.
scenarios:
	@for csproj in $$(git ls-files 'src/*Tests.csproj' | grep -E "/$(if $(project),$(project),[^/]+)\.csproj$$"); do \
		name=$$(basename $$csproj .csproj); \
		echo "▶️ Scenarios of $$name"; \
		rm -rf scenarios/$$name; \
		SCENARIOS_UPDATE=1 dotnet test --project $$csproj || exit 1; \
	done

# Writes artifacts/behavior/behavior-cards.json: for every endpoint, message handler and recurring job, what it can
# refuse, write, raise, publish or send, and under which conditions. Fails when a route or recurring job registration
# has no handler the tool can read, when a package in Directory.Packages.props does not say whether it LeavesSystem, and
# when an interface named like a gateway, a class that uses a network type or a type of such a package, or a type that
# builds a marked object is neither behind a mark (Common.Domain.Outbound) nor in the non-effects list
# (tools/BehaviorTracer/non-effects.json, which holds the format). A product lists the types it has judged not to be a
# way out in behavior-non-effects.json at the repository root. CONFIGURATION is the build the tool runs from, so a caller
# that has built the code already passes that build; the cards are read from the sources and are the same for each.
CONFIGURATION ?= Debug
behavior-cards:
	dotnet build src/Host/Host/Host.csproj --configuration $(CONFIGURATION)
	dotnet run --project tools/BehaviorTracer --configuration $(CONFIGURATION) -- src/Host/Host/Host.csproj $(foreach file,$(wildcard behavior-non-effects.json),--non-effects $(file))

# Writes the references the code says about itself under build/knowledge/ (git-ignored, never committed). The generators
# are listed in tools/ReferenceGenerators/ReferenceRun.cs and the arguments in tools/ReferenceGenerators/Options.cs. Fails
# when a setting named like a secret carries neither [SecretSetting] nor [PublicSetting("reason")]. CONFIGURATION is the
# build the compiled host is read from.
reference-docs:
	dotnet build src/Host/Host/Host.csproj --configuration $(CONFIGURATION)
	dotnet run --project tools/ReferenceGenerators --configuration $(CONFIGURATION) -- --host-bin src/Host/Host/bin/$(CONFIGURATION)/net10.0

# The baselines of the scenario audit: the template's own, and a product's beside the Makefile (the way a product lists what
# is no way out). Only a baseline that exists is named, because a baseline is deleted once it is empty.
SCENARIO_AUDIT_BASELINES = $(foreach file,tools/ScenarioAudit/baseline.json scenario-audit-baseline.json,$(wildcard $(file)))
# The effects no request can bring about, each with the check that rules it out, the template's and a product's likewise.
SCENARIO_AUDIT_UNREACHABLE = $(foreach file,tools/ScenarioAudit/unreachable.json scenario-audit-unreachable.json,$(wildcard $(file)))

# Compares the behavior cards (made first) with the committed scenarios and the test sources and writes
# build/knowledge/scenario-audit.json. Fails on a scenario whose test is gone, on an entry point that has no scenario file, on an
# effect a scenario saw and no card lists (the tracer is incomplete) and on an effect of a card that no scenario saw (a test is
# missing or the card is a false alarm), unless a baseline carries it or an unreachable list explains it. A baseline only
# shrinks: `make scenario-audit shrink=1` removes the lines whose gap is closed. The per module counts it prints are how far
# the recording of the entry points is.
scenario-audit: behavior-cards
	dotnet run --project tools/ScenarioAudit --configuration $(CONFIGURATION) -- $(foreach file,$(SCENARIO_AUDIT_BASELINES),--baseline $(file)) $(foreach file,$(SCENARIO_AUDIT_UNREACHABLE),--unreachable $(file)) $(if $(shrink),--shrink)

# Writes a new baseline of the gaps that the existing baselines do not carry, once, for a repository that has modules of its own:
# `make scenario-audit-seed file=scenario-audit-baseline.json`. A file that exists is never overwritten.
scenario-audit-seed: behavior-cards
	@test -n "$(file)" || { echo "usage: make scenario-audit-seed file=<new baseline>"; exit 2; }
	dotnet run --project tools/ScenarioAudit --configuration $(CONFIGURATION) -- $(foreach existing,$(SCENARIO_AUDIT_BASELINES),--baseline $(existing)) $(foreach existing,$(SCENARIO_AUDIT_UNREACHABLE),--unreachable $(existing)) --seed $(file)

# ── Performance / Load Testing ───────────────────────────────────────────────
# Requires: docker network create local_shared_network  (once, if not already present)

perf:
	@echo "Starting full stack + k6 load test (50 VUs, ~7 min)..."
	docker compose -f docker-compose.yml -f docker-compose.perf.yml up --build --abort-on-container-exit k6

perf-smoke:
	@echo "Running smoke test (1 VU, 30 s) against buyer scenario..."
	docker compose -f docker-compose.yml up -d
	docker run --rm -i \
		--network local_shared_network \
		-v $$(pwd)/k6:/scripts \
		-e BASE_URL=http://mm.host:5001 \
		grafana/k6:latest run --vus 1 --duration 30s /scripts/scenarios/buyer.js

perf-down:
	docker compose -f docker-compose.yml -f docker-compose.perf.yml down

# ── Rider workflow (infra already running via Rider's Docker integration) ──────
# Rider owns postgres/rabbitmq/redis/aspire-dashboard: do NOT touch them.
# These targets build only mm.host and run k6 against the existing infra.
# Before running: stop any natively-running app in Rider (free port 5001).

perf-rider:
	@echo "Starting mm.host + k6 (Rider infra already running)..."
	@docker rm -f mm.host 2>/dev/null || true
	docker compose -f docker-compose.app.yml -f docker-compose.perf.yml up --build --abort-on-container-exit k6

perf-rider-smoke:
	@echo "Smoke test (1 VU, 30 s): starting mm.host then running buyer scenario..."
	docker compose -f docker-compose.app.yml up --build -d
	docker run --rm -i \
		--network local_shared_network \
		-v $$(pwd)/k6:/scripts \
		-e BASE_URL=http://mm.host:5001 \
		grafana/k6:latest run --vus 1 --duration 30s /scripts/scenarios/buyer.js

perf-rider-down:
	docker compose -f docker-compose.app.yml -f docker-compose.perf.yml down
