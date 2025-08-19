using DiscountCodeService.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DiscountCodeService.Infrastructure.Data;

public class DiscountCodeContext(DbContextOptions<DiscountCodeContext> options) : DbContext(options)
{
    public DbSet<DiscountCode> DiscountCodes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DiscountCode>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code)
                  .IsRequired()
                  .HasMaxLength(8);
            entity.HasIndex(e => e.Code)
                  .IsUnique();
            entity.HasIndex(e => e.IsUsed);
        });
    }
}
