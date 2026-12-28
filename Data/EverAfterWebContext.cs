using Microsoft.EntityFrameworkCore;
using EverAfter.Web.Models;

public class EverAfterWebContext(
    DbContextOptions<EverAfterWebContext> options) : DbContext(options)
{
    public DbSet<Location> Location { get; set; } = default!;

    public DbSet<Wedding> Wedding { get; set; } = default!;

    public DbSet<Supplier> Supplier { get; set; } = default!;

    public DbSet<Contract> Contract { get; set; } = default!;

    public DbSet<Guest> Guest { get; set; } = default!;

    public DbSet<WeddingTable> WeddingTable { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Guest>()
            .HasOne(g => g.WeddingTable)
            .WithMany(t => t.Guests)
            .HasForeignKey(g => g.WeddingTableID)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<WeddingTable>()
            .HasIndex(t => new { t.WeddingID, t.TableNumber })
            .IsUnique();

        modelBuilder.Entity<Wedding>()
            .Property(w => w.WeddingDate)
            .HasColumnType("date");

        modelBuilder.Entity<Wedding>()
            .HasIndex(w => new { w.LocationID, w.WeddingDate })
            .IsUnique();
    }
}