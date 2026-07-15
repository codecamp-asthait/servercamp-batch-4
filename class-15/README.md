### Class 15 — Middleware Pipeline from Scratch

A minimal ASP.NET Core Web API built with .NET 10.0 demonstrating:

- **Custom Middleware Pipeline** — built a middleware pipeline from scratch using a custom `PipelineBuilder`
- **Inline Middleware** — demonstrated request/response flow with `Use` delegates
- **Global Error Handling** — implemented `GlobalErrorHandlingMiddleware` for centralized exception handling
- **Reusable Middleware Classes** — separated concerns into `AuthMiddleware`, `LoggingMiddleware`, `HeaderMiddleware`, and `RequestHandler`

**Run:**

```bash
cd class-15
dotnet run
```

The API serves:
- `GET /` — returns "Hello World"
- `GET /error` — throws an exception to test global error handling

A pipeline architecture diagram is available at `docs/Middleware.png`.

## Commits

1. `0674cb0` **middleware pipeline from scratch** — Project setup with custom `PipelineBuilder`, `IMiddleware` interface, and middleware classes (`AuthMiddleware`, `HeaderMiddleware`, `LoggingMiddleware`, `RequestHandler`)
2. `b66b573` **.net's middleware** — Added `GlobalErrorHandlingMiddleware` for centralized exception handling and refactored `Program.cs` to use .NET's built-in `UseMiddleware`
3. `c7ed7d8` **added diagram** — Added `docs/Middleware.png` pipeline architecture diagram
