using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace MachinesManagementSystem.MachinesManager.SqLite;

public class SqLiteDbContext : DbContext
{
    public DbSet<MachineDatasStoredInSqLiteDb> MachineDatas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data source=/var/lib/sqlite/SqLiteDb", options =>
        {
            options.MigrationsAssembly(Assembly.GetExecutingAssembly().FullName);
        });
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MachineDatasStoredInSqLiteDb>()
            .ToTable("MachineDatas", "test")
            .HasKey(x => x.Id);
    }
}