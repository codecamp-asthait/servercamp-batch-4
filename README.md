# Class-26: Validation, MediatR & Agentic Coding with Superpowers

A Product API built in one evening session that teaches **two intertwined topics**: (1) layered API design evolving from a service layer to a **MediatR** command pipeline with **FluentValidation**, and (2) **spec-first agentic coding with Superpowers** — the `docs/superpowers/` spec and plans in this branch are the actual artifacts the session was executed from, included as first-class teaching material.

See [class-26/README.md](./class-26/README.md) for the full guide.

## Concepts covered

| Concept | Meaning |
| --- | --- |
| **Layered feature** | `Controller → Service → Store`, each behind an interface (`IProductService`, `IProductStore` with a thread-safe in-memory implementation). |
| **Validation strategies** | Session started with attribute-based validation, then moved to **FluentValidation** (`AbstractValidator<T>` rules). |
| **MediatR CQRS-style flow** | `CreateProductCommand : IRequest<Product>` + `CreateProductHandler`; the controller only does `_mediator.Send(command)`. |
| **Pipeline behavior** | Generic `ValidationBehavior<TRequest,TResponse> : IPipelineBehavior<,>` registered as an open behavior — validation runs before every handler and throws `ValidationException`. |
| **Global exception handling** | Middleware mapping `ValidationException` → 400 with errors grouped by property; anything else → 500. |
| **Superpowers workflow** | Brainstorm → spec (`docs/superpowers/specs/`) → implementation plans (`docs/superpowers/plans/`, task-by-task with handoffs) → execute the plans → verify via `.http` requests, committing at each evolution step. |

## How to run

```bash
cd class-26
dotnet run            # http://localhost:5015
```

POST `/api/products` via `learning-validation-mediatr.http` — the sample name exceeds 10 chars on purpose to demo the 400 validation response. A valid request is e.g. `{ "name": "Mouse", "price": 20 }` → 201 Created.
