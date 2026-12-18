# Full-Text Search

This document holds the *why* of the search feature: the problem, the decisions, what each one costs and what it deliberately does not do. How it works is in the code and its tests: the migration `Products.Infrastructure/Persistence/Migrations/20260619154555_MultilingualSearch.cs` (extension, accent-folding configs, wrapper function, generated column, index), `ApplySearchLanguageInterceptor`, `FullTextSearchOptions` with `Configurations/fullTextSearch.json`, the `*/Search/Endpoint.cs` read endpoints, and `Products.Tests/Endpoints/Products/MultilingualSearchTests.cs` with `MultilingualSearchDemo.cs` as a runnable worked example.

---

## The problem

A naive `to_tsvector('english', ...)` generated column (the starting point this design replaces) has three defects for this project:

1. **One language, baked in.** The config is frozen into the column DDL. Turkish content stemmed by English rules is stemmed wrong, and Turkish stopwords are not removed. The project's content is genuinely multilingual per row.
2. **No accent handling.** Turkish users routinely type ASCII (`cetin`, `sukru`). English-config search never folds `ç→c` or `ş→s`, so ASCII queries miss accented data.
3. **No relevance.** Results were ordered by `CreatedOn`, so a "search" returned newest-matching, not best-matching.

The hard constraint that shapes everything below: **in PostgreSQL full-text search, the index decides the language, not the query.** A `tsvector` stores already-stemmed lexemes. A query's `tsquery` must be produced by a config compatible with how the rows were indexed, or the lexemes will not align. You cannot fix multilingual search by only parameterizing the query: the *index* has to be language-aware too.

---

## Key decisions

### 1. Per-row authored language, not a fixed column language

**Decision:** Each searchable table that contains prose carries a `Language` column holding the PostgreSQL text-search config name (for example `turkish_unaccent`), and the search vector builds the prose portion with that per-row config.

