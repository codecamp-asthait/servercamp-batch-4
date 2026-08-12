using web_app_scratch.Attributes;

namespace web_app_scratch.Controllers;

public class ProductsController
{
    public ProductsController()
    {
        
    }
    
    [HttpGet("/products")]
    public string GetAll()
    {
        return "All products";
    }

    [HttpPost("/products")]
    public string Create(CreateProductRequest request)
    {
        return $"Created product {request.Name}";
    }
}

public record CreateProductRequest(string Name, decimal Price);
