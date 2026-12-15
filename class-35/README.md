# Class-35: Unit Testing — Todo API with xUnit & Moq

Built late on Nov 13 and finished just after midnight on Nov 14: first a complete Todo API (`DemoProject`), then — the actual topic of this class — its first **unit tests** (`UnitTest`), written against a **Moq**-mocked repository so the service layer is verified with no database at all.

## Concepts covered

| Concept | Meaning | Where |
| --- | --- | --- |
| **System under test** | `TodoService` depends only on `ITodoRepository` via constructor injection — swap the EF repository for a mock and the service logic can be tested in isolation. | `DemoProject/Services/TodoService.cs:11` |
| **Arrange / Act / Assert** | Setup a `Mock<ITodoRepository>`, `Setup(repo => repo.CreateAsync(It.IsAny<Todo>())).ReturnsAsync(todo)`, call the service, assert on the mapped `TodoResponse`. | `UnitTest/Services/TodoServiceTests.cs:21` |
| **[Fact]** | Single-case test: `CreateAsync` returns a todo with the expected Id/Title/DueDate. | `TodoServiceTests.cs:22` |
| **[Theory] + [InlineData]** | The same not-found assertion repeated for 5 different Guid inputs without duplicating test code. | `TodoServiceTests.cs:59` |
| **Exception testing** | Mock returns `null` for `GetByIdAsync`; assert `ThrowsAsync<KeyNotFoundException>` *and* the exact message `Todo with id {id} not found` (the service throws it in `GetByIdAsync`/`UpdateAsync`/… and the controller maps it to 404). | `TodoServiceTests.cs:65`, `TodoService.cs:33` |
| **Test project wiring** | xUnit 2.9.3 + Microsoft.NET.Test.Sdk + coverlet, Moq 4.21.0, and a `ProjectReference` to `DemoProject` — `dotnet test` discovers and runs everything. | `UnitTest/UnitTest.csproj` |

**Test-quality notes (discussion points from the session):** the create test's mock returns a *canned* `Todo`, so it verifies mapping/exceptions more than persistence behaviour (a stricter test would `Verify` the repository call and capture the argument with a callback); the theory asserts via `exception.Result.Message` (blocking on the assertion task) rather than awaiting it; and only the create + not-found paths are covered so far — update/toggle/delete/filter/archive paths are the natural next tests. `TodoService.CreateAsync` also retains commented sample-code blocks from the live-coding process.

## The DemoProject API (system under test)

| Piece | What it does |
| --- | --- |
| `Models/Todo` + `Priority` enum (Low/Medium/High) | Todo entity with archive fields (`IsArchived`/`ArchivedAt`). |
| `Data/AppDbContext` + `inititalMigration` | EF Core + Npgsql (`DefaultConnection` in `appsettings.Development.json`). |
| `Repositories/TodoRepository` | Filtered/sorted/non-archived queries (`TodoFilter`: completed, priority, sortBy/sortDir), title/description search, CRUD, bulk ops, `ArchiveOverdueTodosAsync` (due < now → archived, returns count). |
| `Services/TodoService` | DTO mapping (`TodoResponse.Priority` as string), `KeyNotFoundException` on missing ids, create/bulk/update/toggle-complete/update-priority/delete operations. |
| `Controllers/TodosController` | `api/Todos` REST surface: list+filter, `search`, get-by-id, create (201), bulk create, PUT, `PATCH {id}/complete`, `PATCH {id}/priority`, DELETE single/bulk — `KeyNotFoundException` → 404 throughout. |
| `Program.cs` | Controllers + Swagger (Development), scoped repository/service DI. |

## Suggested learning order

1. **Run the tests first** — `dotnet test` (needs no database) and read `TodoServiceTests` top to bottom: mock setup is the whole Arrange phase.
2. **Read `TodoService` against the tests** — each assertion maps to a line in the service (mapping in `CreateAsync`, the throw in `GetByIdAsync`).
3. **Then run the API** (Postgres + migration) and send the requests in `DemoProject/DemoProject.http` — note `Priority` travels as a number (`Low=0, Medium=1, High=2`) in JSON bodies, since no string-enum converter is configured.

## How to run

```bash
cd class-35

# Tests only (no database, no need to run the API):
dotnet test learning-tests.slnx        # xUnit: 1 Fact + 1 Theory (5 cases)

# The API (needs PostgreSQL via appsettings.Development.json DefaultConnection):
dotnet ef database update --project DemoProject
dotnet run --project DemoProject       # http://localhost:5210 — Swagger UI in Development
```
