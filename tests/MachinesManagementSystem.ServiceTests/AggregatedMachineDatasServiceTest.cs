using AutoFixture;
using FluentAssertions;
using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Core.Services;
using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.RepositoryContracts;
using MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;
using MachinesManagementSystem.Shared.Enums;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Moq;
using System.Text;
using System.Text.Json;

namespace MachinesManagementSystem.ServiceTests;

public class AggregatedMachineDatasServiceTest
{
    private Mock<IAggregatedMachineDatasRepository> _aggregatedMachineDatasRepositoryMock = new();
    private IAggregatedMachineDatasService _aggregatedMachineDatasService;
    private Mock<IDistributedCache> _distributedCacheMock = new();
    private Fixture _fixture = new();
    private Mock<IMachineDatasRepository> _machineDatasRepositoryMock = new();
    private Mock<IMachinesRepository> _machinesRepositoryMock = new();

    public AggregatedMachineDatasServiceTest()
    {
        _aggregatedMachineDatasService = new AggregatedMachineDatasService(_aggregatedMachineDatasRepositoryMock
            .Object, _machineDatasRepositoryMock.Object, _machinesRepositoryMock.Object,
            _distributedCacheMock.Object, new Mock<ILogger<AggregatedMachineDatasService>>().Object);
    }

    #region GetAggregatedMachineDatasForMachine

