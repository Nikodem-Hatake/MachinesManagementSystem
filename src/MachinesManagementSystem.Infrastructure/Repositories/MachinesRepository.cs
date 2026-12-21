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

    public async Task<bool> DeleteMachine(Guid machineId)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        var machineToDelete = await dbContext.Machines.FirstOrDefaultAsync(x => x.Id == machineId);
        if(machineToDelete is null)
        {
            return false;
        }

        dbContext.Machines.Remove(machineToDelete);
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
            .Include(x => x.MachineValueTypesToCheck)
            .ToListAsync();
    }

    public async Task<Machine?> UpdateMachine(Machine machine)
    {
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        var machineToUpdate = await dbContext.Machines
            .Include(x => x.MachineValueTypesToCheck)
            .FirstOrDefaultAsync(x => x.Id == machine.Id);
        if(machineToUpdate is null)
        {
            return null;
        }

        machineToUpdate.IpAddress = machine.IpAddress;
        machineToUpdate.Name = machine.Name;
        dbContext.Machines.Update(machineToUpdate);
        await dbContext.SaveChangesAsync();
        return machineToUpdate;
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