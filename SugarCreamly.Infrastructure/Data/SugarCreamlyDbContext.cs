using Microsoft.EntityFrameworkCore;
using SugarCreamly.Domain.Entities;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace SugarCreamly.Infrastructure.Data
{
    public class SugarCreamlyDbContext : DbContext
    {
        public SugarCreamlyDbContext(DbContextOptions<SugarCreamlyDbContext> options)
            : base(options)
        {
        }

        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<NotificationLog> NotificationLogs { get; set; }
        public DbSet<UserAccount> UserAccounts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar Llaves Primarias si es necesario
            modelBuilder.Entity<Ingredient>().HasKey(i => i.Id);
            modelBuilder.Entity<Product>().HasKey(p => p.Id);
            modelBuilder.Entity<Recipe>().HasKey(r => r.Id);
            modelBuilder.Entity<Order>().HasKey(o => o.Id);
            modelBuilder.Entity<OrderItem>().HasKey(oi => oi.Id);
            modelBuilder.Entity<InventoryItem>().HasKey(ii => ii.Id);
            modelBuilder.Entity<NotificationLog>().HasKey(nl => nl.Id);
            modelBuilder.Entity<UserAccount>().HasKey(u => u.Id);

            // Configurar Many-to-Many entre Product e Ingredient
            modelBuilder.Entity<Product>()
                .HasMany(p => p.Ingredients)
                .WithMany();

            // Configurar serialización de RecipeIds en Product a un formato de texto/JSON en la BD
            modelBuilder.Entity<Product>()
                .Property(p => p.RecipeIds)
                .HasConversion(
                    v => JsonConvert.SerializeObject(v),
                    v => JsonConvert.DeserializeObject<List<string>>(v) ?? new List<string>()
                );

            // Configurar serialización de Dictionary<string, double> Ingredients en Recipe a un formato de texto/JSON
            modelBuilder.Entity<Recipe>()
                .Property(r => r.Ingredients)
                .HasConversion(
                    v => JsonConvert.SerializeObject(v),
                    v => JsonConvert.DeserializeObject<Dictionary<string, double>>(v) ?? new Dictionary<string, double>()
                );

            // Configurar relación One-to-Many entre Order y OrderItem usando una propiedad sombra (shadow property)
            modelBuilder.Entity<Order>()
                .HasMany(o => o.Item)
                .WithOne()
                .HasForeignKey("OrderId")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
