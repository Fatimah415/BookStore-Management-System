# BookStore Review and Refactoring Notes

Date: 2026-07-31

## Project overview

The repository contains:

- `BookStore.Api`: ASP.NET Core 10 Web API using EF Core and SQLite.
- `BookStore.Frontend`: React 19 and Vite single-page application.
- `BookStore.Api.Tests`: xUnit characterization tests added during this assessment.

The application provides CRUD operations for one `Book` resource:

```text
React UI -> booksApi/fetch -> BooksController -> AppDbContext -> SQLite
```

There is intentionally no service or repository layer. For this small
assessment, EF Core's `DbContext` remains the persistence boundary.

## Issues identified

### A. Refactored

| Issue | Severity | Original location | Why it mattered | Action |
|---|---|---|---|---|
| EF entity used as API request model | High | `BooksController.CreateBook` and `UpdateBook` | Coupled the public API to persistence and exposed `Id` for binding/overposting | Added create/update request DTOs with only permitted fields |
| Detached entity marked fully modified | High | `BooksController.UpdateBook` | Trusted every mapped client property and made missing-record behavior exception-driven | Load by route ID, update the tracked entity, and explicitly assign four allowed fields |
| Exact duplicate frontend files | Medium | `src/api.js`, `src/api/api.js`, `src/BookForm.jsx`, `src/components/BookForm.jsx` | Created competing sources of truth and made it easy to edit dead code | Verified hashes/imports and deleted only the unused root copies |
| Tracking on read-only GET queries | Low | `BooksController.GetBooks` and `GetBook` | Created unnecessary EF tracking state for entities that are only serialized | Added `AsNoTracking`; changed GET-by-ID to a no-tracking predicate query |
| No request-cancellation propagation | Low-Medium | All async controller database operations | Database work could continue after an HTTP request was abandoned | Accepted `CancellationToken` and passed it to EF async methods |
| No automated regression suite | High | No test project existed | Refactoring had no executable safety net | Added 13 SQLite-backed xUnit characterization tests |

### B. Identified but intentionally deferred

| Issue | Severity | Original location | Why it mattered | Reason deferred |
|---|---|---|---|---|
| Validation rules duplicated between API and UI | Medium | `Book.cs` and `BookForm.jsx` | Rules can drift; the UI price check does not express the API maximum | Outside selected scope; centralization/generation needs separate design |
| ASCII-only author and genre expressions | Medium | `Book.Author` and `Book.Genre` | Rejects legitimate Unicode names and categories | Changing accepted input is a product decision, not behavior-preserving refactoring |
| Price stored as SQLite `TEXT` | Medium | `AppDbContext.OnModelCreating` | Numeric sorting/filtering may use unsuitable text semantics | Requires a data-storage decision and migration; too risky for this assessment |
| Direct controller-to-DbContext coupling | Medium | `BooksController` | Future business rules could make the controller harder to test and maintain | Current CRUD scope is small; a service or generic repository would add unnecessary architecture now |
| Synchronous automatic startup migration | Medium | `Program.cs` | Startup failures have limited context and multi-instance deployment can be risky | Deployment-policy change was outside scope |
| Hard-coded development origins/URLs | Medium | `Program.cs` and frontend API module | Reduces deployment flexibility | Configuration work was outside the selected refactorings |
| Unauthenticated HTTP CRUD API | High if deployed | API pipeline and controller | Any reachable caller can mutate data | The application is a local prototype; authentication is a separate feature |
| Large multi-responsibility React component | Low-Medium | `App.jsx` | UI state, data loading, notifications, table, and modal are combined | Frontend restructuring would require broader UI tests and was not selected |
| Vulnerable transitive SQLite native package warning | High advisory | `SQLitePCLRaw.lib.e_sqlite3` 2.1.11 | Build reports NU1903 | Explicitly retained as a baseline warning; package changes were prohibited |

Whitespace-only input is **not** listed as a bug. A characterization test proved
that the existing `[Required]` attributes already reject it.

## Selected refactorings and before/after evidence

### 1. Baseline safety tests

- **Problem:** No automated tests protected current CRUD and validation behavior.
- **Before:** No test project or test SDK references.
- **After:** `BookStore.Api.Tests` uses xUnit and an open SQLite in-memory connection, including relational behavior and seed data.
- **Principle:** Safe change, regression prevention, characterization testing.
- **Why better:** Refactoring decisions are checked against executable current behavior.
- **Evidence:** The original baseline reached 12/12 passing tests before production edits.

### 2. Request DTO boundary

- **Problem:** POST and PUT accepted the EF `Book` entity directly.
- **Before:**

```csharp
CreateBook([FromBody] Book book)
UpdateBook(int id, [FromBody] Book book)
```

- **After:**

```csharp
CreateBook([FromBody] CreateBookRequest request, ...)
UpdateBook(int id, [FromBody] UpdateBookRequest request, ...)
```

The DTOs expose only `Title`, `Author`, `Genre`, and `Price`, with the existing
validation attributes preserved.

- **Principle:** Separation of concerns, least privilege, explicit contracts.
- **Why better:** Persistence-only properties, including `Id`, are not client-controlled.
- **Evidence:** Create security test sends an attempted `Id = 999` and confirms the database generates a different ID.

### 3. Safe tracked update

- **Problem:** A disconnected request entity was attached as fully modified.
- **Before:**

```csharp
_context.Entry(book).State = EntityState.Modified;
```

