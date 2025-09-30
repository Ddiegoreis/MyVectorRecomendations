using Microsoft.EntityFrameworkCore;
using MyVectorStore.Models;

namespace MyVectorStore.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Recomendation> Recomendations { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("vector");

        modelBuilder.Entity<Recomendation>(entity =>
        {
            entity.ToTable("recomendations");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn();

            entity.Property(e => e.Title)
                .HasColumnName("title")
                .IsRequired();

            entity.Property(e => e.Category)
                .HasColumnName("category")
                .IsRequired();

            entity.Property(e => e.Embedding)
                .HasColumnName("embedding")
                .HasColumnType("vector(1024)");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn();

            entity.Property(e => e.Title)
                .HasColumnName("title")
                .IsRequired();

            entity.Property(e => e.Category)
                .HasColumnName("category")
                .IsRequired();

            entity.Property(e => e.Summary)
                .HasColumnName("summary")
                .IsRequired();

            entity.Property(e => e.Description)
                .HasColumnName("description")
                .IsRequired();
        });
    }
}
