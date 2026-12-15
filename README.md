# Class-35: Unit Testing — Todo API with xUnit & Moq

A two-project solution teaching **unit testing in ASP.NET Core (EF Core)**: `DemoProject` is a complete Todo API (repository pattern, service layer, filtered/sorted queries, archive-overdue), and `UnitTest` tests its service layer with **xUnit + Moq** — mocking `ITodoRepository` so the service logic is verified in isolation, with no database involved.

See [class-35/README.md](./class-35/README.md) for the full guide.

## Concepts covered

| Concept | Meaning |
| --- | --- |
| **SUT + mock dependency** | `TodoService` is the system under test; `Mock<ITodoRepository>` stands in for EF Core so tests run in milliseconds with no DB. |
| **Arrange / Act / Assert** | Each test sets up the mock (`Setup(...).ReturnsAsync(...)`), calls the service, then asserts on the result. |
| **Fact vs Theory** | `[Fact]` for a single case (create), `[Theory]` + `[InlineData]` for the same assertion over many inputs (not-found with 5 different Guids). |
| **Exception assertion** | `Assert.ThrowsAsync<KeyNotFoundException>(...)` plus an exact message check for the service's not-found path. |
| **Testable service design** | The service depends only on `ITodoRepository` (constructor injection) and throws `KeyNotFoundException` for missing entities — exactly what makes it unit-testable (and lets the controller map it to 404). |

## How to run

```bash
cd class-35
dotnet test learning-tests.slnx     # runs the xUnit tests (mocked repo — no DB needed)

# The API itself needs PostgreSQL (ConnectionStrings:DefaultConnection in DemoProject/appsettings.Development.json):
dotnet ef database update --project DemoProject
dotnet run --project DemoProject    # http://localhost:5210 (+ Swagger in Development)
```