- **After:**

```csharp
var book = await _context.Books.FindAsync(new object[] { id }, cancellationToken);

book.Title = request.Title;
book.Author = request.Author;
book.Genre = request.Genre;
book.Price = request.Price;
```

- **Principle:** Explicit mapping, controlled mutation, secure-by-default input handling.
- **Why better:** The route ID is authoritative and only allowed fields are updated.
- **Evidence:** The replacement security test attempts a conflicting body ID, confirms route record 1 changes, its ID stays 1, and record 2 remains untouched.

### 4. Duplicate frontend cleanup

- **Problem:** Two byte-identical copies existed for both the API module and book form.
- **Before:**

```text
src/api.js
src/api/api.js
src/BookForm.jsx
src/components/BookForm.jsx
```

- **After:**

```text
src/api/api.js
src/components/BookForm.jsx
```

- **Principle:** DRY, single source of truth.
- **Why better:** Maintainers cannot accidentally edit an unused duplicate.
- **Evidence:** Repository-wide import search found only the nested paths; hashes were identical; lint and production build passed after deletion.

### 5. No-tracking GET queries

- **Problem:** Read-only GET results were added to EF Core's change tracker.
- **Before:**

```csharp
await _context.Books.ToListAsync();
await _context.Books.FindAsync(id);
```

- **After:**

```csharp
await _context.Books.AsNoTracking().ToListAsync(cancellationToken);

await _context.Books
    .AsNoTracking()
    .SingleOrDefaultAsync(book => book.Id == id, cancellationToken);
```

- **Principle:** Intent-revealing code and efficient resource use.
- **Why better:** GET entities are serialized but never modified, so snapshots and tracking state are unnecessary.
- **Evidence:** GET characterization tests and the complete suite remain green.

`AsNoTracking` was not applied to update or delete lookups because those
entities must remain tracked for modification/removal.

### 6. Request cancellation

- **Problem:** EF operations did not receive the HTTP request cancellation token.
- **Before:**

```csharp
await _context.SaveChangesAsync();
await _context.Books.AnyAsync(book => book.Id == id);
```

- **After:**

```csharp
await _context.SaveChangesAsync(cancellationToken);
await _context.Books.AnyAsync(book => book.Id == id, cancellationToken);
```

All five controller actions accept a cancellation token, and the correct
`FindAsync(object[] keyValues, CancellationToken)` overload is used for tracked
update/delete lookups.

- **Principle:** Cooperative cancellation and responsible resource handling.
- **Why better:** Work can stop when the requesting client disconnects or cancels.
- **Evidence:** Build and all behavior-focused tests pass; routes and response annotations are unchanged.

## Testing strategy and evidence

Tests were written before production changes to establish a behavioral
baseline and distinguish regression from intentional contract change. SQLite
in-memory was used instead of EF's non-relational InMemory provider so queries,
updates, deletes, and concurrency behavior run through SQLite.

Coverage includes:

- GET all, GET existing, and GET missing.
- Valid create, generated ID, persistence, required fields, price boundaries, and whitespace rejection.
- Successful update, missing update, route-controlled update, and ID protection.
- Successful delete and missing delete.

The original mismatch test expected a 400 when route ID and body entity ID
differed. Once update DTOs intentionally removed body `Id`, that contract no
longer existed. The test was not silently deleted: it was replaced with a
stronger security test proving the route chooses the record and client JSON
cannot change entity identity. A separate create test proves client JSON cannot
control the database-generated ID.

Final result:

```text
Total:   13
Passed:  13
Failed:   0
Skipped:  0
```

## AI review validation lesson

The initial AI review incorrectly predicted that whitespace-only values were
accepted. The first characterization test encoded that assumption and failed.
Investigation showed that the existing `[Required]` validation already rejects
whitespace-only `Title`, `Author`, and `Genre` values.

The test was corrected to document the observed behavior; production code was
not changed. This is evidence that AI review findings are hypotheses until
verified against code execution, framework behavior, and tests.

## Final verification

```text
Backend build:        succeeded (0 errors)
Backend tests:        13 passed, 0 failed, 0 skipped
Frontend lint:        passed
Frontend Vite build:  passed (19 modules transformed)
```

Remaining warning:

```text
NU1903: SQLitePCLRaw.lib.e_sqlite3 2.1.11 has a known high-severity vulnerability.
```

The package was intentionally not updated.

Final diff audit confirmed:

- HTTP routes and response-status annotations match the baseline.
- `Book` validation attributes are unchanged; DTO attributes preserve them.
- `App.jsx` and both retained frontend implementations are unchanged.
- No service or repository layer was added.
- No package, lockfile, migration, database model, or startup changes occurred.

## File summary

Added:

- `AI-Prompts.md`
- `REFACTORING-NOTES.md`
- `BookStore.Api/Dtos/CreateBookRequest.cs`
- `BookStore.Api/Dtos/UpdateBookRequest.cs`
- `BookStore.Api.Tests/BookStore.Api.Tests.csproj`
- `BookStore.Api.Tests/BooksControllerTests.cs`
- `BookStore.Api.Tests/BookValidationTests.cs`
- `BookStore.Api.Tests/SqliteTestDatabase.cs`

Modified:

- `BookStore.Api/Controllers/BooksController.cs`

Deleted:

- `BookStore.Frontend/src/api.js`
- `BookStore.Frontend/src/BookForm.jsx`

No commit was created.
