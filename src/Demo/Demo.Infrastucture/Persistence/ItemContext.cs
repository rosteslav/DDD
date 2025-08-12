using Demo.Domain.Enities;
using Microsoft.EntityFrameworkCore;

namespace Demo.Infrastucture.Persistence;

public partial class ItemContext(DbContextOptions<ItemContext> options) : DbContext(options)
{
    public virtual DbSet<Item> Items { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Item>(entity =>
        {
            entity.ToTable("Items", "dbo");

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.Name)
                .HasColumnName("name")
                .HasColumnType("nvarchar")
                .HasMaxLength(255);
        });

        base.OnModelCreating(modelBuilder);
    }
}
