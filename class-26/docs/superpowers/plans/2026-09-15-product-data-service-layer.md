# Product Data & Service Layer Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build the in-memory data layer and business service for products, wired into DI, ready for the API layer.

**Architecture:** A thread-safe singleton `InMemoryProductStore` behind `IProductStore` holds `Product` entities. A scoped `ProductService` behind `IProductService` maps between `Product` entities and DTOs, so entities never leave the service layer. Both are registered in `Program.cs`.

**Tech Stack:** C# / .NET 10, ASP.NET Core (built-in DI), no external packages.

**Scope note:** This is Plan 1 of 2. This plan delivers the model, DTOs, store, service, and DI registration. It does not add HTTP endpoints — those come in `2026-09-15-product-api-layer.md`.

**Testing note:** Per project spec, automated tests are out of scope. Each task is verified with `dotnet build`.

**Commit note:** Do not commit. This project is not a git repository and no version control steps are included.

---

## File Structure

```
learning-validation-mediatr/
├─ Models/Product.cs
├─ Dtos/CreateProductRequest.cs
├─ Dtos/ProductResponse.cs
├─ Stores/IProductStore.cs
├─ Stores/InMemoryProductStore.cs
├─ Services/IProductService.cs
├─ Services/ProductService.cs
└─ Program.cs                (modify: add DI registrations)
```

**Namespace base:** `learning_validation_mediatr` (matches `RootNamespace` in the csproj).

---

### Task 0: Create source folders

**Files:**
- Create directories: `Models/`, `Dtos/`, `Stores/`, `Services/`

- [ ] **Step 1: Create the source folders**

Run:
```bash
mkdir -p /home/shafayet-maruf/CodeCamp/servercamp-batch-4/test-2/class-14/learning-validation-mediatr/{Models,Dtos,Stores,Services}
```

---

### Task 1: Product entity

**Files:**
- Create: `Models/Product.cs`

- [ ] **Step 1: Create `Models/Product.cs`**

```csharp
namespace learning_validation_mediatr.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
```

- [ ] **Step 2: Build to verify it compiles**

Run: `dotnet build /home/shafayet-maruf/CodeCamp/servercamp-batch-4/test-2/class-14/learning-validation-mediatr`
Expected: `Build succeeded.`

---

### Task 2: DTOs

**Files:**
- Create: `Dtos/CreateProductRequest.cs`
- Create: `Dtos/ProductResponse.cs`

- [ ] **Step 1: Create `Dtos/CreateProductRequest.cs`**

```csharp
namespace learning_validation_mediatr.Dtos;

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
```

- [ ] **Step 2: Create `Dtos/ProductResponse.cs`**

```csharp
namespace learning_validation_mediatr.Dtos;

public class ProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
```

- [ ] **Step 3: Build to verify it compiles**

Run: `dotnet build /home/shafayet-maruf/CodeCamp/servercamp-batch-4/test-2/class-14/learning-validation-mediatr`
Expected: `Build succeeded.`

---

### Task 3: Product store

**Files:**
- Create: `Stores/IProductStore.cs`
- Create: `Stores/InMemoryProductStore.cs`

- [ ] **Step 1: Create `Stores/IProductStore.cs`**

```csharp
using learning_validation_mediatr.Models;

namespace learning_validation_mediatr.Stores;

public interface IProductStore
{
    IEnumerable<Product> GetAll();
    Product? GetById(int id);
    Product Add(Product product);
}
```

- [ ] **Step 2: Create `Stores/InMemoryProductStore.cs`**

```csharp
using learning_validation_mediatr.Models;

namespace learning_validation_mediatr.Stores;

public class InMemoryProductStore : IProductStore
{
    private readonly List<Product> _products = new();
    private readonly object _lock = new();
    private int _nextId;

    public IEnumerable<Product> GetAll()
    {
        lock (_lock)
        {
            return _products.ToList();
        }
    }

    public Product? GetById(int id)
    {
        lock (_lock)
        {
            return _products.FirstOrDefault(product => product.Id == id);
        }
    }

    public Product Add(Product product)
    {
        lock (_lock)
        {
            product.Id = ++_nextId;
            _products.Add(product);
            return product;
        }
    }
}
```

- [ ] **Step 3: Build to verify it compiles**

Run: `dotnet build /home/shafayet-maruf/CodeCamp/servercamp-batch-4/test-2/class-14/learning-validation-mediatr`
Expected: `Build succeeded.`

---

### Task 4: Product service interface

**Files:**
- Create: `Services/IProductService.cs`

- [ ] **Step 1: Create `Services/IProductService.cs`**

```csharp
using learning_validation_mediatr.Dtos;

namespace learning_validation_mediatr.Services;

public interface IProductService
{
    IEnumerable<ProductResponse> GetAll();
    ProductResponse? GetById(int id);
    ProductResponse Create(CreateProductRequest request);
}
```

- [ ] **Step 2: Build to verify it compiles**

Run: `dotnet build /home/shafayet-maruf/CodeCamp/servercamp-batch-4/test-2/class-14/learning-validation-mediatr`
Expected: `Build succeeded.`

---

### Task 5: Product service implementation

**Files:**
- Create: `Services/ProductService.cs`

- [ ] **Step 1: Create `Services/ProductService.cs`**

```csharp
using learning_validation_mediatr.Dtos;
using learning_validation_mediatr.Models;
using learning_validation_mediatr.Stores;

namespace learning_validation_mediatr.Services;

public class ProductService : IProductService
{
    private readonly IProductStore _store;

    public ProductService(IProductStore store)
    {
        _store = store;
    }

    public IEnumerable<ProductResponse> GetAll()
    {
        return _store.GetAll().Select(Map);
    }

    public ProductResponse? GetById(int id)
    {
        var product = _store.GetById(id);
        return product is null ? null : Map(product);
    }

    public ProductResponse Create(CreateProductRequest request)
    {
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price
        };

        var created = _store.Add(product);
        return Map(created);
    }

    private static ProductResponse Map(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Price = product.Price
    };
}
```

- [ ] **Step 2: Build to verify it compiles**

Run: `dotnet build /home/shafayet-maruf/CodeCamp/servercamp-batch-4/test-2/class-14/learning-validation-mediatr`
Expected: `Build succeeded.`

---

### Task 6: Register dependencies in `Program.cs`

**Files:**
- Modify: `Program.cs`

- [ ] **Step 1: Replace `Program.cs` with the following**

```csharp
using learning_validation_mediatr.Services;
using learning_validation_mediatr.Stores;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<IProductStore, InMemoryProductStore>();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

app.UseHttpsRedirection();

app.Run();
```

- [ ] **Step 2: Build to verify it compiles**

Run: `dotnet build /home/shafayet-maruf/CodeCamp/servercamp-batch-4/test-2/class-14/learning-validation-mediatr`
Expected: `Build succeeded.`

- [ ] **Step 3: Verify the application starts and DI resolves**

Run: `dotnet run --project /home/shafayet-maruf/CodeCamp/servercamp-batch-4/test-2/class-14/learning-validation-mediatr`
Expected: the app starts and logs a listening URL (e.g. `Now listening on: https://localhost:...`). No `InvalidOperationException` about being unable to resolve a service. Press `Ctrl+C` to stop.

---

## Plan 2 Handoff

After Task 6, the data and service layer is complete and wired into DI. The HTTP
layer (controller + `AddControllers`/`MapControllers`) is delivered by
`docs/superpowers/plans/2026-09-15-product-api-layer.md`.
