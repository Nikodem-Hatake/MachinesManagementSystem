using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MachinesManagementSystem.Infrastructure;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options)
{
    public DbSet<AggregatedMachineData> AggregatedMachineDatas { get; set; }
    public DbSet<MachineData> MachineDatas { get; set; }
    public DbSet<Machine> Machines { get; set; }
    public DbSet<MachineDataValueTypeToCheck> MachineDataValueTypesToCheck { get; set; }
}