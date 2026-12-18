---
paths:
  - "src/**/*.Tests/**"
---

## 8. Testing

- Never mock MassTransit or the database: Postgres runs in Testcontainers, NSubstitute stands in for external APIs only.
- Never put two `IClassFixture<T>` classes that boot a host into one assembly: they start in parallel and corrupt the Serilog and OpenTelemetry statics. The default is `[Collection("IntegrationTestCollection")]` with `BaseIntegrationTest`.
- Never call `Factory.CreateClient()` in the constructor of a collection test. With `IClassFixture<T>` it belongs there.
- Never wait out a production interval or timeout: set the option to 0 on a private copy.
- Never compare a timestamp from the database exactly: Postgres keeps microseconds.
- Never repeat in an endpoint test what the aggregate's unit test already proves, except where the scenarios need it: every branch with its own outcome (each refusal, event, row write and outbound call a behaviour card lists) has a test through the entry point, see Scenarios. Beyond that, status, authorization, validation and the outbox row are enough.
- Never write an end-to-end test for a queue consumer: use `ConsumerHarness.DeliverAsync`, and `ForgetAsync` to prove idempotency.
- Never trust a slice test about scopes: it lets every caller through. A route whose scope separates administration from the owner gets a row in a route-scope test.
- `AddInMemoryCollection` reaches `IOptions<T>` only. A value read at registration time goes through `builder.UseSetting(...)`.
- A failure that appears only in CI is not found locally: put the real state (`pg_stat_activity`, `pg_blocking_pids`, the options in effect) into the exception message and read the CI log.

### Scenarios

A test about one entry point (a request, a delivery to a consumer, a request handler call, a sweep run or a hub method) marks it with `using (Act()) { ... }`, with the arranging steps outside. It fails until its scenario is committed (`make scenarios`, `project=<Test project>` for one).

- A request to an endpoint and a hub method announce themselves. The other entry points do not, so the harness names them through `ScenarioActs`: `RequestHandlerAsync` and `SweepAsync` make the call and name it in one step, `Consumer` only names the consumer that the harness then calls. An act that reaches no entry point fails.
- A hub is driven with `HubClient`, a real SignalR client: connecting and disconnecting are each an act of their own, so arrange the other one outside the act, and dispose the client after its act.
- A request through `IInterModuleRequestClient` can be an act: the handler that answers it is the entry point. A request that code sends inside another entry point is no entry point: it is written into that entry's record as `requests`.
- Never put two requests into one act, and never act twice on the same entry point in one test.
- An act needs the host of `Factory` itself, not one from `WithWebHostBuilder`, and a handler built by hand cannot be an act.
- The container wraps every interface on an effect path list: take your own fake out with `ScenarioActs.Unwrap(...)` before you cast it or use NSubstitute on it. A keyed service is not wrapped.
- Never put random data or a read of the system clock into the tests of a module (`src/Modules/*/*.Tests`): a committed scenario is compared on every run, so a test does the same each time. `Common.Tests` and `Host.Tests` are out of this rule. Take an identifier from `TestIds`, a name, text, email or phone number from `TestData`, a time from the clock of the host (`HostNow` of `BaseIntegrationTest`, `TestClock.HostNow(services)`) or from `TestClock.Start` for a service built by hand that touches no database, and write the value a test checks as a literal. `ModuleTestDeterminismTests` lists every place that breaks this.
- Never call `TestIds.Next()` or `TestData` from code that runs inside the host (a stand-in for another module): the test is not known there. Name the identifier by what the request carries with `TestIds.Named`.
- Never add an entry point without a scenario record, and never leave an effect of a behaviour card that no record shows: `make scenario-audit` fails on both and on a record whose test is gone or no longer acts. The gaps that existed when the audit began are in `tools/ScenarioAudit/baseline.json` (a fork adds `scenario-audit-baseline.json`), which only shrinks: `make scenario-audit shrink=1` removes the lines that are closed.
- Never list an effect in `tools/ScenarioAudit/unreachable.json` (a fork adds `scenario-audit-unreachable.json`) that a test could bring about, a race or a failing dependency included. The list is for what no request or delivery reaches, and its reason names the check that rules it out.
