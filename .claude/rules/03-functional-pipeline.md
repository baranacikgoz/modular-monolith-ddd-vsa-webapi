---
paths:
  - "src/Modules/**"
  - "src/Common/Common.Endpoints/**"
---

## 3. Functional pipeline

Never branch on `if (result.IsFailure)`, in an aggregate and a consumer as little as in an endpoint: chain with `Bind`, `Tap`, `TapWhen`, `Map`, `Combine`, do in `TapFailure` what a failure leaves to do (a compensation, a log line), and fold with `Match`, also for one row of a batch whose failure must not stop the others. One exception, explained in the endpoint's own doc and listed in `SourceRuleTests`: one save before an external call with another after it.
