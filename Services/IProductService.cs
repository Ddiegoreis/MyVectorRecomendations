using MyVectorStore.Models;
using MyVectorStore.ViewModels;

namespace MyVectorStore.Services;

public interface IProductService
{
    Task<Product> CreateAsync(CreateProductViewModel model, CancellationToken ct = default);
    Task<List<Product>> GetAllAsync(CancellationToken ct = default);
}
