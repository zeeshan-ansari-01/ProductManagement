using ProductManagement.Models;

namespace ProductManagement.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<ProductViewModel>> GetAllProductsAsync();

    Task<int> CreateProductAsync(ProductViewModel product);

    Task<int> UpdateProductAsync(ProductViewModel product);

    Task<int> DeleteProductAsync(int productId);
}