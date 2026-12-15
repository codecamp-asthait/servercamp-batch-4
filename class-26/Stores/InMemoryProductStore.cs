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
