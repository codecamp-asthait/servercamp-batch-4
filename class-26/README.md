# Class-26: Validation, MediatR & Agentic Coding with Superpowers

One evening session, two lessons woven together: building a small Product API whose design *evolves* during the session (service layer → FluentValidation → MediatR), and doing it by **executing Superpowers plans with an AI coding agent** — spec first, plans second, code third.

## Part 1 — The API evolution

The session's local commit history marks the three steps: `attribute based validation` → `introduced fluent validation` → `introduced mediatr`.

| Concept | Meaning | Where |
| --- | --- | --- |
| **Layered skeleton (Plan 1)** | `ProductController → ProductService (IProductService) → InMemoryProductStore (IProductStore)`, `Product` entity + `CreateProductRequest`/`ProductResponse` DTOs, all DI-registered. | `Models/`, `Stores/`, `Services/`, `Dtos/` |
| **FluentValidation** | `AbstractValidator<CreateProductRequest>`: `Name` required and ≤ 10 chars, `Price > 0`, with custom messages. Registered by assembly scanning (`AddValidatorsFromAssemblyContaining<Program>()`). | `Validators/CreateProductRequestValidator.cs`, `Program.cs:9` |
| **MediatR command + handler** | `CreateProductCommand(string Name, decimal Price) : IRequest<Product>` with its own `CreateProductCommandValidator`; `CreateProductHandler` persists via `IProductStore`. The controller's `Create` action now only calls `_mediator.Send(command)` and returns `201 CreatedAtAction`. | `Features/Products/Commands/CreateProductCommand.cs`, `Controllers/ProductController.cs:40` |
| **Validation pipeline behavior** | `ValidationBehavior<TRequest,TResponse>(IEnumerable<IValidator<TRequest>>)` runs every validator, collects failures, and throws `FluentValidation.ValidationException` *before* `next()`; registered as an open behavior so it applies to all requests. | `ValidationBehavior.cs`, `Program.cs:11` |
| **Global exception handler** | Middleware converting `ValidationException` to **400** with errors grouped by property (`{ errors: { Name: [...] } }`) and any other exception to **500** `{ error }`. Registered before controllers, so MediatR pipeline failures are formatted here. | `Middlewares/GlobalExceptionHandler.cs`, `Program.cs:30` |
| **Thread-safe in-memory store** | `InMemoryProductStore` guards its `List<Product>` and id counter with a lock; `GetAll` returns a snapshot copy. Registered as Singleton. | `Stores/InMemoryProductStore.cs`, `Program.cs:18` |

### Intentional leftovers (part of the lesson, not bugs to hide)

Because the design pivoted mid-session from service-based to MediatR-based, the snapshot keeps the earlier step visible:

- `Services/ProductService` + `IProductService` and `Dtos/CreateProductRequest` + its validator are now **unused** (the controller binds `CreateProductCommand` directly; `IProductService` is not registered). They are the executed Plan-1 output — kept so students can diff the two approaches.
- `GET /api/products` (list) is commented out → **404** for now; `GET /api/products/{id}` is a stub returning empty `Ok()` → **200 with no body**. Implementing these as MediatR *queries* (`Features/Products/Queries/`, currently only a placeholder) is the natural next step.
- `CreateProductRequestValidator`'s length message says "100 characters" while the limit is 10 (the command validator's message is correct) — inert today since that validator never runs.

## Part 2 — Superpowers / agentic coding workflow

This class was executed spec-first with the Superpowers skill set; the artifacts ship in [`docs/superpowers/`](./docs/superpowers/):

| Step | Artifact | What happened |
| --- | --- | --- |
| **Brainstorm → spec** | `specs/2026-09-15-product-service-controller-design.md` | Goal, requirements, folder structure, store/service contracts, DI plan, testing, out-of-scope — written before any code |
| **Writing plans** | `plans/2026-09-15-product-data-service-layer.md` | Task 0–6 (folders → entity → DTOs → store → service → DI) ending with a "Plan 2 Handoff" |
| **Writing plans (continued)** | `plans/2026-09-15-product-api-layer.md` | Controller task, `.http` sample requests, end-to-end HTTP verification task |
| **Executing plans** | the code in this folder | Implemented task-by-task that same evening (spec 21:46 → plans 21:52 → code 21:53 onward), committing at each evolution checkpoint, then pivoting to FluentValidation/MediatR as the design evolved |

Takeaway: the docs are not decoration — they are the *source* the agent executed from, and the code (including its leftovers) is the trace of plan → execution → pivot.

## How to run

```bash
cd class-26
dotnet run            # http://localhost:5015 (https profile: 7117)
```

Then use [`learning-validation-mediatr.http`](./learning-validation-mediatr.http):

- `POST /api/products` with the sample body (`"name": "Mouse Mouse Mouse"`) → **400**, demonstrating the FluentValidation pipeline (`Name` exceeds 10 characters, grouped under `errors`)
- `POST /api/products` with `{ "name": "Mouse", "price": 20 }` → **201 Created** via MediatR
- `GET /api/products` → 404, `GET /api/products/1` → 200 empty (stubs, see leftovers above)
