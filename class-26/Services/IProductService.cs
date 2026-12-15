using learning_validation_mediatr.Dtos;

namespace learning_validation_mediatr.Services;

public interface IProductService
{
    IEnumerable<ProductResponse> GetAll();
    ProductResponse? GetById(int id);
    ProductResponse Create(CreateProductRequest request);
}