    [InlineData(AggregationDuration.twoMinutes)]
    [InlineData(AggregationDuration.tenMinutes)]
    [InlineData(AggregationDuration.oneHour)]
    [InlineData(AggregationDuration.oneDay)]
    [InlineData(AggregationDuration.oneWeek)]
    [InlineData(AggregationDuration.oneMonth)]
    [Theory]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnAggregatedMachineDatasForCorrectRequest
        (AggregationDuration aggregationDuration)
    {
        var aggregationDateTime = aggregationDuration switch
        {
            AggregationDuration.twoMinutes => DateTime.UtcNow.AddMinutes(-2),
            AggregationDuration.tenMinutes => DateTime.UtcNow.AddMinutes(-10),
            AggregationDuration.oneHour => DateTime.UtcNow.AddHours(-1),
            AggregationDuration.oneDay => DateTime.UtcNow.AddDays(-1),
            AggregationDuration.oneWeek => DateTime.UtcNow.AddDays(-7),
            AggregationDuration.oneMonth => DateTime.UtcNow.AddMonths(-1),
            _ => DateTime.UtcNow
        };
        var machine = _fixture.Build<Machine>()
            .With(x => x.MachineValueTypesToCheck, value: new List<MachineDataValueTypeToCheck>()
            { _fixture.Create<MachineDataValueTypeToCheck>() })
            .Create();
        var machineDatas = _fixture.Build<MachineData>()
            .With(x => x.MachineId, machine.Id)
            .With(x => x.MachineValueTypeToCheckId, machine.MachineValueTypesToCheck.First().Id)
            .CreateMany(100)
            .ToList();
        var request = _fixture.Build<AggregatedMachineDatasForMachineRequest>()
            .With(x => x.AggregationDateTime, aggregationDateTime)
            .With(x => x.AggregationDuration, aggregationDuration)
            .With(x => x.HowMany, 1)
            .With(x => x.MachineId, machine.Id)
            .Create();
        _aggregatedMachineDatasRepositoryMock.Setup(x => x.GetAggregatedMachineData(It.IsAny<DateTime>(),
            It.IsAny<AggregationDuration>(), It.IsAny<Guid>(), It.IsAny<Guid>()))
            .ReturnsAsync(value: null);
        _distributedCacheMock.Setup(x => x.GetAsync(It.IsAny<string>()))
            .ReturnsAsync(value: null);
        _machineDatasRepositoryMock.Setup(x => x.GetMachineDatasForAggregation(It.IsAny<DateTime>(),
            It.IsAny<DateTime>(), It.IsAny<Guid>(), It.IsAny<Guid>()))
            .ReturnsAsync(machineDatas);
        _machinesRepositoryMock.Setup(x => x.GetMachine(It.IsAny<Guid>()))
            .ReturnsAsync(machine);

        var result = await _aggregatedMachineDatasService.GetAggregatedMachineDatasForMachine(request);

        result.Should().NotBeNull();
        result.MachineId.Should().Be(machine.Id);
        result.AggregatedMachineDatasForDateTimes.Count.Should().Be(1);
        foreach(var aggregatedMachineData in result.AggregatedMachineDatasForDateTimes[0]
            .AggregatedMachineDatas)
        {
            aggregatedMachineData.Avg.Should().Be(machineDatas.Where(x => x.MachineValueTypeToCheckId
                == aggregatedMachineData.MachineValueTypeToCheckId)
                .Average(x => x.Value));
            aggregatedMachineData.Max.Should().Be(machineDatas.Where(x => x.MachineValueTypeToCheckId
                == aggregatedMachineData.MachineValueTypeToCheckId)
                .Max(x => x.Value));
            aggregatedMachineData.Min.Should().Be(machineDatas.Where(x => x.MachineValueTypeToCheckId
                == aggregatedMachineData.MachineValueTypeToCheckId)
                .Min(x => x.Value));
        }
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnResultFromCacheWhenItsFoundThere()
    {
        var expectedResult = _fixture.Create<AggregatedMachineDataForDateTimeResponse>();
        var request = _fixture.Build<AggregatedMachineDatasForMachineRequest>()
            .With(x => x.AggregationDateTime, DateTime.UtcNow.AddMinutes(-2))
            .With(x => x.AggregationDuration, AggregationDuration.twoMinutes)
            .With(x => x.HowMany, 1)
            .Create();
        _distributedCacheMock.Setup(x => x.GetAsync(It.IsAny<string>()))
            .ReturnsAsync(value: Encoding.UTF8.GetBytes(JsonSerializer.Serialize(expectedResult)));
        _machinesRepositoryMock.Setup(x => x.GetMachine(It.IsAny<Guid>()))
            .ReturnsAsync(_fixture.Create<Machine>());

        var result = await _aggregatedMachineDatasService.GetAggregatedMachineDatasForMachine(request);

        result.Should().NotBeNull();
        result.AggregatedMachineDatasForDateTimes.Count.Should().Be(1);
        result.AggregatedMachineDatasForDateTimes[0].Should().BeEquivalentTo(expectedResult);
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnResultFromRepositoryWhenItsFoundThere()
    {
        var expectedResult = _fixture.Create<AggregatedMachineData>();
        var request = _fixture.Build<AggregatedMachineDatasForMachineRequest>()
            .With(x => x.AggregationDateTime, DateTime.UtcNow.AddMinutes(-2))
            .With(x => x.AggregationDuration, AggregationDuration.twoMinutes)
            .With(x => x.HowMany, 1)
            .Create();
        _aggregatedMachineDatasRepositoryMock.Setup(x => x.GetAggregatedMachineData(It.IsAny<DateTime>(),
            It.IsAny<AggregationDuration>(), It.IsAny<Guid>(), It.IsAny<Guid>()))
            .ReturnsAsync(expectedResult);
        _distributedCacheMock.Setup(x => x.GetAsync(It.IsAny<string>()))
            .ReturnsAsync(value: null);
        _machinesRepositoryMock.Setup(x => x.GetMachine(It.IsAny<Guid>()))
            .ReturnsAsync(_fixture.Build<Machine>()
            .With(x => x.MachineValueTypesToCheck, new List<MachineDataValueTypeToCheck>()
            {
                _fixture.Create<MachineDataValueTypeToCheck>()
            })
            .Create());

        var result = await _aggregatedMachineDatasService.GetAggregatedMachineDatasForMachine(request);

        result.Should().NotBeNull();
        result.AggregatedMachineDatasForDateTimes.Count.Should().Be(1);
        result.AggregatedMachineDatasForDateTimes[0].AggregatedMachineDatas.Count.Should().Be(1);
        result.AggregatedMachineDatasForDateTimes[0].AggregatedMachineDatas[0].Should()
            .BeEquivalentTo(expectedResult.ToResponse());
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnNullForInvalidMachineId()
    {
        var request = _fixture.Build<AggregatedMachineDatasForMachineRequest>()
            .With(x => x.AggregationDateTime, DateTime.UtcNow.AddMinutes(-2))
            .With(x => x.AggregationDuration, AggregationDuration.twoMinutes)
            .With(x => x.HowMany, 1)
            .Create();
        _machinesRepositoryMock.Setup(x => x.GetMachine(It.IsAny<Guid>()))
            .ReturnsAsync(value: null);

        var result = await _aggregatedMachineDatasService.GetAggregatedMachineDatasForMachine(request);

        result.Should().BeNull();
    }

    [InlineData(AggregationDuration.twoMinutes)]
    [InlineData(AggregationDuration.tenMinutes)]
    [InlineData(AggregationDuration.oneHour)]
    [InlineData(AggregationDuration.oneDay)]
    [InlineData(AggregationDuration.oneWeek)]
    [InlineData(AggregationDuration.oneMonth)]
    [Theory]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnNullForInvalidDateTime
        (AggregationDuration duration)
    {
        var request = _fixture.Build<AggregatedMachineDatasForMachineRequest>()
            .With(x => x.AggregationDateTime, duration switch
            {
                AggregationDuration.twoMinutes => DateTime.UtcNow.AddMinutes(2),
                AggregationDuration.tenMinutes => DateTime.UtcNow.AddMinutes(10),
                AggregationDuration.oneHour => DateTime.UtcNow.AddHours(1),
                AggregationDuration.oneDay => DateTime.UtcNow.AddDays(1),
                AggregationDuration.oneWeek => DateTime.UtcNow.AddDays(7),
                AggregationDuration.oneMonth => DateTime.UtcNow.AddMonths(1),
                _ => DateTime.UtcNow
            })
            .With(x => x.AggregationDuration, AggregationDuration.twoMinutes)
            .With(x => x.HowMany, 1)
            .Create();

        var result = await _aggregatedMachineDatasService.GetAggregatedMachineDatasForMachine(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnNullForInvalidAggregationDurationValue()
    {
        var request = _fixture.Build<AggregatedMachineDatasForMachineRequest>()
            .With(x => x.AggregationDateTime, DateTime.UtcNow.AddMinutes(-2))
            .With(x => x.AggregationDuration, (AggregationDuration)(-1))
            .With(x => x.HowMany, 1)
            .Create();

        var result = await _aggregatedMachineDatasService.GetAggregatedMachineDatasForMachine(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnNullForTooSmallHowManyValue()
    {
        var request = _fixture.Build<AggregatedMachineDatasForMachineRequest>()
            .With(x => x.AggregationDateTime, DateTime.UtcNow.AddMinutes(-2))
            .With(x => x.AggregationDuration, AggregationDuration.twoMinutes)
            .With(x => x.HowMany, 0)
            .Create();

        var result = await _aggregatedMachineDatasService.GetAggregatedMachineDatasForMachine(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnNullForTooBigHowManyValue()
    {
        var request = _fixture.Build<AggregatedMachineDatasForMachineRequest>()
            .With(x => x.AggregationDateTime, DateTime.UtcNow.AddMinutes(-2))
            .With(x => x.AggregationDuration, AggregationDuration.twoMinutes)
            .With(x => x.HowMany, 101)
            .Create();

        var result = await _aggregatedMachineDatasService.GetAggregatedMachineDatasForMachine(request);

        result.Should().BeNull();
    }

    #endregion
}