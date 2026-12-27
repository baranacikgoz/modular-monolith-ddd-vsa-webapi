---
paths:
  - "src/Modules/*/*.Infrastructure/**"
  - "src/Modules/*/*.Endpoints/**"
  - "src/Modules/*/*.Domain/**"
  - "src/Modules/*/*.Application/**"
  - "src/Common/Common.Infrastructure/Persistence/**"
  - "src/Common/Common.Application/Persistence/**"
  - "src/Common/Common.Domain/**"
---

## 4. Persistence

### Reads

- Never track a read: `AsNoTracking`, projected in `.Select`.
- Never `Find` or `FirstOrDefault` for a lookup by id: `.TagWithCallSite().SingleAsResultAsync(...)`. `FindAsync` is right only where rows added earlier in the same unsaved batch must be seen (projection upserts and reconciliation jobs). A `FirstOrDefaultAsync` that is not a lookup by id says so in a comment.
- Never leave a query untagged, raw SQL included: `pg_stat_activity` cannot name its caller. The tag is `TagWithCallSite()`, never `TagWith`: EF Core compiles a query again for every new text of its tag. A statement of `ExecuteSql` starts with the comment `-- Class.Method` (`SourceRuleTests`). A test whose act runs an untagged query fails (`ScenarioQueryTagInterceptor`).
- Never write an outer join as `GroupJoin` plus `SelectMany`: `LeftJoin` and `RightJoin` are native.
- Never search prose with a bare `ILIKE '%term%'`: `docs/full-text-search.md`. Short codes and names get `HasTrigramIndex` or `HasPatternIndex` and are queried through `LikePattern`.
- Never page a joined projection by a key that is not unique: `PaginateKeyedAsync` takes a sort key and a tiebreaker.
- Never compare a strongly-typed id through `.Value` in a query: it throws at run time.

### Writes

- Never change an aggregate past its method. Two exceptions:
  - a contended counter, changed by a single conditional `UPDATE ... RETURNING` whose condition carries the invariant, after which the aggregate records the result and raises the event;
  - the stored form of a value the aggregate holds in clear, when only its encryption key changes: a single `UPDATE` that takes a row only while it still holds the text that was read. The aggregate did not change, so no event is raised. A value the aggregate itself holds encrypted is not this case and goes through a method.
- Never hand an aggregate method the id of its own child: the caller resolves the child from the loaded aggregate.
- Never give a child entity a public mutator: the root holds the rule that spans its children, such as a status gate.
- Never raise an event when nothing changed: a job that touches every row would write an audit row for each.
- Never let a lost race on a unique index or foreign key reach the caller as an exception: `SaveChangesDetectingUniqueViolationAsync` or `SaveChangesDetectingConflictAsync`. The index is the safe part, the check before it is only for the common case.
- Never rely on a retry for a contended aggregate in a consumer: lock the row with `SELECT ... FOR UPDATE` in the consumer's transaction.
- Never update or delete a ledger row. A correction is a new row, ordered by the aggregate's own counter and not by time.
- Never put a list that a query filters or joins on into jsonb.

### Status that an outside system also reports

- Never spell a provider's word outside its one map, or a transition outside its one table.
- Never fail a delivery on an unknown word: record it and turn the aggregate read-only. Only a person leaves that state.
- Never apply an older delivery over a newer one: order by the provider's own time.
- Never answer a conflict for a fact that already happened at the third party: read the row again and apply the command once more.
