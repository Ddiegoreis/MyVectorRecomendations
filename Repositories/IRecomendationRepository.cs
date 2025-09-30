using MyVectorStore.Models;

namespace MyVectorStore.Repositories;

public interface IRecomendationRepository
{
    Task<Recomendation> AddAsync(Recomendation entity, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<Recomendation> entities, CancellationToken ct = default);
    Task<List<Recomendation>> GetTopSimilarAsync(float[] embedding, int top = 3, CancellationToken ct = default);
}
