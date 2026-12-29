using AutoFixture;
using FluentAssertions;
using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.IntegrationTests.Base;
using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Reflection.PortableExecutable;

namespace MachinesManagementSystem.IntegrationTests;

public class MachineDataValueTypesToCheckControllerTest(WebAPIApplicationFactory webAPIApplicationFactory)
    : BaseIntegrationTest(webAPIApplicationFactory)
{
    #region DeleteMachineDataValueTypeToCheck

    [Fact]
    public async Task DeleteMachineDataValueTypeToCheckShouldDeleteMachineDataValueTypeToCheckForCorrectRequest()
    {
        var machineDataValueTypeToCheckId = await AddMachineDataValueTypeToCheck(await AddMachine());
        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/machineDataValueTypesToCheck");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(_fixture.Build<MachineDataValueTypeToCheckRemoveRequest>()
            .With(x => x.MachineDataValueTypeToCheckId, machineDataValueTypeToCheckId)
            .Create());

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineDataValueTypeToCheckInDatabase = await dbContext.MachineDataValueTypesToCheck
            .FirstOrDefaultAsync(x => x.Id == machineDataValueTypeToCheckId);
        machineDataValueTypeToCheckInDatabase.Should().BeNull();
    }

    [Fact]
    public async Task DeleteMachineDataValueTypeToCheckShouldReturnBadRequestStatusCodeForInvalidMachineDataValueTypeToCheckId()
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/machineDataValueTypesToCheck");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(_fixture.Create<MachineDataValueTypeToCheckRemoveRequest>());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteMachineDataValueTypeToCheckShouldReturnUnsupportedMediaTypeStatusCodeForNullRequestBody()
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/machineDataValueTypesToCheck");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = null;

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.UnsupportedMediaType);
    }

    [Fact]
    public async Task DeleteMachineDataValueTypeToCheckShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/machineDataValueTypesToCheck");
        request.Headers.Authorization = new("Bearer", _fixture.Create<string>());
        request.Content = JsonContent.Create(_fixture.Create<MachineDataValueTypeToCheckRemoveRequest>());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task DeleteMachineDataValueTypeToCheckShouldReturnUnauthorizedStatusCodeForNotSendingJWTToken()
    {
        var response = await _client.PostAsJsonAsync("/api/machineDataValueTypesToCheck",
            _fixture.Create<MachineDataValueTypeToCheckRemoveRequest>());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
    #region PostAddMachineDataValueTypeToCheck

    [Fact]
    public async Task PostAddMachineDataValueTypeToCheckShouldAddMachineDataValueTypeToCheckForCorrectRequest()
    {
        var machineId = await AddMachine();
        var machineDataValueTypeToCheckAddRequest = _fixture.Build<MachineDataValueTypeToCheckAddRequest>()
            .With(x => x.MinValue, 1)
            .With(x => x.MaxValue, 10)
            .With(x => x.MachineId, machineId)
            .With(x => x.MachineDataValueTypeToCheckName, _faker.Person.FirstName)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machineDataValueTypesToCheck");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineDataValueTypeToCheckAddRequest);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineDataValueTypeToCheckInDatabase = await dbContext.MachineDataValueTypesToCheck
            .FirstOrDefaultAsync(x => x.MachineId == machineId);
        machineDataValueTypeToCheckInDatabase.Should().NotBeNull();
        machineDataValueTypeToCheckInDatabase.MinValue.Should().BeApproximately
            (machineDataValueTypeToCheckAddRequest.MinValue, 2);
        machineDataValueTypeToCheckInDatabase.MaxValue.Should().BeApproximately
            (machineDataValueTypeToCheckAddRequest.MaxValue, 2);
        machineDataValueTypeToCheckInDatabase.Name.Should().BeEquivalentTo
            (machineDataValueTypeToCheckAddRequest.MachineDataValueTypeToCheckName);
    }

    [Fact]
    public async Task PostAddMachineDataValueTypeToCheckShouldReturnBadRequestStatusCodeForInvalidMachineId()
    {
        var machineDataValueTypeToCheckAddRequest = _fixture.Build<MachineDataValueTypeToCheckAddRequest>()
            .With(x => x.MinValue, 1)
            .With(x => x.MaxValue, 10)
            .With(x => x.MachineDataValueTypeToCheckName, _faker.Person.FirstName)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machineDataValueTypesToCheck");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineDataValueTypeToCheckAddRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostAddMachineDataValueTypeToCheckShouldReturnBadRequestStatusCodeForMinValueGreaterThanMaxValue()
    {
        var machineDataValueTypeToCheckAddRequest = _fixture.Build<MachineDataValueTypeToCheckAddRequest>()
            .With(x => x.MachineId, await AddMachine())
            .With(x => x.MinValue, 11)
            .With(x => x.MaxValue, 10)
            .With(x => x.MachineDataValueTypeToCheckName, _faker.Person.FirstName)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machineDataValueTypesToCheck");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineDataValueTypeToCheckAddRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostAddMachineDataValueTypeToCheckShouldReturnBadRequestStatusCodeForEmptyMachineDataValueTypeToCheckName()
    {
        var machineDataValueTypeToCheckAddRequest = _fixture.Build<MachineDataValueTypeToCheckAddRequest>()
            .With(x => x.MachineId, await AddMachine())
            .With(x => x.MinValue, 1)
            .With(x => x.MaxValue, 10)
            .With(x => x.MachineDataValueTypeToCheckName, string.Empty)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machineDataValueTypesToCheck");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineDataValueTypeToCheckAddRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostAddMachineDataValueTypeToCheckShouldReturnBadRequestStatusCodeForNullMachineDataValueTypeToCheckName()
    {
        var machineDataValueTypeToCheckAddRequest = _fixture.Build<MachineDataValueTypeToCheckAddRequest>()
            .With(x => x.MachineId, await AddMachine())
            .With(x => x.MinValue, 1)
            .With(x => x.MaxValue, 10)
            .With(x => x.MachineDataValueTypeToCheckName, value: null)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machineDataValueTypesToCheck");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineDataValueTypeToCheckAddRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostAddMachineDataValueTypeToCheckShouldReturnBadRequestStatusCodeForTooLongMachineDataValueTypeToCheckName()
    {
        var machineDataValueTypeToCheckAddRequest = _fixture.Build<MachineDataValueTypeToCheckAddRequest>()
            .With(x => x.MachineId, await AddMachine())
            .With(x => x.MinValue, 1)
            .With(x => x.MaxValue, 10)
            .With(x => x.MachineDataValueTypeToCheckName, new string('a', 1001))
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machineDataValueTypesToCheck");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineDataValueTypeToCheckAddRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostAddMachineDataValueTypeToCheckShouldReturnUnsupportedMediaTypeStatusCodeForNullRequestBody()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machineDataValueTypesToCheck");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = null;

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.UnsupportedMediaType);
    }

    [Fact]
    public async Task PostAddMachineDataValueTypeToCheckShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machineDataValueTypesToCheck");
        request.Headers.Authorization = new("Bearer", _fixture.Create<string>());
        request.Content = JsonContent.Create(_fixture.Create<MachineDataValueTypeToCheckAddRequest>());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PostAddMachineDataValueTypeToCheckShouldReturnUnauthorizedStatusCodeForNotSendingJWTToken()
    {
        var response = await _client.PostAsJsonAsync("/api/machineDataValueTypesToCheck",
            _fixture.Create<MachineDataValueTypeToCheckAddRequest>());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
}