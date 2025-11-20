using CategoryTreeComparison.Models;
using Microsoft.EntityFrameworkCore;

namespace CategoryTreeComparison.Data
{
    public class AppDbContext : DbContext
    {
        public const string DefaultConnectionString =
            "Server=(local);Database=CategoryTreeDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public DbSet<Category> Categories => Set<Category>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(DefaultConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);

                entity.HasMany(e => e.Children)
                      .WithOne()
                      .HasForeignKey(e => e.ParentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
