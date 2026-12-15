using learning_validation_mediatr.Models;

namespace learning_validation_mediatr.Stores;

public interface IProductStore
{
    IEnumerable<Product> GetAll();
    Product? GetById(int id);
    Product Add(Product product);
}
