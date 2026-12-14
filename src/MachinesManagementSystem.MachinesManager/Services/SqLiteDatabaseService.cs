using MachinesManagementSystem.MachinesManager.ServiceContracts;
using MachinesManagementSystem.MachinesManager.SqLite;
using MachinesManagementSystem.Shared.DTO.MachineDatas;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace MachinesManagementSystem.MachinesManager.Services;

public class SqLiteDatabaseService(IDbContextFactory<SqLiteDbContext> dbContextFactory,
    ILogger<SqLiteDatabaseService> logger) : ISqLiteDatabaseService
{
    private const int HOW_MANY_MACHINE_DATAS_TO_TAKE_PER_ITERATION = 100;

    public async Task AddMachineData(string machineDataJSON)
    {
        try
        {
            using var dbContext = await dbContextFactory.CreateDbContextAsync();
            await dbContext.MachineDatas.AddAsync(new()
            {
                Id = Guid.NewGuid(),
                MachineDataJSON = machineDataJSON
            });
            await dbContext.SaveChangesAsync();
        }
        catch(Exception e)
        {
            logger.LogError("Exception was thrown when adding machine data to SQLite: {exception}", e.Message);
        }
    }

    public void EnsureDatabaseCreated()
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        dbContext.Database.EnsureCreated();
    }

    private async Task<bool> SendMachineDataToQueue(string machineDataJSON, IQueueDataAdder queueDataAdder)
    {
        logger.LogInformation("Sendind unsended machine data to queue");
        try
        {
            await queueDataAdder.SendDataToMachineDatasQueue(machineDataJSON);
            return true;
        }
        catch(Exception e)
        {
            logger.LogError("Exception was thrown when sending machine data again to queue: {exception}",
                e.Message);
        }

        return false;
    }

    public async Task SendUnsendedMachineDataToQueue(IQueueDataAdder queueDataAdder)
    {
        try
        {
            using var dbContext = await dbContextFactory.CreateDbContextAsync();
            var machineDatasCount = await dbContext.MachineDatas.CountAsync();
            int machineDatasUnsended = 0;

            for(int i = 0; i < (machineDatasCount / HOW_MANY_MACHINE_DATAS_TO_TAKE_PER_ITERATION) + 1; ++i)
            {
                var machineDatas = await dbContext.MachineDatas
                    .Skip(machineDatasUnsended)
                    .Take(HOW_MANY_MACHINE_DATAS_TO_TAKE_PER_ITERATION)
                    .ToListAsync();

                foreach(var machineData in machineDatas)
                {
                    if (await SendMachineDataToQueue(machineData.MachineDataJSON, queueDataAdder))
                    {
                        dbContext.MachineDatas.Remove(machineData);
                    }
                    else
                    {
                        ++machineDatasUnsended;
                    }
                }

                await dbContext.SaveChangesAsync();
            }
        }
        catch(Exception e)
        {
            logger.LogError("Exception was thrown when sending machine data again to queue: {exception}",
                e.Message);
        }
    }
}