using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.RepositoryContracts;
using MachinesManagementSystem.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace MachinesManagementSystem.Infrastructure.Repositories;

public class MachinesRepository(IDbContextFactory<ApplicationDbContext> dbContextFactory) : IMachinesRepository
{
    public async Task<bool> AddMachine(Machine machine)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        if(await dbContext.Machines.AnyAsync(x => x.Name == machine.Name || x.IpAddress == machine.IpAddress))
        {
            return false;
        }

        await dbContext.Machines.AddAsync(machine);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<Machine?> GetMachine(Guid machineId)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        return await dbContext.Machines
            .AsNoTracking()
            .Include(x => x.MachineValueTypesToCheck)
            .FirstOrDefaultAsync(x => x.Id == machineId);
    }

    public async Task<List<Machine>> GetMachinesForService()
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        return await dbContext.Machines
            .AsNoTracking()
            .Include(x => x.MachineValueTypesToCheck)
            .ToListAsync();
    }

    public async Task<List<Machine>> GetMachinesForUser()
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        return await dbContext.Machines
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> UpdateMachine(Machine machine, 
        MachineDataValueType? valueType, bool removeValueType)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        var machineToUpdate = await dbContext.Machines
            .Include(x => x.MachineValueTypesToCheck)
            .FirstOrDefaultAsync(x => x.Id == machine.Id);
        if(machineToUpdate is null)
        {
            return false;
        }

        machineToUpdate.IpAddress = machine.IpAddress;
        machineToUpdate.Name = machine.Name;
        if(removeValueType)
        {
            var valueTypeToRemove = machineToUpdate.MachineValueTypesToCheck.FirstOrDefault
                (x => x.MachineId == machine.Id && x.ValueTypeToCheck == valueType.Value);
            if(valueTypeToRemove is null)
            {
                return false;
            }

            machineToUpdate.MachineValueTypesToCheck.Remove(valueTypeToRemove);
        }
        else if(valueType is not null)
        {
            var valueTypeToAdd = machineToUpdate.MachineValueTypesToCheck.FirstOrDefault
                (x => x.MachineId == machine.Id && x.ValueTypeToCheck == valueType.Value);
            if(valueTypeToAdd is not null)
            {
                return false;
            }

            machineToUpdate.MachineValueTypesToCheck.Add(new()
            {
                MachineId = machine.Id,
                ValueTypeToCheck = valueType.Value
            });
        }

        dbContext.Machines.Update(machineToUpdate);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateMachineConnectionStatus(Guid machineId, ConnectionStatus connectionStatus)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        var machine = await dbContext.Machines
            .FirstOrDefaultAsync(x => x.Id == machineId);
        if(machine is null)
        {
            return false;
        }

        machine.ConnectionStatus = connectionStatus;
        dbContext.Machines.Update(machine);
        await dbContext.SaveChangesAsync();
        return true;
    }
}