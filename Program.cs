using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel.Embeddings;
using MyVectorStore.Data;
using MyVectorStore.Models;
using MyVectorStore.ViewModels;
using OllamaSharp;
using Pgvector.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(connectionString, o => o.UseVector());
});

builder.Services.AddTransient(x => new OllamaApiClient(
    uriString: "http://localhost:11434",
    defaultModel: "mxbai-embed-large"
));

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("v1/seed", async (
    AppDbContext context,
    OllamaApiClient ollamaApiClient) =>
{
    var products = await context.Products.ToListAsync();

    foreach (var product in products)
    {
        var service = ollamaApiClient.AsTextEmbeddingGenerationService();
        var embeddings = await service.GenerateEmbeddingAsync(product.Summary);

        var recomendation = new Recomendation
        {
            Title = product.Title,
            Category = product.Category,
            Embedding = new Pgvector.Vector(embeddings)
        };

        await context.Recomendations.AddAsync(recomendation);
    }

    await context.SaveChangesAsync();
});

app.MapPost("v1/products", async (
    AppDbContext context,
    CreateProductViewModel model,
    OllamaApiClient ollamaApiClient) =>
{
    var service = ollamaApiClient.AsTextEmbeddingGenerationService();
    var embeddings = await service.GenerateEmbeddingAsync(model.Summary);

    var recomendation = new Recomendation
    {
        Title = model.Title,
        Category = model.Category,
        Embedding = new Pgvector.Vector(embeddings)
    };

    var product = new Product
    {
        Id = 7,
        Title = model.Title,
        Category = model.Category,
        Summary = model.Summary,
        Description = model.Description
    };

    await context.Recomendations.AddAsync(recomendation);
    await context.Products.AddAsync(product);
    await context.SaveChangesAsync();

    return Results.Created($"/v1/products/{product.Id}", product);
});

app.MapPost("v1/prompt", async (
    QuestionViewModel model,
    AppDbContext context,
    OllamaApiClient ollamaApiClient
) =>
{
    var service = ollamaApiClient.AsTextEmbeddingGenerationService();
    var embeddings = await service.GenerateEmbeddingAsync(model.Prompt);

    var recomendations = await context.Recomendations
        .AsNoTracking()
        .OrderBy(x => x.Embedding.CosineDistance(new Pgvector.Vector(embeddings.ToArray())))
        .Take(3)
        .Select(x => new
        {
            x.Title,
            x.Category
        })
        .ToListAsync();

    return Results.Ok(recomendations);
});

app.Run();
