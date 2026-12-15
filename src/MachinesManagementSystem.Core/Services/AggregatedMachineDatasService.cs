using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.RepositoryContracts;
using MachinesManagementSystem.Shared;
using MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;
using MachinesManagementSystem.Shared.Enums;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace MachinesManagementSystem.Core.Services;

public class AggregatedMachineDatasService(IAggregatedMachineDatasRepository aggregatedMachineDatasRepository,
    IMachineDatasRepository machineDatasRepository, IMachinesRepository machinesRepository, 
    IDistributedCache distributedCache) : IAggregatedMachineDatasService
{
    private async Task<AggregatedMachineData?> AggregateMachineData(Guid machineId, 
        AggregationDuration aggregationDuration, MachineDataValueType valueType, DateTime startDateTime)
    {
        var endDateTime = aggregationDuration switch
        {
            AggregationDuration.twoMinutes => startDateTime.AddMinutes(2),
            AggregationDuration.tenMinutes => startDateTime.AddMinutes(10),
            AggregationDuration.oneHour => startDateTime.AddHours(1),
            AggregationDuration.oneDay => startDateTime.AddDays(1),
            AggregationDuration.oneWeek => startDateTime.AddDays(7),
            AggregationDuration.oneMonth => startDateTime.AddMonths(1),
            _ => startDateTime.AddMinutes(2)
        };
        var machineDatas = await machineDatasRepository.GetMachineDatasForAggregation(startDateTime,
            endDateTime, machineId, valueType);
        if(machineDatas.Count == 0)
        {
            return null;
        }

        return new()
        {
            AggregatedMachineDataValueType = valueType,
            AggregationDateTime = startDateTime,
            AggregationDuration = aggregationDuration,
            Avg = machineDatas.Average(x => x.Value),
            Id = Guid.NewGuid(),
            MachineId = machineId,
            Max = machineDatas.Max(x => x.Value),
            Min = machineDatas.Min(x => x.Value)
        };
    }

    private void ClearDateTimeUnnecessaryValues(ref DateTime startDateTime, AggregationDuration duration)
    {
        startDateTime = DateTime.ParseExact(startDateTime.ToString(GlobalConstants.
            AGGREGATED_MACHINE_DATA_DATE_TIME_FORMAT), GlobalConstants.AGGREGATED_MACHINE_DATA_DATE_TIME_FORMAT, null);
        switch(duration)
        {
            case AggregationDuration.twoMinutes:
            {
                startDateTime = startDateTime.AddMinutes(-(startDateTime.Minute % 2));
                break;
            }
            case AggregationDuration.tenMinutes:
            {
                startDateTime = startDateTime.AddMinutes(-(startDateTime.Minute % 10));
                break;
            }
            case AggregationDuration.oneHour:
            {
                startDateTime = startDateTime.AddMinutes(-startDateTime.Minute);
                break;
            }
            case AggregationDuration.oneDay:
            {
                startDateTime = startDateTime = startDateTime.Date;
                break;
            }
            case AggregationDuration.oneWeek:
            {
                startDateTime = startDateTime.Date.AddDays(-((int)startDateTime.DayOfWeek) + 1);
                break;
            }
            case AggregationDuration.oneMonth:
            {
                startDateTime = startDateTime.Date.AddDays(-startDateTime.Day).AddDays(1);
                break;
            }
        }
    }

    public async Task<AggregatedMachineDatasForMachineResponse?> GetAggregatedMachineDatasForMachine
        (AggregatedMachineDatasForMachineRequest request)
    {
        var startDateTime = request.AggregationDateTime;
        ClearDateTimeUnnecessaryValues(ref startDateTime, request.AggregationDuration);
        if(!IsDateTimeCorrectForAggregation(ref startDateTime, request.AggregationDuration, request.HowMany))
        {
            return null;
        }

        var machine = await machinesRepository.GetMachine(request.MachineId);
        if(machine is null)
        {
            return null;
        }

        AggregatedMachineDatasForMachineResponse response = new()
        {
            AggregatedMachineDatasForDateTimes = [],
            MachineId = request.MachineId
        };

        for(int i = 0; i < request.HowMany; ++i)
        {
            response.AggregatedMachineDatasForDateTimes.Add(await GetAggregatedMachineDatasForMachineForEveryValueType
                (request, machine, startDateTime, i));
        }
        return response;
    }

    private async Task<AggregatedMachineDataForDateTimeResponse> GetAggregatedMachineDatasForMachineForEveryValueType
        (AggregatedMachineDatasForMachineRequest request, Machine machine, DateTime startDateTime, int iteration)
    {
        AggregatedMachineDataForDateTimeResponse response = new()
        {
            AggregatedMachineDatas = [],
            AggregationDateTime = startDateTime
        };
        startDateTime = request.AggregationDuration switch
        {
            AggregationDuration.twoMinutes => startDateTime.AddMinutes(2 * iteration),
            AggregationDuration.tenMinutes => startDateTime.AddMinutes(10 * iteration),
            AggregationDuration.oneHour => startDateTime.AddHours(iteration),
            AggregationDuration.oneDay => startDateTime.AddDays(iteration),
            AggregationDuration.oneWeek => startDateTime.AddDays(7 * iteration),
            AggregationDuration.oneMonth => startDateTime.AddMonths(iteration),
            _ => startDateTime,
        };

        foreach(var valueType in machine.MachineValueTypesToCheck)
        {
            response.AggregatedMachineDatas.Add(await GetSingleAggregatedMachineData(request.MachineId,
                request.AggregationDuration, valueType.ValueTypeToCheck, startDateTime));
        }
        return response;
    }

    public async Task<List<AggregatedMachineDatasForMachineResponse>> GetLatestAggregatedMachineDatasForEveryMachine()
    {
        List<AggregatedMachineDatasForMachineResponse> response = [];
        foreach(var machine in await machinesRepository.GetMachinesForUser())
        {
            response.Add(await GetLatestAggregatedMachineDatasForMachine(machine.Id));
        }
        return response;
    }

    public async Task<AggregatedMachineDatasForMachineResponse?> GetLatestAggregatedMachineDatasForMachine
        (Guid machineId)
    {
        return await GetAggregatedMachineDatasForMachine(new()
        {
            AggregationDateTime = DateTime.UtcNow.AddMinutes(-2),
            AggregationDuration = AggregationDuration.twoMinutes,
            HowMany = 1,
            MachineId = machineId
        });
    }

    private async Task<AggregatedMachineDataResponse?> GetSingleAggregatedMachineData(Guid machineId, 
        AggregationDuration aggregationDuration, MachineDataValueType valueType, DateTime startDateTime)
    {
        var cacheKey = $"aggregated/{machineId}/{startDateTime.ToString(GlobalConstants
            .AGGREGATED_MACHINE_DATA_DATE_TIME_FORMAT)}/{aggregationDuration}/{valueType}";

        var cacheResult = await distributedCache.GetStringAsync(cacheKey);
        if(cacheResult is not null)
        {
            return JsonSerializer.Deserialize<AggregatedMachineDataResponse>(cacheResult);
        }

        var aggregatedMachineData = await aggregatedMachineDatasRepository.GetAggregatedMachineData
            (startDateTime, aggregationDuration, machineId, valueType);
        if(aggregatedMachineData is not null)
        {
            var responseFromDatabase = aggregatedMachineData.ToResponse();
            await SaveInCache(responseFromDatabase, cacheKey);
            return responseFromDatabase;
        }

        aggregatedMachineData = await AggregateMachineData(machineId, aggregationDuration, valueType, startDateTime);
        if(aggregatedMachineData is null)
        {
            return null;
        }
        
        await aggregatedMachineDatasRepository.AddAggregatedMachineData(aggregatedMachineData);
        var response = aggregatedMachineData.ToResponse();
        await SaveInCache(response, cacheKey);
        return response;
    }

    private bool IsDateTimeCorrectForAggregation(ref DateTime startDateTime, AggregationDuration aggregationDuration,
        int howMany)
    {
        return aggregationDuration switch
        {
            AggregationDuration.twoMinutes => startDateTime.AddMinutes(howMany * 2) <= DateTime.UtcNow,
            AggregationDuration.tenMinutes => startDateTime.AddMinutes(howMany * 10) <= DateTime.UtcNow,
            AggregationDuration.oneHour => startDateTime.AddHours(howMany) <= DateTime.UtcNow,
            AggregationDuration.oneDay => startDateTime.AddDays(howMany) <= DateTime.UtcNow,
            AggregationDuration.oneWeek => startDateTime.AddDays(howMany * 7) <= DateTime.UtcNow,
            AggregationDuration.oneMonth => startDateTime.AddMonths(howMany) <= DateTime.UtcNow,
            _ => false
        };
    }

    private async Task SaveInCache(AggregatedMachineDataResponse aggregatedMachineDataResponse,
        string cacheKey)
    {
        await distributedCache.SetStringAsync(cacheKey, JsonSerializer.Serialize(aggregatedMachineDataResponse),
            new DistributedCacheEntryOptions()
            {
                SlidingExpiration = TimeSpan.FromHours(24)
            });
    }
}