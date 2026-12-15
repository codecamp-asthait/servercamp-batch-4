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
