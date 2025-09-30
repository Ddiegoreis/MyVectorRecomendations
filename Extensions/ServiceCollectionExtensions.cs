using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyVectorStore.Data;
using MyVectorStore.Repositories;
using MyVectorStore.Services;
using OllamaSharp;
using Pgvector.EntityFrameworkCore;

namespace MyVectorStore.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // DbContext
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(connectionString, o => o.UseVector());
        });

        // External clients
        services.AddTransient(_ => new OllamaApiClient(
            uriString: "http://localhost:11434",
            defaultModel: "mxbai-embed-large"
        ));

        // Repositories
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IRecomendationRepository, RecomendationRepository>();

        // Services
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IRecomendationService, RecomendationService>();

        return services;
    }
}
