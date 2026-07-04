using azureredis;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Country> Countries => Set<Country>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Country>(entity =>
        {
            entity.ToTable("Countries");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id);

            entity.Property(x => x.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(x => x.Code)
                  .IsRequired()
                  .HasMaxLength(5);

            // Optional seed data
            entity.HasData(
                new Country { Id = 1, Name = "Pakistan", Code = "PK" },
                new Country { Id = 2, Name = "United States", Code = "US" },
                new Country { Id = 3, Name = "United Kingdom", Code = "GB" },
                new Country { Id = 4, Name = "Canada", Code = "CA" }
            );
        });
    }
}