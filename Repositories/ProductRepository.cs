using Microsoft.EntityFrameworkCore;
using MyVectorStore.Data;
using MyVectorStore.Models;

namespace MyVectorStore.Repositories;

public class ProductRepository(AppDbContext context) : IProductRepository
{
    private readonly AppDbContext _context = context;

    public async Task<Product> AddAsync(Product product, CancellationToken ct = default)
    {
        var entry = await _context.Products.AddAsync(product, ct);
        await _context.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public Task<bool> ExistsByTitleAsync(string title, CancellationToken ct = default)
        => _context.Products.AnyAsync(p => p.Title == title, ct);

    public Task<List<Product>> GetAllAsync(CancellationToken ct = default)
        => _context.Products.AsNoTracking().ToListAsync(ct);
}
