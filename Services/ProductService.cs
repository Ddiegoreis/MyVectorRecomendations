using Microsoft.SemanticKernel.Embeddings;
using MyVectorStore.Models;
using MyVectorStore.Repositories;
using MyVectorStore.ViewModels;
using OllamaSharp;
using Pgvector;

namespace MyVectorStore.Services;

public class ProductService(
    IProductRepository products,
    IRecomendationRepository recomendations,
    OllamaApiClient ollama
) : IProductService
{
    private readonly IProductRepository _products = products;
    private readonly IRecomendationRepository _recs = recomendations;
    private readonly OllamaApiClient _ollama = ollama;

    public async Task<Product> CreateAsync(CreateProductViewModel model, CancellationToken ct = default)
    {
        // Evitar duplicidade por título (ajuste a regra conforme sua necessidade)
        if (await _products.ExistsByTitleAsync(model.Title, ct))
            throw new InvalidOperationException("Produto com este título já existe.");

        var embedService = _ollama.AsTextEmbeddingGenerationService();
    var embedding = await embedService.GenerateEmbeddingAsync(model.Summary, kernel: null, cancellationToken: ct);

        var rec = new Recomendation
        {
            Title = model.Title,
            Category = model.Category,
            Embedding = new Vector(embedding)
        };

        // Persistir recomendação primeiro (opcional)
        await _recs.AddAsync(rec, ct);

        var product = new Product
        {
            Title = model.Title,
            Category = model.Category,
            Summary = model.Summary,
            Description = model.Description
        };

        return await _products.AddAsync(product, ct);
    }

    public Task<List<Product>> GetAllAsync(CancellationToken ct = default)
        => _products.GetAllAsync(ct);
}
