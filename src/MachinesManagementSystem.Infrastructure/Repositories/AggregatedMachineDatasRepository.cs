using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.RepositoryContracts;
using MachinesManagementSystem.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace MachinesManagementSystem.Infrastructure.Repositories;

public class AggregatedMachineDatasRepository(IDbContextFactory<ApplicationDbContext> dbContextFactory) 
    : IAggregatedMachineDatasRepository
{
    public async Task AddAggregatedMachineData(AggregatedMachineData aggregatedMachineData)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        await dbContext.AggregatedMachineDatas.AddAsync(aggregatedMachineData);
        await dbContext.SaveChangesAsync();
    }

    public async Task<AggregatedMachineData?> GetAggregatedMachineData(DateTime aggregationDateTime, 
        AggregationDuration aggregationDuration, Guid machineId, Guid machineDataValueTypeId)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        return await dbContext.AggregatedMachineDatas
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.AggregationDateTime == aggregationDateTime
                && x.AggregationDuration == aggregationDuration && x.MachineId == machineId
                && x.MachineValueTypeToCheckId == machineDataValueTypeId);
    }
}