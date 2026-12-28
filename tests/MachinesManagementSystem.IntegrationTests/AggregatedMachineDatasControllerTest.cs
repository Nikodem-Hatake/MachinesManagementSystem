using AutoFixture;
using FluentAssertions;
using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.IntegrationTests.Base;
using MachinesManagementSystem.Shared;
using MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;
using MachinesManagementSystem.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace MachinesManagementSystem.IntegrationTests;

public class AggregatedMachineDatasControllerTest(WebAPIApplicationFactory webAPIApplicationFactory)
    : BaseIntegrationTest(webAPIApplicationFactory)
{
    private async Task<Guid> AddMachine()
    {
        var machine = _fixture.Build<Machine>()
            .With(x => x.ConnectionStatus, ConnectionStatus.disconnected)
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .With(x => x.MachineValueTypesToCheck, value: null)
            .With(x => x.Name, _faker.Person.FirstName)
            .Create();

        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        await dbContext.Machines.AddAsync(machine);
        await dbContext.SaveChangesAsync();
        return machine.Id;
    }

    private async Task<List<MachineData>> AddMachineDatas(Guid machineId, Guid machineValueTypeToCheckId,
        DateTime collectedAtDate)
    {
        var machineDatas = _fixture.Build<MachineData>()
            .With(x => x.CollectedAtDate, collectedAtDate)
            .With(x => x.MachineId, machineId)
            .With(x => x.MachineValueTypeToCheckId, machineValueTypeToCheckId)
            .CreateMany()
            .ToList();

        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        await dbContext.MachineDatas.AddRangeAsync(machineDatas);
        await dbContext.SaveChangesAsync();
        return machineDatas;
    }

    private async Task<Guid> AddMachineDataValueTypeToCheck(Guid machineId)
    {
        var machineDataValueTypeToCheck = _fixture.Build<MachineDataValueTypeToCheck>()
            .With(x => x.MachineId, machineId)
            .With(x => x.MinValue, 1)
            .With(x => x.MaxValue, 10)
            .Create();

        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        await dbContext.MachineDataValueTypesToCheck.AddAsync(machineDataValueTypeToCheck);
        await dbContext.SaveChangesAsync();
        return machineDataValueTypeToCheck.Id;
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
        (AggregationDuration duration)
    {
        var collectedAtDateTime = duration switch
        {
            AggregationDuration.twoMinutes => DateTime.UtcNow.AddMinutes(-2),
            AggregationDuration.tenMinutes => DateTime.UtcNow.AddMinutes(-10),
            AggregationDuration.oneHour => DateTime.UtcNow.AddHours(-1),
            AggregationDuration.oneDay => DateTime.UtcNow.AddDays(-1),
            AggregationDuration.oneWeek => DateTime.UtcNow.AddDays(-7),
            AggregationDuration.oneMonth => DateTime.UtcNow.AddMonths(-1),
            _ => DateTime.UtcNow
        };
        var machineId = await AddMachine();
        var machineDataValueTypeToCheckId = await AddMachineDataValueTypeToCheck(machineId);
        var machineDatas = await AddMachineDatas(machineId, machineDataValueTypeToCheckId, collectedAtDateTime);
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/aggregatedMachineDatas/{machineId}/{
            collectedAtDateTime.ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            duration}/{1}");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var aggregatedMachineDatas = await response.Content.ReadFromJsonAsync
            <AggregatedMachineDatasForMachineResponse>();
        aggregatedMachineDatas.Should().NotBeNull();
        aggregatedMachineDatas.MachineId.Should().Be(machineId);
        aggregatedMachineDatas.AggregatedMachineDatasForDateTimes.Count.Should().Be(1);
        aggregatedMachineDatas.AggregatedMachineDatasForDateTimes[0].AggregatedMachineDatas.Count.Should().Be(1);
        aggregatedMachineDatas.AggregatedMachineDatasForDateTimes[0].AggregatedMachineDatas[0]
            .MachineValueTypeToCheckId.Should().Be(machineDataValueTypeToCheckId);
        aggregatedMachineDatas.AggregatedMachineDatasForDateTimes[0].AggregatedMachineDatas[0]
            .Min.Should().BeApproximately(machineDatas.Min(x => x.Value), 1);
        aggregatedMachineDatas.AggregatedMachineDatasForDateTimes[0].AggregatedMachineDatas[0]
            .Max.Should().BeApproximately(machineDatas.Max(x => x.Value), 1);
        aggregatedMachineDatas.AggregatedMachineDatasForDateTimes[0].AggregatedMachineDatas[0]
            .Avg.Should().BeApproximately(machineDatas.Average(x => x.Value), 1);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        (await dbContext.AggregatedMachineDatas.AnyAsync(x => x.MachineId == machineId 
            && x.MachineValueTypeToCheckId == machineDataValueTypeToCheckId)).Should().BeTrue();
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnBadRequestForTooSmallHowManyValue()
    {
        var collectedAtDateTime = DateTime.UtcNow.AddMinutes(-2);
        var machineId = await AddMachine();
        var machineDataValueTypeToCheckId = await AddMachineDataValueTypeToCheck(machineId);
        var machineDatas = await AddMachineDatas(machineId, machineDataValueTypeToCheckId, collectedAtDateTime);
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/aggregatedMachineDatas/{machineId}/{
            collectedAtDateTime.ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            AggregationDuration.twoMinutes}/{0}");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnBadRequestForTooBigHowManyValue()
    {
        var collectedAtDateTime = DateTime.UtcNow.AddMinutes(-2);
        var machineId = await AddMachine();
        var machineDataValueTypeToCheckId = await AddMachineDataValueTypeToCheck(machineId);
        var machineDatas = await AddMachineDatas(machineId, machineDataValueTypeToCheckId, collectedAtDateTime);
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/aggregatedMachineDatas/{machineId}/{
            collectedAtDateTime.ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            AggregationDuration.twoMinutes}/{101}");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnBadRequestForHowManyValueTooBigForStartDateTime()
    {
        var collectedAtDateTime = DateTime.UtcNow.AddMinutes(-2);
        var machineId = await AddMachine();
        var machineDataValueTypeToCheckId = await AddMachineDataValueTypeToCheck(machineId);
        var machineDatas = await AddMachineDatas(machineId, machineDataValueTypeToCheckId, collectedAtDateTime);
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/aggregatedMachineDatas/{machineId}/{
            collectedAtDateTime.ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            AggregationDuration.twoMinutes}/{3}");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnBadRequestForInvalidAggregationDurationValue()
    {
        var collectedAtDateTime = DateTime.UtcNow.AddMinutes(-2);
        var machineId = await AddMachine();
        var machineDataValueTypeToCheckId = await AddMachineDataValueTypeToCheck(machineId);
        var machineDatas = await AddMachineDatas(machineId, machineDataValueTypeToCheckId, collectedAtDateTime);
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/aggregatedMachineDatas/{machineId}/{
            collectedAtDateTime.ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            -1}/{1}");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnBadRequestForInvalidStartDateValue()
    {
        var collectedAtDateTime = DateTime.UtcNow.AddMinutes(2);
        var machineId = await AddMachine();
        var machineDataValueTypeToCheckId = await AddMachineDataValueTypeToCheck(machineId);
        var machineDatas = await AddMachineDatas(machineId, machineDataValueTypeToCheckId, collectedAtDateTime);
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/aggregatedMachineDatas/{machineId}/{
            collectedAtDateTime.ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            AggregationDuration.twoMinutes}/{1}");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnBadRequestForInvalidMachineId()
    {
        var collectedAtDateTime = DateTime.UtcNow.AddMinutes(-2);
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/aggregatedMachineDatas/{Guid.NewGuid()}/{
            collectedAtDateTime.ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            AggregationDuration.twoMinutes}/{1}");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/aggregatedMachineDatas/{Guid.NewGuid()}/{
            DateTime.UtcNow.ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            AggregationDuration.twoMinutes}/{1}");
        request.Headers.Authorization = new("Bearer", _fixture.Create<string>());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnUnauthorizedStatusCodeForNotSendingJWTToken()
    {
        var response = await _client.GetAsync($"/api/aggregatedMachineDatas/{Guid.NewGuid()}/{
            DateTime.UtcNow.ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            AggregationDuration.twoMinutes}/{1}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
}