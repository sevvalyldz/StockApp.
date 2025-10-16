using Microsoft.EntityFrameworkCore;
using StockApp.Domain.Entities;

namespace StockApp.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Stock> Stocks => Set<Stock>();
        public DbSet<StockType> StockTypes => Set<StockType>();
        public DbSet<StockUnit> StockUnits => Set<StockUnit>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<StockUnit>()
                .HasIndex(x => x.Code)
                .IsUnique();

            
            modelBuilder.Entity<Stock>()
                .HasOne(s => s.StockType)
                .WithMany()
                .HasForeignKey(s => s.StockTypeId)
                .OnDelete(DeleteBehavior.NoAction);

            
            modelBuilder.Entity<Stock>()
                .HasOne(s => s.StockUnit)
                .WithMany()
                .HasForeignKey(s => s.StockUnitId)
                .OnDelete(DeleteBehavior.NoAction);

            
            modelBuilder.Entity<StockUnit>()
                .HasOne(su => su.StockType)
                .WithMany()
                .HasForeignKey(su => su.StockTypeId)
                .OnDelete(DeleteBehavior.NoAction);

            
            modelBuilder.Entity<StockUnit>()
                .Property(s => s.PurchasePrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<StockUnit>()
                .Property(s => s.SalePrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Stock>()
                .Property(s => s.Price)
                .HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}
