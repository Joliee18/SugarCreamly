using Microsoft.EntityFrameworkCore;
using SugarCreamly.Domain.Entities;

namespace SugarCreamly.Infrastructure.Data
{
    public class InventoryDbContext : DbContext
    {
        public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
            : base(options)
        {
        }

        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<NotificationLog> NotificationLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<InventoryItem>().HasKey(ii => ii.Id);
            modelBuilder.Entity<NotificationLog>().HasKey(nl => nl.Id);
        }
    }
}
