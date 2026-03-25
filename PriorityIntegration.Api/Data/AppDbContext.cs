using Microsoft.EntityFrameworkCore;
using PriorityIntegration.Api.Models;

namespace PriorityIntegration.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<OrderEntity> Orders => Set<OrderEntity>();
        public DbSet<IntegrationLogEntity> IntegrationLogs => Set<IntegrationLogEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderEntity>()
                .HasIndex(x => x.ExternalOrderId)
                .IsUnique();

            modelBuilder.Entity<IntegrationLogEntity>()
                .HasOne(x => x.Order)
                .WithMany()
                .HasForeignKey(x => x.OrderId);
        }
    }
}
