using Microsoft.EntityFrameworkCore;
using MyVectorStore.Data;
using MyVectorStore.Models;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace MyVectorStore.Repositories;

public class RecomendationRepository(AppDbContext context) : IRecomendationRepository
{
    private readonly AppDbContext _context = context;

    public async Task<Recomendation> AddAsync(Recomendation entity, CancellationToken ct = default)
    {
        var entry = await _context.Recomendations.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public async Task AddRangeAsync(IEnumerable<Recomendation> entities, CancellationToken ct = default)
    {
        await _context.Recomendations.AddRangeAsync(entities, ct);
        await _context.SaveChangesAsync(ct);
    }

    public Task<List<Recomendation>> GetTopSimilarAsync(float[] embedding, int top = 3, CancellationToken ct = default)
    {
        var vector = new Vector(embedding);
        return _context.Recomendations
            .AsNoTracking()
            .OrderBy(x => x.Embedding.CosineDistance(vector))
            .Take(top)
            .ToListAsync(ct);
    }
}
