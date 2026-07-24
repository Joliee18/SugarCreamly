using Microsoft.EntityFrameworkCore;
using SugarCreamly.Domain.Entities;
using Newtonsoft.Json;

namespace SugarCreamly.Infrastructure.Data
{
    public class ProductsDbContext : DbContext
    {
        public ProductsDbContext(DbContextOptions<ProductsDbContext> options)
            : base(options)
        {
        }

        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Recipe> Recipes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Ingredient>().HasKey(i => i.Id);
            modelBuilder.Entity<Product>().HasKey(p => p.Id);
            modelBuilder.Entity<Recipe>().HasKey(r => r.Id);

            modelBuilder.Entity<Product>()
                .HasMany(p => p.Ingredients)
                .WithMany();

            modelBuilder.Entity<Product>()
                .Property(p => p.RecipeIds)
                .HasConversion(
                    v => JsonConvert.SerializeObject(v),
                    v => JsonConvert.DeserializeObject<List<string>>(v) ?? new List<string>()
                );

            modelBuilder.Entity<Recipe>()
                .Property(r => r.Ingredients)
                .HasConversion(
                    v => JsonConvert.SerializeObject(v),
                    v => JsonConvert.DeserializeObject<Dictionary<string, double>>(v) ?? new Dictionary<string, double>()
                );
        }
    }
}
