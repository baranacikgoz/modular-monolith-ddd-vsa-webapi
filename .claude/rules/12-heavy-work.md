---
paths:
  - "src/Modules/**"
  - "src/Common/Common.Application/Jobs/**"
---

## 12. Heavy work

Work whose cost grows with the caller's data never runs inside the request. The endpoint stores the input, saves a job row and one queue message together and answers 202, and the client polls. `ProductImportJob*` shows the shape, `StockBulkAdjustJob*` adds the sweep for stuck jobs.

- Never use the database as the queue, and never do the work in a Hangfire job: a sweep only publishes.
- Never accept the same click twice: `ClientRequestId` with a unique index, and a partial unique index on the active statuses.
- Never give a consumer a prefetch count that differs from its concurrency: a waiting message sits unacknowledged and trips the broker's `consumer_timeout`. `SetConcurrency` sets both.
- Never let one message run towards `consumer_timeout`: store the cursor on the job row, requeue and collect the same event again.
- Never let a failed row or unit of work throw: the bus would retry the whole job. The row's reason is stored as a key, never as a sentence.
- Never load everything of a user: hard caps from options, batches with `ChangeTracker.Clear()`, keyset pages.
- Never treat "not seen" as "gone" in a run that stopped early.
- Never requeue a stuck job without the `startedBefore` lease: a consumer may have claimed it again. The running lease stays shorter than `JobHousekeepingOptions.StaleAfterMinutes`.
