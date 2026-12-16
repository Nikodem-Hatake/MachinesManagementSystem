using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.RepositoryContracts;
using Microsoft.EntityFrameworkCore;

namespace MachinesManagementSystem.Infrastructure.Repositories;

public class MachineDataValueTypesToCheckRepository(IDbContextFactory<ApplicationDbContext> dbContextFactory) 
    : IMachineDataValueTypesToCheckRepository
{
    public async Task<bool> AddMachineDataValueTypeToCheck(MachineDataValueTypeToCheck machineValueTypeToCheck)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        if(!await dbContext.Machines.AnyAsync(x => x.Id == machineValueTypeToCheck.MachineId)
        || await dbContext.MachineDataValueTypesToCheck.AnyAsync(x => x.MachineId 
            == machineValueTypeToCheck.MachineId && x.Name == machineValueTypeToCheck.Name))
        {
            return false;
        }

        await dbContext.MachineDataValueTypesToCheck.AddAsync(machineValueTypeToCheck);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveMachineDataValueTypeToCheck(Guid machineDataValueTypeToCheckId)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        var machineValueTypeToRemove = await dbContext.MachineDataValueTypesToCheck.FirstOrDefaultAsync
            (x => x.Id == machineDataValueTypeToCheckId);
        if(machineValueTypeToRemove is null)
        {
            return false;
        }

        dbContext.MachineDataValueTypesToCheck.Remove(machineValueTypeToRemove);
        await dbContext.SaveChangesAsync();
        return true;
    }
}