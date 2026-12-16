using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.RepositoryContracts;
using MachinesManagementSystem.Shared.Enums;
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

    public async Task<List<MachineData>> GetMachineDatasForAggregation(DateTime startDate, DateTime endDate, 
        Guid machineId, Guid machineDataValueTypeId)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        return await dbContext.MachineDatas
            .AsNoTracking()
            .Where(x => x.CollectedAtDate >= startDate && x.CollectedAtDate < endDate 
                && x.MachineId == machineId && x.MachineValueTypeToCheckId == machineDataValueTypeId)
            .ToListAsync();
    }
}