using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel.Embeddings;
using MyVectorStore.Data;
using MyVectorStore.Models;
using MyVectorStore.Repositories;
using OllamaSharp;
using Pgvector;

namespace MyVectorStore.Services;

public class RecomendationService(
    AppDbContext db,
    IRecomendationRepository recs,
    OllamaApiClient ollama
) : IRecomendationService
{
    private readonly AppDbContext _db = db;
    private readonly IRecomendationRepository _recs = recs;
    private readonly OllamaApiClient _ollama = ollama;

    public async Task SeedFromProductsAsync(CancellationToken ct = default)
    {
        var products = await _db.Products.AsNoTracking().ToListAsync(ct);
        if (products.Count == 0) return;

        var embedService = _ollama.AsTextEmbeddingGenerationService();
        var entities = new List<Recomendation>(products.Count);

        foreach (var p in products)
        {
            var embedding = await embedService.GenerateEmbeddingAsync(p.Summary, kernel: null, cancellationToken: ct);
            entities.Add(new Recomendation
            {
                Title = p.Title,
                Category = p.Category,
                Embedding = new Vector(embedding)
            });
        }

        await _recs.AddRangeAsync(entities, ct);
    }

    public async Task<List<Recomendation>> SearchByPromptAsync(string prompt, int top = 3, CancellationToken ct = default)
    {
        var embedService = _ollama.AsTextEmbeddingGenerationService();

        var embedding = await embedService.GenerateEmbeddingAsync(prompt, kernel: null, cancellationToken: ct);
        var arr = embedding.ToArray();

        return await _recs.GetTopSimilarAsync(arr, top, ct);
    }
}
