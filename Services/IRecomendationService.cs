using MyVectorStore.Models;

namespace MyVectorStore.Services;

public interface IRecomendationService
{
    Task SeedFromProductsAsync(CancellationToken ct = default);
    Task<List<Recomendation>> SearchByPromptAsync(string prompt, int top = 3, CancellationToken ct = default);
}
