## 14. Architecture decisions

The target is the design that is easiest to extend and maintain, and that stays cheap to read and write when tables hold a lot of data. This section binds proposals and plans as much as code.

### Approval gate

Before writing code, ask the user and get the technique approved when a change needs any of:

- a new table, persisted column or projection;
- a new or changed cross-module contract (`IntegrationEvent`, `InterModuleRequest`);
- deciding which module owns a fact or a capability;
- a new background job, sweep or queue;
- a new infrastructure dependency.

The question names the owner of each fact, the flow from trigger to effect, the growth (below), the options that respect this section and the recommended one with its reason. A technique other than the approved one needs a new approval. A new type (decorator, strategy, policy object) needs none.

### General code stays general

- Code that serves many callers never learns about one of them: no parameter, flag, enum case, null check or type check for a single module, capability or customer type.
- What varies gets its own type. Decorators in this repository: `ThrottledSmsGateway`, `ThrottledEmailGateway`, `CachedCaptchaService`.

### One owner per fact

- Only the owner module stores a fact as the truth.
- No other module adds that fact to its own aggregate or table. A module that needs it keeps its own projection (§4) holding only the facts its readers need.

### One place decides

- The module whose job a capability is decides, in one place, whether it runs.
- The triggering module publishes what happened. It never filters, skips or pre-checks on behalf of the other module. Its own domain decides what happened and when, not whether another module's capability acts.
- The check sits inside the capability (for example a decorator over the sender), so a new caller or consumer cannot skip it. A check each caller has to remember breaks this rule.

### Cross-module calls

- An integration event consumer or a domain event handler never calls another module synchronously. Data comes in the event or from the module's own projection, and a side effect in another module is an integration event. A domain event handler also runs inside the save transaction (§1).
- A request path reads a projection, never the source module. Documented exceptions: actor names (§1, bulk user lookup) and the bounded cross-module search (§6).
- `IInterModuleRequestClient` on a request path is only for calls that cannot proceed without the answer and are meaningless when the source module is down.
- A projection reconciliation job (§6) keeps paging the source module.

### Growth

For every new table the plan states what makes it grow, which index serves which read, how many rows a write touches, and how old rows are removed or why they stay.

### No shortcuts

Less effort or fewer files never justifies breaking this section. A rule that looks wrong for a case is raised as its own question before any code.
