using MachinesManagementSystem.Core.Helpers;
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
        AggregationDuration aggregationDuration, Guid valueTypeId, DateTime startDateTime)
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
            endDateTime, machineId, valueTypeId);
        if(machineDatas.Count == 0)
        {
            return null;
        }

        return new()
        {
            AggregationDateTime = startDateTime,
            AggregationDuration = aggregationDuration,
            Avg = machineDatas.Average(x => x.Value),
            Id = Guid.NewGuid(),
            MachineId = machineId,
            MachineValueTypeToCheckId = valueTypeId,
            Max = machineDatas.Max(x => x.Value),
            Min = machineDatas.Min(x => x.Value)
        };
    }

    private void ClearDateTimeUnnecessaryValues(ref DateTime startDateTime, AggregationDuration duration)
    {
        startDateTime = DateTime.ParseExact(startDateTime.ToString(GlobalConstants.
            AGGREGATED_MACHINE_DATA_DATE_TIME_FORMAT), GlobalConstants
            .AGGREGATED_MACHINE_DATA_DATE_TIME_FORMAT, null);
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
        if(!ValidationHelper.IsObjectValid(request))
        {
            return null;
        }

        var startDateTime = request.AggregationDateTime.Value;
        ClearDateTimeUnnecessaryValues(ref startDateTime, request.AggregationDuration.Value);
        if(!IsDateTimeCorrectForAggregation(ref startDateTime, request.AggregationDuration.Value, 
            request.HowMany.Value))
        {
            return null;
        }

        var machine = await machinesRepository.GetMachine(request.MachineId.Value);
        if(machine is null)
        {
            return null;
        }

        AggregatedMachineDatasForMachineResponse response = new()
        {
            AggregatedMachineDatasForDateTimes = [],
            MachineId = machine.Id
        };

        for(int i = 0; i < request.HowMany; ++i)
        {
            response.AggregatedMachineDatasForDateTimes.Add(await 
                GetAggregatedMachineDatasForMachineForEveryValueType
                (request, machine, startDateTime, i));
        }
        return response;
    }

    private async Task<AggregatedMachineDataForDateTimeResponse> GetAggregatedMachineDatasForMachineForEveryValueType
        (AggregatedMachineDatasForMachineRequest request, Machine machine, DateTime startDateTime, int iteration)
    {
        startDateTime = GetNextDateTime(ref startDateTime, request.AggregationDuration.Value, iteration);

        var cacheKey = $"aggregated/{machine.Id}/{startDateTime.ToString(GlobalConstants
            .AGGREGATED_MACHINE_DATA_DATE_TIME_FORMAT)}/{request.AggregationDuration}";
        var cacheResult = await distributedCache.GetStringAsync(cacheKey);
        if(cacheResult is not null)
        {
            return JsonSerializer.Deserialize<AggregatedMachineDataForDateTimeResponse>(cacheResult);
        }

        AggregatedMachineDataForDateTimeResponse response = new()
        {
            AggregatedMachineDatas = [],
            AggregationDateTime = startDateTime
        };

        foreach(var valueType in machine.MachineValueTypesToCheck)
        {
            var aggregatedMachineData = await GetSingleAggregatedMachineData(request.MachineId.Value,
                request.AggregationDuration.Value, valueType.Id, startDateTime);
            if(aggregatedMachineData is not null)
            {
                response.AggregatedMachineDatas.Add(aggregatedMachineData);
            }
        }
        await SaveInCache(response, cacheKey);
        return response;
    }

    public async Task GetLatestAggregatedMachineDatasForEveryMachine()
    {
        foreach(var machine in await machinesRepository.GetMachinesForUser())
        {
            await GetLatestAggregatedMachineDatasForMachine(machine.Id);
        }
    }

    public async Task GetLatestAggregatedMachineDatasForMachine(Guid machineId)
    {
        await GetAggregatedMachineDatasForMachine(new()
        {
            AggregationDateTime = DateTime.UtcNow.AddMinutes(-2),
            AggregationDuration = AggregationDuration.twoMinutes,
            HowMany = 1,
            MachineId = machineId
        });
    }

    private DateTime GetNextDateTime(ref DateTime startDateTime, AggregationDuration aggregationDuration, 
        int iteration)
    {
        return aggregationDuration switch
        {
            AggregationDuration.twoMinutes => startDateTime.AddMinutes(2 * iteration),
            AggregationDuration.tenMinutes => startDateTime.AddMinutes(10 * iteration),
            AggregationDuration.oneHour => startDateTime.AddHours(iteration),
            AggregationDuration.oneDay => startDateTime.AddDays(iteration),
            AggregationDuration.oneWeek => startDateTime.AddDays(7 * iteration),
            AggregationDuration.oneMonth => startDateTime.AddMonths(iteration),
            _ => startDateTime,
        };
    }

    private async Task<AggregatedMachineDataResponse?> GetSingleAggregatedMachineData(Guid machineId, 
        AggregationDuration aggregationDuration, Guid valueTypeId, DateTime startDateTime)
    {
        var aggregatedMachineData = await aggregatedMachineDatasRepository.GetAggregatedMachineData
            (startDateTime, aggregationDuration, machineId, valueTypeId);
        if(aggregatedMachineData is not null)
        {
            var responseFromDatabase = aggregatedMachineData.ToResponse();
            return responseFromDatabase;
        }

        aggregatedMachineData = await AggregateMachineData(machineId, aggregationDuration, valueTypeId, 
            startDateTime);
        if(aggregatedMachineData is null)
        {
            return null;
        }
        
        await aggregatedMachineDatasRepository.AddAggregatedMachineData(aggregatedMachineData);
        var response = aggregatedMachineData.ToResponse();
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

    private async Task SaveInCache(AggregatedMachineDataForDateTimeResponse aggregatedMachineDataResponse,
        string cacheKey)
    {
        await distributedCache.SetStringAsync(cacheKey, JsonSerializer.Serialize(aggregatedMachineDataResponse),
            new DistributedCacheEntryOptions()
            {
                SlidingExpiration = TimeSpan.FromHours(24)
            });
    }
}