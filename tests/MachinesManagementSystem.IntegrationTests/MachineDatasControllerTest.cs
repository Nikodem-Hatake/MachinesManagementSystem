using AutoFixture;
using FluentAssertions;
using MachinesManagementSystem.IntegrationTests.Base;
using MachinesManagementSystem.Shared;
using MachinesManagementSystem.Shared.DTO.MachineDatas;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace MachinesManagementSystem.IntegrationTests;

public class MachineDatasControllerTest(WebAPIApplicationFactory webAPIApplicationFactory)
    : BaseIntegrationTest(webAPIApplicationFactory)
{
    #region PostMachineData

    [Fact]
    public async Task PostMachineDataShouldAddMachineDataForCorrectRequest()
    {
        var machineId = await AddMachine();
        var machineValueTypeToCheckId = await AddMachineDataValueTypeToCheck(machineId);
        var machineDataAddRequest = _fixture.Build<MachineDataAddRequest>()
            .With(x => x.MachineId, machineId)
            .With(x => x.MachineValueTypeToCheckId, machineValueTypeToCheckId)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machineDatas");
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, _validAPIKey);
        request.Content = JsonContent.Create(machineDataAddRequest);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineDataInDatabase = await dbContext.MachineDatas.FirstOrDefaultAsync
            (x => x.MachineId == machineId && x.MachineValueTypeToCheckId == machineValueTypeToCheckId);
        machineDataInDatabase.Should().NotBeNull();
        machineDataInDatabase.CollectedAtDate.Should().BeCloseTo(machineDataAddRequest.CollectedAtDate,
            TimeSpan.FromMinutes(6));
        machineDataInDatabase.Value.Should().BeApproximately(machineDataAddRequest.Value, 2);
    }

    [Fact]
    public async Task PostMachineDataShouldReturnUnsupportedMediaTypeStatusCodeForNullRequestBody()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machineDatas");
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, _validAPIKey);
        request.Content = null;

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.UnsupportedMediaType);
    }

    [Fact]
    public async Task PostMachineDataShouldReturnUnauthorizedStatusCodeForInvalidAPIKey()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machineDatas");
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, _fixture.Create<string>());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PostMachineDataShouldReturnUnauthorizedStatusCodeForNotSendingAPIKey()
    {
        var response = await _client.PostAsync("/api/machineDatas", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
}