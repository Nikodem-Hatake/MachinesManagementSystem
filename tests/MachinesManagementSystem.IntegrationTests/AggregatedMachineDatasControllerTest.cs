using AutoFixture;
using FluentAssertions;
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
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/aggregatedMachineDatas/{await AddMachine()}/{
            DateTime.UtcNow.AddMinutes(-2).ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            AggregationDuration.twoMinutes}/{0}");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnBadRequestForTooBigHowManyValue()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/aggregatedMachineDatas/{await AddMachine()}/{
            DateTime.UtcNow.AddMinutes(-2).ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            AggregationDuration.twoMinutes}/{101}");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnBadRequestForHowManyValueTooBigForStartDateTime()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/aggregatedMachineDatas/{await AddMachine()}/{
            DateTime.UtcNow.AddMinutes(-2).ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            AggregationDuration.twoMinutes}/{3}");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnBadRequestForInvalidAggregationDurationValue()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/aggregatedMachineDatas/{await AddMachine()}/{
            DateTime.UtcNow.AddMinutes(-2).ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            -1}/{1}");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnBadRequestForInvalidStartDateValue()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/aggregatedMachineDatas/{await AddMachine()}/{
            DateTime.UtcNow.AddMinutes(2).ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            AggregationDuration.twoMinutes}/{1}");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnBadRequestForInvalidMachineId()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/aggregatedMachineDatas/{Guid.NewGuid()}/{
            DateTime.UtcNow.AddMinutes(-2).ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            AggregationDuration.twoMinutes}/{1}");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/aggregatedMachineDatas/{await AddMachine()}/{
            DateTime.UtcNow.AddMinutes(-2).ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            AggregationDuration.twoMinutes}/{1}");
        request.Headers.Authorization = new("Bearer", _fixture.Create<string>());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetAggregatedMachineDatasForMachineShouldReturnUnauthorizedStatusCodeForNotSendingJWTToken()
    {
        var response = await _client.GetAsync($"/api/aggregatedMachineDatas/{await AddMachine()}/{
            DateTime.UtcNow.AddMinutes(-2).ToString(GlobalConstants.DATE_TIME_FORMAT_TO_SEND_IN_HTTP_REQUEST)}/{
            AggregationDuration.twoMinutes}/{1}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
    #region GetLatestAggregatedMachineDatasForMachinesForService

    [Fact]
    public async Task GetLatestAggregatedMachineDatasForMachinesForServiceShouldAggregateLatestMachineDatasForValidRequest()
    {
        //Waiting for available date time for request
        if(DateTime.UtcNow.Minute % 2 == 1 && (DateTime.UtcNow.Date.AddMinutes(1) - DateTime.UtcNow)
            .TotalSeconds <= 5)
        {
            await Task.Delay(5000);
        }
        var machineId = await AddMachine();
        var machineValueTypeToCheckId = await AddMachineDataValueTypeToCheck(machineId);
        var machineDatas = await AddMachineDatas(machineId, machineValueTypeToCheckId, 
            DateTime.UtcNow.AddMinutes(-2));
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/aggregatedMachineDatas/latest/forService");
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, _validAPIKey);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var aggregatedMachineDataFromDatabase = await dbContext.AggregatedMachineDatas.FirstOrDefaultAsync
            (x => x.MachineId == machineId && x.MachineValueTypeToCheckId == machineValueTypeToCheckId);
        aggregatedMachineDataFromDatabase.Should().NotBeNull();
        aggregatedMachineDataFromDatabase.AggregationDateTime.Should().BeCloseTo(DateTime.UtcNow,
            TimeSpan.FromMinutes(4));
        aggregatedMachineDataFromDatabase.Min.Should().BeApproximately(machineDatas.Min(x => x.Value), 1);
        aggregatedMachineDataFromDatabase.Max.Should().BeApproximately(machineDatas.Max(x => x.Value), 1);
        aggregatedMachineDataFromDatabase.Avg.Should().BeApproximately(machineDatas.Average(x => x.Value), 1);
        aggregatedMachineDataFromDatabase.AggregationDuration.Should().Be(AggregationDuration.twoMinutes);
    }

    [Fact]
    public async Task GetLatestAggregatedMachineDatasForMachinesForServiceShouldReturnUnauthorizedStatusCodeForInvalidAPIKey()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/aggregatedMachineDatas/latest/forService");
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, _fixture.Create<string>());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetLatestAggregatedMachineDatasForMachinesForServiceShouldReturnUnauthorizedStatusCodeForNotSendingAPIKey()
    {
        var response = await _client.GetAsync("/api/aggregatedMachineDatas/latest/forService");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
}