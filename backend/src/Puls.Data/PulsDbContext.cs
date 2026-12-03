using Microsoft.EntityFrameworkCore;

using Puls.Data.Entities;

namespace Puls.Data;

public class PulsDbContext(DbContextOptions<PulsDbContext> options) : DbContext(options)
{
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Condition> Conditions => Set<Condition>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Condition>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(200);
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Patient>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(200);
        });
    }
}
