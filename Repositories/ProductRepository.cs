using Dapper;
using ProductManagement.Data;
using ProductManagement.Models;

namespace ProductManagement.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public ProductRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    public async Task<IEnumerable<ProductViewModel>> GetAllProductsAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        string query = "SELECT * FROM Products";

        var products = await connection.QueryAsync<ProductViewModel>(query);

        return products;
    }

    public async Task<int> CreateProductAsync(ProductViewModel product)
    {
        using var connection = _connectionFactory.CreateConnection();

        string query = @"
        INSERT INTO Products
        (ProductName, UnitPrice, LastSupply, Discontinued)
        VALUES
        (@ProductName, @UnitPrice, @LastSupply, @Discontinued)";

        var result = await connection.ExecuteAsync(query, product);

        return result;
    }

    public async Task<int> UpdateProductAsync(ProductViewModel product)
    {
        using var connection = _connectionFactory.CreateConnection();

        string query = @"
        UPDATE Products
        SET
            ProductName = @ProductName,
            UnitPrice = @UnitPrice,
            LastSupply = @LastSupply,
            Discontinued = @Discontinued
        WHERE ProductID = @ProductID";

        var result = await connection.ExecuteAsync(query, product);

        return result;
    }

    public async Task<int> DeleteProductAsync(int productId)
    {
        using var connection = _connectionFactory.CreateConnection();

        string query = "DELETE FROM Products WHERE ProductID = @ProductID";

        var result = await connection.ExecuteAsync(
            query,
            new { ProductID = productId }
        );

        return result;
    }
}