**Why:** Content is authored once, in one language, by whoever created it. Indexing each row in its own language is the only way stemming and stopword removal are correct for that row. Storing translations of the same row in N languages is a different (much larger) feature and is explicitly out of scope, see [Non-goals](#non-goals).

**Tradeoff:** A row is searchable *as prose* only in the language it was authored in. This is acceptable because a query in language X is composed of language-X words, which would not meaningfully match language-Y prose regardless: the words differ. The genuinely cross-language tokens (brands, models, numbers) are handled by decision 2.

---

### 2. Two-layer vector: a universal layer plus a per-language prose layer

**Decision:** The vector is the concatenation of a universal layer (short, proper-noun-like fields, language-neutral `simple_unaccent` config, weight `A`) and a prose layer (free text, the row's own config, weight `B`).

**Why:** Splitting by *what kind of data the field is*, not by row language, is what makes cross-locale discovery work without making prose search sloppy. A brand like `Nike` indexed with `simple` is matchable by every locale. A description is stemmed per language for the users who actually read that language. The weights give relevance ranking for free: name hits outrank description hits.

**Tradeoff:** Queries must issue two `tsquery`s. This is cheap: both use the same GIN index. A single `tsquery` has one config, so it cannot serve both layers: querying the `simple`-indexed name layer with `english` would stem `running` to `run` and miss the stored `running`. The two OR-ed queries let the universal layer match for everyone while the prose layer is stemmed in the user's language.

---

### 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger)

**Decision:** The vector is a `GENERATED ALWAYS AS (...) STORED` column whose expression calls a SQL wrapper function marked `IMMUTABLE`, which performs the per-row `lang::regconfig` cast.

**Why:** A generated column guarantees the vector is recomputed on every write: the database enforces it, so application code and bulk loads cannot bypass it. The wrapper is necessary because a bare `text::regconfig` cast is only *stable*, and PostgreSQL rejects non-immutable expressions in generated columns.

**Tradeoff:** Declaring the wrapper `IMMUTABLE` is a deliberate convention: it is not *strictly* immutable (renaming or dropping a text-search config would change its result). This is safe because text-search configs are static infrastructure created once in a migration. The alternative (a `BEFORE INSERT/UPDATE` trigger) allows non-immutable functions but adds imperative DB code, can be bypassed by `COPY`, and hides logic from the EF model. We chose the can't-drift guarantee. Npgsql's `IsGeneratedTsVectorColumn` helper is not used because it only emits a single static config and cannot express a per-row language.

**Cost of changing the vector:** a generated `STORED` column is recomputed for every existing row when it is created, which rewrites the table and takes an `ACCESS EXCLUSIVE` lock. Changing the fields or the expression is therefore a maintenance-window operation on a large table, and the migration needs a correct `Down`.

---

### 4. Accent folding via custom `*_unaccent` configs

**Decision:** For every config in use there is an accent-folding variant that runs the `unaccent` dictionary before the stemmer, on both the index side and the query side.

**Why:** Turkish users type ASCII constantly. Folding accents symmetrically on both sides means `cetin` matches `Çetin` and vice versa. Doing it as a named config (rather than wrapping every call in `unaccent(...)`) keeps the index expression and the query expression simple and identical.

**Tradeoff:** Requires the `unaccent` extension and a one-time config setup in a migration.

---

### 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor

**Decision:** Both the write-side language (what to store in `Language`) and the read-side query config come from `CultureInfo.CurrentUICulture`, which the request localization sets per request. The write side is stamped by a `SaveChangesInterceptor` for every added entity that implements `ISearchLocalized`, so the domain never reads ambient culture and its factories take no language argument.

**Why:** This is the same mechanism that already chooses the `.resx` file for `IResxLocalizer`: one source of truth for "what language is this request", consistent across localization and search. A `?lang=` query parameter was explicitly rejected: it lets a client desync search language from UI language and complicates validation. The interceptor keeps the domain pure. The default value on the aggregate's `Language` property is a string literal on purpose, because `Common.Domain` cannot reference `FullTextSearchOptions` (in `Common.Application`) and a dependency must not be added to avoid the literal.

**Tradeoff:** A client wanting results in a non-UI language must change `Accept-Language`. Acceptable and consistent.

**Outside a request.** A queue consumer has no request culture, so a product it creates would be stamped with the process default. The product import records the uploader's culture on the job and its consumer runs each message under it, so products created by an import get the language of the person who uploaded the file.

---

### 6. No language filter on read

**Decision:** Read queries do **not** filter `WHERE Language = currentConfig`. They match against the whole vector with both query layers.

**Why:** Filtering by language would make products authored in another language invisible, wrong for a catalogue whose stores write in more than one language. Because the universal layer is language-neutral and the prose layer naturally only matches same-language words, the dual-query approach gives correct results without a filter. The `Language` column is a **write-side input to the vector**, not a read-side filter.

---

### 7. Cross-module search returns a bounded list of ids

**Decision:** Another module that wants to filter its own list by a product's name or description sends a search request and receives product ids. It does not copy the vector and it does not ask for every match. The answer is cut at `FullTextSearchOptions.MaxMatchResults` and says so with an `IsTruncated` flag.

**Why:** An unbounded list of ids must never cross a module boundary. The handler reads one row more than the cap, so the flag needs no `COUNT(*)`. A truncated answer is not an error: the caller tells the user the match list was cut. The answer is cached for a short time under a key that hashes the term, the resolved prose config and the cap, so a product edit shows up once the entry expires.

---

### 8. Which entities get which layers

**Decision:** Choose layers by the *kind* of data. Entities with prose get both layers and a `Language` column. Entities with no prose (names, brands, SKUs) get no `Language` column and a single `simple_unaccent` query.

**Why:** Names are language-neutral and must never be stemmed. The two-layer, dual-query machinery applies only where free text exists. IAM is outside this design on purpose: it owns no database, and its user search proxies to Keycloak's substring search, which does not stem, fold accents or rank.

---

## What the options control, and what they do not

The culture to config map, the rank weights and `MaxMatchResults` are read at request time, so changing them takes effect on restart with no migration. The column name, the index method, the generated-column expression and the fields that feed the vector live in **migrations**: editing configuration will not re-index an existing database. The database schema is the source of truth for DDL and the options are the source of truth for request-time behavior. Mixing the two up makes a configuration change silently "have no effect".

---

## Gotchas

- **Config mismatch = silent wrong results.** If the index config and query config disagree (one stems, the other does not), matches fail with no error. This is why config names come from one place (`FullTextSearchOptions`) and never from inline literals.
- **`simple` does not stem.** A `simple`-indexed `running` is the lexeme `running`, not `run`. The universal-layer query must therefore also use `simple_unaccent`, which is exactly why the read path issues two queries.
- **A leading-wildcard `ILIKE` bypasses the index.** `ILIKE '%term%'` cannot use the GIN index and forces a sequential scan. Prefer the full-text path for prose and keep `ILIKE` only for exact-substring filters on short fields, which get a trigram or pattern index instead (`.claude/rules/04-persistence.md`).
- **Turkish dotted and dotless `i`.** Lowercasing `İ`/`I` is collation-dependent. With `unaccent` in the chain most cases fold to ASCII `i`, but be aware when debugging exact-case Turkish matches.
- **Do not search a language the database does not ship.** A new culture needs its text-search config to exist in the target Postgres image. If it does not, map that culture to `simple`: it stays accent-safe and does not stem. Existing rows are never re-indexed for a new language, they keep the language they were authored in.

---

## Non-goals

- **Per-row translations / one-row-findable-in-every-language.** Content is authored once in one language. Making the same row searchable as prose in every locale would require storing N translated vectors per row, a separate feature, deliberately not built. Cross-locale discovery is provided only for the language-neutral universal layer (brands, models, names, numbers).
- **Fuzzy / typo-tolerant search** (trigram similarity, `pg_trgm`), not part of this design; could be layered later as an additional index.
- **Ranking by business signals** (popularity, recency boosting beyond the `CreatedOn` fallback), out of scope.
