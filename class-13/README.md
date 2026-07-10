### Class 13 — .NET Web API (Dependency Injection, Middleware, Endpoints)

A minimal ASP.NET Core Web API built with .NET 10.0 demonstrating:

- **Dependency Injection** — built-in DI container setup
- **Middleware** — pipeline configuration with `UseHttpsRedirection`, environment-specific OpenAPI mapping
- **Endpoint Configuration** — `MapPost` and `MapGet` examples

**Run:**

```bash
cd class-13
dotnet run
```

The API serves:
- `POST /product` — accepts a JSON product body
- `GET /weatherforecast?message=...` — echoes a query string message

OpenAPI docs are available at `/openapi/v1.json` in Development mode.
