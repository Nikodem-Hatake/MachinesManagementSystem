using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Shared.DTO.MachineDatas;
using MachinesManagementSystem.Shared.DTO.Machines;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace MachinesManagementSystem.MachinesManager.SqLite;

public class SqLiteDbContext : DbContext
{
    public DbSet<MachineDatasStoredInSqLiteDb> MachineDatas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Filename=SqLiteDb", options =>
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