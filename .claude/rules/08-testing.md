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
- Never repeat in an endpoint test what the aggregate's unit test already proves: status, authorization, validation and the outbox row are enough.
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
