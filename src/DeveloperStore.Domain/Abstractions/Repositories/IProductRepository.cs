
using DeveloperStore.Domain.Entities;

namespace DeveloperStore.Domain.Abstractions.Repositories;

public interface IProductRepository
{
    Task CreateProductsAsync(Product newProduct, CancellationToken cancellationToken);
    Task DeleteProductAsync(Product productExists, CancellationToken cancellationToken);
    Task<Product> GetProductByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Product> GetProductsByTitleAsync(string title, CancellationToken cancellationToken);
    Task UpdateProductAsync(Product productExists, CancellationToken cancellationToken);
}
