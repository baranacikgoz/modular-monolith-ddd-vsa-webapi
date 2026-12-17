---
description: Check the codebase, or the changes of the branch, against the prohibitions that no test enforces.
argument-hint: "[path or module]"
allowed-tools: Read, Bash, Glob, Grep
---

The yardstick is `.claude/rules/`. What `Common.Tests/Architecture`, `Host.Tests` and the module architecture tests already decide is not repeated here: run those for it.

Look for what only a reader can judge:

- **General code that learned about one caller** (§14): a parameter, flag, enum case, null check or type check in `src/Common` or in a class that serves many callers, needed by one module, capability or customer type. Name the type it should have been: decorator, strategy, a type per state, event handler, policy object.
- A policy that a triggering module decides for another module, or a check that every caller has to remember (§14).
- A persisted fact that another module owns, outside a `ProjectionEntity` (§14).
- `IInterModuleRequestClient` in an event consumer or a domain event handler, and a pager request on a request path (§6, §14).
- Work that grows with the caller's data inside a request, and a runner without an atomic claim or without `ChangeTracker.Clear()` (§12).
- A hand-written `UPDATE`, `INSERT` or lock outside the named single writers, and raw SQL without a tag (§4).
- A lost race on a unique index that reaches the caller as an exception (§4).
- A secret compared with or decrypted from a global option instead of the record it belongs to, and a secret in a log or an exception message (§1, §5).
- Personal data in a domain event or an endpoint under a name that the coverage tests do not recognise (§5, §6).
- An anonymous endpoint that writes or costs money without a rate limit, and an outbound call to a caller-supplied address without both guards (§5).
- A literal timeout, limit, interval or cron (§9).

Report each finding with `file:line`, what breaks because of it, and the structure that would remove it. On a branch, separate what the branch adds (`git diff main...HEAD`) from what was there before. Change nothing.
