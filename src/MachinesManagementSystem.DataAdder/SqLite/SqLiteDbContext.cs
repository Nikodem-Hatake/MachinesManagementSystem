using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace MachinesManagementSystem.DataAdder.SqLite;

public class SqLiteDbContext : DbContext
{
    public DbSet<UnsendedRequest> UnsendedRequests { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data source=/var/lib/sqlite/SqLiteDb", options =>
        {
            options.MigrationsAssembly(Assembly.GetExecutingAssembly().FullName);
        });
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UnsendedRequest>()
            .ToTable("UnsendedRequests", "test")
            .HasKey(x => x.Id);
    }
}