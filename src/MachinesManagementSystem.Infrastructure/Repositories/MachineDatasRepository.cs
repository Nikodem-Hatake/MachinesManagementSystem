using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.RepositoryContracts;
using Microsoft.EntityFrameworkCore;

namespace MachinesManagementSystem.Infrastructure.Repositories;

public class MachineDatasRepository(IDbContextFactory<ApplicationDbContext> dbContextFactory) 
    : IMachineDatasRepository
{
    public async Task<bool> AddMachineData(MachineData machineData)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        if(!dbContext.Machines.Any(x => x.Id == machineData.MachineId))
        {
            return false;
        }

        await dbContext.MachineDatas.AddAsync(machineData);
        await dbContext.SaveChangesAsync();
        return true;
    }
}