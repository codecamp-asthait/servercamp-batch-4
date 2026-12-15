# Product API Layer Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Expose the product data/service layer over HTTP via a `ProductController` with `GET all`, `GET by id`, and `POST create` endpoints.

**Architecture:** Register MVC controllers in `Program.cs`, then add a `ProductController` that depends only on `IProductService`. Unknown ids return `404`; successful creates return `201` with a `Location` header.

**Tech Stack:** C# / .NET 10, ASP.NET Core MVC controllers.

**Prerequisite:** Plan 1 (`2026-09-15-product-data-service-layer.md`) is complete — `IProductService`, `IProductStore`, DTOs, and DI registrations exist.

**Testing note:** Per project spec, automated tests are out of scope. Each task is verified with `dotnet build` and a live HTTP smoke test.

**Commit note:** Do not commit. This project is not a git repository and no version control steps are included.

---

## File Structure

```
learning-validation-mediatr/
├─ Controllers/ProductController.cs   (create)
├─ Program.cs                         (modify: add AddControllers + MapControllers)
└─ learning-validation-mediatr.http   (modify: add sample requests)
```

**Namespace base:** `learning_validation_mediatr`.

---

### Task 1: Enable controllers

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
builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
```

- [ ] **Step 2: Build to verify it compiles**

Run: `dotnet build /home/shafayet-maruf/CodeCamp/servercamp-batch-4/test-2/class-14/learning-validation-mediatr`
Expected: `Build succeeded.`

---

### Task 2: ProductController

**Files:**
- Create: `Controllers/ProductController.cs`

- [ ] **Step 1: Create `Controllers/ProductController.cs`**

```csharp
using learning_validation_mediatr.Dtos;
using learning_validation_mediatr.Services;
using Microsoft.AspNetCore.Mvc;

namespace learning_validation_mediatr.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<ProductResponse>> GetAll()
    {
        var products = _productService.GetAll();
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public ActionResult<ProductResponse> GetById(int id)
    {
        var product = _productService.GetById(id);
        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpPost]
    public ActionResult<ProductResponse> Create(CreateProductRequest request)
    {
        var created = _productService.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
```

- [ ] **Step 2: Build to verify it compiles**

Run: `dotnet build /home/shafayet-maruf/CodeCamp/servercamp-batch-4/test-2/class-14/learning-validation-mediatr`
Expected: `Build succeeded.`

---

### Task 3: Add sample requests to the `.http` file

**Files:**
- Modify: `learning-validation-mediatr.http`

- [ ] **Step 1: Replace `learning-validation-mediatr.http` with the following**

```http
@host = http://localhost:5015

### Get all products
GET {{host}}/api/products
Accept: application/json

###

### Get product by id
GET {{host}}/api/products/1
Accept: application/json

###

### Create product
POST {{host}}/api/products
Content-Type: application/json

{
  "name": "Keyboard",
  "price": 49.99
}

###
```

---

### Task 4: End-to-end HTTP verification

**Files:**
- None (verification only)

- [ ] **Step 1: Start the app in the background**

Run:
```bash
dotnet run --project /home/shafayet-maruf/CodeCamp/servercamp-batch-4/test-2/class-14/learning-validation-mediatr --launch-profile http
```
Expected: logs show `Now listening on: http://localhost:5015`. Leave it running.

- [ ] **Step 2: Verify `GET /api/products` returns an empty array**

Run (in a second terminal):
```bash
curl -s http://localhost:5015/api/products
```
Expected output: `[]`

- [ ] **Step 3: Verify `POST /api/products` creates a product**

Run:
```bash
curl -s -i -X POST http://localhost:5015/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Keyboard","price":49.99}'
```
Expected: status line `HTTP/1.1 201 Created`, a `Location: http://localhost:5015/api/products/1` header, and a body `{"id":1,"name":"Keyboard","price":49.99}`.

- [ ] **Step 4: Verify `GET /api/products/1` returns the created product**

Run:
```bash
curl -s http://localhost:5015/api/products/1
```
Expected body: `{"id":1,"name":"Keyboard","price":49.99}`

- [ ] **Step 5: Verify a missing id returns `404`**

Run:
```bash
curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5015/api/products/99
```
Expected output: `404`

- [ ] **Step 6: Stop the app**

Press `Ctrl+C` in the terminal running `dotnet run`.

---

## Completion

All six spec requirements are satisfied after this plan:
1. `ProductService` + `IProductService` — Plan 1, Task 4–5
2. Services in the `Services` folder — Plan 1, Task 4–5
3. Service injected via DI — Plan 1, Task 6
4. `ProductController` — Plan 2, Task 2
5. `IProductService` injected into the controller — Plan 2, Task 2
6. `ProductStore` in-memory storage — Plan 1, Task 3
