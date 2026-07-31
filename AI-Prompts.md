# AI Prompt Record

Date: 2026-07-31

These are concise records of the actual prompts used during the assessment. Repeated reporting instructions are shortened, but the requested work, constraints, and stopping points are preserved.

## 1. Initial review

```text
Act as a Senior .NET Code Reviewer and Clean Code Engineer.

First inspect the existing BookStore Management System and understand how it
works. Do not modify any files.

Explain the application's behavior, backend folders and classes, request flow,
where business/data-access logic lives, whether tests exist, and whether the
API builds.

Review the actual code for correctness, duplication, magic values, naming,
coupling, SOLID and separation-of-concerns problems, async usage, null risks,
validation, error handling, resource management, security, complexity, and
C# conventions. Identify at least five real issues with exact locations,
severity, explanation, recommendation, and change risk.

Prioritize meaningful refactorings that fit a three-hour assessment and propose
tests that protect current behavior.

The API currently builds with an NU1903 warning for
SQLitePCLRaw.lib.e_sqlite3 2.1.11. Record the warning but do not update it.
Stop after the review.
```

## 2. Baseline characterization tests

```text
Before making any production-code refactoring, create the safety and
characterization tests.

Create an xUnit project referencing BookStore.Api. Use SQLite in-memory where
appropriate so relational EF Core behavior is exercised.

Cover GET-all, GET existing/missing, valid create and persistence, required
validation, price boundaries, update ID mismatch, successful/missing update,
successful/missing delete, and current whitespace-only validation behavior.

If a test fails, do not modify production code to make it pass; investigate
whether the test assumed the wrong current behavior.

Run dotnet build and dotnet test. Report files, totals, characterization tests,
and Git evidence. Do not begin production refactoring.
```

## 3. DTO and safe-update refactor

```text
Address only these related issues:
1. EF Core Book entities are used directly as API request models.
2. UpdateBook attaches an untrusted disconnected Book as fully modified.

Introduce CreateBookRequest and UpdateBookRequest containing only Title,
Author, Genre, and Price. Do not accept Id in either request. Preserve the
existing validation rules.

CreateBook must map explicitly to a new Book and preserve 201 Created behavior.
UpdateBook must use the route ID, load the existing tracked Book, return 404
when absent, explicitly assign only allowed fields, save, and preserve 204.

Replace the obsolete route/body-ID mismatch test with a security test proving
the route controls the updated record and the client cannot change Id. Add a
create test proving the client cannot control the generated database Id.

Do not add a generic repository or service layer, update packages, modify the
frontend, or refactor unrelated code.
```

## 4. Duplicate frontend cleanup

```text
Address only the duplicate frontend source-file issue.

Before deleting anything, search the entire repository for references to:
- src/api.js
- src/api/api.js
- src/BookForm.jsx
- src/components/BookForm.jsx

Confirm which files are imported and whether each pair is identical. If the
root copies are unused, delete only src/api.js and src/BookForm.jsx. Keep the
nested api/api.js and components/BookForm.jsx files unchanged.

Run frontend lint and production build, repeat the import search, and rerun the
backend test suite. Do not modify backend behavior, App.jsx, validation,
packages, or frontend structure.
```

Dependency-installation follow-up:

```text
Approved. Run npm.cmd ci using the existing package-lock.json without changing
package versions or modifying the lockfile. Then run npm.cmd run lint and
npm.cmd run build. Report results and Git evidence.
```

## 5. Read-only queries and cancellation

```text
Perform only the low-risk read-only EF query optimization and request
cancellation refactor.

Inspect which queries are truly read-only, where AsNoTracking is safe, which
actions perform async database I/O, where CancellationToken can be passed, and
which update/delete operations must remain tracked.

Add AsNoTracking to appropriate GET queries. Accept CancellationToken in
controller actions and pass it to EF Core ToListAsync, SingleOrDefaultAsync,
FindAsync, SaveChangesAsync, and AnyAsync calls as applicable.

Preserve routes, validation, response bodies, status codes, and all existing
behavior. Do not add services/repositories, update packages, or modify the
frontend. Run tests and build, then stop.
```

## 6. Final verification and submission evidence

```text
Do not make any more production changes.

Run the backend build, full backend tests, frontend lint, and frontend
production build. Review the final diff for unintended route, status,
validation, frontend, architecture, package, or migration changes.

Prepare an issue list distinguishing refactored and deferred findings; do not
include whitespace-only validation as a confirmed bug. Provide before/after
evidence for every completed refactoring, testing evidence, and the learning
that the initial AI whitespace prediction was disproved by a characterization
test.

Show Git status, diff statistics, and added/modified/deleted files, including
untracked DTO and test files. Create AI-Prompts.md and REFACTORING-NOTES.md.
Do not commit.
```
