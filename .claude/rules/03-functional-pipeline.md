---
paths:
  - "src/Modules/*/*.Endpoints/**"
  - "src/Modules/*/*.Application/**"
  - "src/Common/Common.Endpoints/**"
---

## 3. Functional pipeline

Never branch on `if (result.IsFailure)`: chain with `Bind`, `Tap`, `TapWhen`, `Map`, `Combine`, and fold with `Match`, also for one row of a batch whose failure must not stop the others. Two exceptions, each explained in the endpoint's own doc: a compensation after a failed external call, and one save before an external call with another after it.
