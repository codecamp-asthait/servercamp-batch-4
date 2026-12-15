# Design: Product Service, Store, and Controller

Date: 2026-09-15
Project: `learning-validation-mediatr` (.NET 10 Web API)
Status: Approved

## Goal

Add a layered Product feature to the Web API: a `ProductController`, a
`ProductService` behind `IProductService`, and an in-memory `ProductStore`. All
dependencies are injected via interfaces and registered in `Program.cs`.

## Requirements

1. Create `ProductService` with interface `IProductService`.
2. Place services in a `Services` folder.
3. Dependency-inject the service.
4. Create a `ProductController`.
5. Inject `ProductService` into `ProductController` using the interface.
6. Create a `ProductStore` that stores product information in an in-memory data structure.

## Folder Structure

```
learning-validation-mediatr/
├─ Models/Product.cs
├─ Dtos/CreateProductRequest.cs
├─ Dtos/ProductResponse.cs
├─ Stores/IProductStore.cs
├─ Stores/InMemoryProductStore.cs
├─ Services/IProductService.cs
├─ Services/ProductService.cs
├─ Controllers/ProductController.cs
└─ Program.cs            (DI registration)
```

## Data Model

### `Models/Product.cs`

| Field | Type | Notes |
|-------|------|-------|
| `Id` | `int` | Assigned by the store, not by callers |
| `Name` | `string` | |
| `Price` | `decimal` | |

### `Dtos/CreateProductRequest.cs`

| Field | Type | Notes |
|-------|------|-------|
| `Name` | `string` | Caller supplies |
| `Price` | `decimal` | Caller supplies |

No `Id`: it is assigned by the store.

### `Dtos/ProductResponse.cs`

| Field | Type |
|-------|------|
| `Id` | `int` |
| `Name` | `string` |
| `Price` | `decimal` |

## Store Contract

### `Stores/IProductStore.cs`

```csharp
public interface IProductStore
{
    IEnumerable<Product> GetAll();
    Product? GetById(int id);
    Product Add(Product product);
}
```

### `Stores/InMemoryProductStore.cs`

- Registered as a **Singleton**.
- Holds products in an in-memory collection (`List<Product>` guarded by a lock,
  or `ConcurrentDictionary<int, Product>`).
- Holds a monotonic `int` counter for id assignment (thread-safe).
- `Add` assigns the next `Id`, stores the product, and returns the stored instance
  (including the assigned `Id`).
- `GetById` returns `null` when no product matches.
- `GetAll` returns a snapshot of the current products.

## Service Contract

### `Services/IProductService.cs`

```csharp
public interface IProductService
{
    IEnumerable<ProductResponse> GetAll();
    ProductResponse? GetById(int id);
    ProductResponse Create(CreateProductRequest request);
}
```

### `Services/ProductService.cs`

- Registered as **Scoped**.
- Depends on `IProductStore` (injected via constructor).
- Maps domain `Product` to `ProductResponse` for every read path.
- `Create` maps `CreateProductRequest` to `Product`, delegates to
  `IProductStore.Add`, and maps the stored `Product` back to `ProductResponse`.
- `GetById` returns `null` when the store returns `null`.
- The store entity (`Product`) never leaves the service layer.

## Controller

### `Controllers/ProductController.cs`

- Annotated with `[ApiController]` and `[Route("api/products")]`.
- Depends on `IProductService` (injected via constructor).
- Uses `[HttpGet]`, `[HttpGet("{id:int}")]`, and `[HttpPost]` actions.

| Method | Route | Success | Failure |
|--------|-------|---------|---------|
| `GET` | `/api/products` | `200 OK` with `ProductResponse[]` | — |
| `GET` | `/api/products/{id}` | `200 OK` with `ProductResponse` | `404 Not Found` if missing |
| `POST` | `/api/products` | `201 Created` + `Location` header to `GetById` | — |

The `Location` header for `POST` is produced with `CreatedAtAction`, pointing at
`GetById` with the new product's id.

## Dependency Injection (`Program.cs`)

```csharp
builder.Services.AddSingleton<IProductStore, InMemoryProductStore>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddControllers();
```

After `builder.Build()`:

```csharp
app.MapControllers();
```

Keep the existing `AddOpenApi()` and `UseHttpsRedirection()` calls.

## Error Handling

- Unknown id → service returns `null` → controller returns `404 Not Found`.
- No validation library or data annotations in scope. DTO fields are plain;
  malformed JSON is rejected by ASP.NET Core model binding with the default `400`.

## Testing

Out of scope for the initial implementation plan unless requested later. If added,
target the store (id assignment, retrieval, missing id) and the service (DTO/domain
mapping) as unit tests.

## Out of Scope

- Update (`PUT`) and Delete (`DELETE`) endpoints.
- Persistent storage or database.
- Validation attributes / FluentValidation.
- MediatR handlers (the project name references MediatR, but this task does not).
