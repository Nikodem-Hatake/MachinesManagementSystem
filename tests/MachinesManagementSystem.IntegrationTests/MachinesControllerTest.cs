using AutoFixture;
using FluentAssertions;
using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.IntegrationTests.Base;
using MachinesManagementSystem.Shared;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace MachinesManagementSystem.IntegrationTests;

[TestCaseOrderer(ordererTypeName: "MachinesManagementSystem.IntegrationTests.Orderers.AlphabeticalOrderer",
    ordererAssemblyName: "MachinesManagementSystem.IntegrationTests")]
public class MachinesControllerTest(WebAPIApplicationFactory webAPIApplicationFactory)
    : BaseIntegrationTest(webAPIApplicationFactory)
{
    #region DeleteMachine

    [Fact]
    public async Task DeleteMachineShouldDeleteMachineForCorrectRequest()
    {
        var machineId = await AddMachine();
        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(_fixture.Build<MachineDeleteRequest>()
            .With(x => x.MachineId, machineId)
            .Create());

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineIdDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Id == machineId);
        machineIdDatabase.Should().BeNull();
    }

    [Fact]
    public async Task DeleteMachineShouldReturnBadRequestStatusCodeForInvalidMachineId()
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(_fixture.Create<MachineDeleteRequest>());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteMachineShouldReturnUnsupportedMediaTypeStatusCodeForNullRequestBody()
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = null;

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.UnsupportedMediaType);
    }

    [Fact]
    public async Task DeleteMachineShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/machines");
        request.Headers.Authorization = new("Bearer", _fixture.Create<string>());
        request.Content = JsonContent.Create(_fixture.Create<MachineDeleteRequest>());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task DeleteMachineShouldReturnUnauthorizedStatusCodeForNotSendingJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, "/api/machines");
        request.Content = JsonContent.Create(_fixture.Create<MachineDeleteRequest>());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
    #region GetMachinesForService

    [Fact]
    public async Task GetMachinesForServiceShouldReturnMachinesForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/machines/forService");
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, _validAPIKey);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var machines = await response.Content.ReadFromJsonAsync<List<MachineForServiceResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machinesFromDatabase = await dbContext.Machines
            .Include(x => x.MachineValueTypesToCheck)
            .ToListAsync();
        machines.Should().BeEquivalentTo(machinesFromDatabase.Select(x => x.ToForServiceResponse()).ToList());
    }

    [Fact]
    public async Task GetMachinesForServiceShouldReturnUnauthorizedStatusCodeForInvalidAPIKey()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/machines/forService");
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, _fixture.Create<string>());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetMachinesForServiceShouldReturnUnauthorizedStatusCodeForNotSendingAPIKey()
    {
        var response = await _client.GetAsync("/api/machines/forService");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
    #region GetMachinesForUser

    [Fact]
    public async Task GetMachinesForUserShouldReturnMachinesForCorrectRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var machines = await response.Content.ReadFromJsonAsync<List<MachineResponse>>();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machinesFromDatabase = await dbContext.Machines
            .Include(x => x.MachineValueTypesToCheck)
            .ToListAsync();
        machines.Should().BeEquivalentTo(machinesFromDatabase.Select(x => x.ToResponse()).ToList());
    }

    [Fact]
    public async Task GetMachinesForUserShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/machines");
        request.Headers.Authorization = new("Bearer", _fixture.Create<string>());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetMachinesForUserShouldReturnUnauthorizedStatusCodeForNotSendingJWTToken()
    {
        var response = await _client.GetAsync("/api/machines");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
    #region PostMachine

    [Fact]
    public async Task PostMachineShouldAddMachineForCorrectRequest()
    {
        var machineAddRequest = _fixture.Build<MachineAddRequest>()
            .With(x => x.MachineName, _faker.Person.FirstName)
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineAddRequest);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineIdDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Name == 
            machineAddRequest.MachineName && x.IpAddress == machineAddRequest.IpAddress);
        machineIdDatabase.Should().NotBeNull();
        machineIdDatabase.ConnectionStatus.Should().Be(ConnectionStatus.disconnected);
    }

    [Fact]
    public async Task PostMachineShouldRetunBadRequestStatusCodeForEmptyMachineNameWithoutAddingMachineToDatabase()
    {
        var machineAddRequest = _fixture.Build<MachineAddRequest>()
            .With(x => x.MachineName, string.Empty)
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineAddRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineIdDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Name ==
            machineAddRequest.MachineName && x.IpAddress == machineAddRequest.IpAddress);
        machineIdDatabase.Should().BeNull();
    }

    [Fact]
    public async Task PostMachineShouldRetunBadRequestStatusCodeForNullMachineNameWithoutAddingMachineToDatabase()
    {
        var machineAddRequest = _fixture.Build<MachineAddRequest>()
            .With(x => x.MachineName, value: null)
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineAddRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineIdDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Name ==
            machineAddRequest.MachineName && x.IpAddress == machineAddRequest.IpAddress);
        machineIdDatabase.Should().BeNull();
    }

    [Fact]
    public async Task PostMachineShouldRetunBadRequestStatusCodeForTooLongMachineNameWithoutAddingMachineToDatabase()
    {
        var machineAddRequest = _fixture.Build<MachineAddRequest>()
            .With(x => x.MachineName, new string('a', 1001))
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineAddRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineIdDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Name ==
            machineAddRequest.MachineName && x.IpAddress == machineAddRequest.IpAddress);
        machineIdDatabase.Should().BeNull();
    }

    [Fact]
    public async Task PostMachineShouldRetunBadRequestStatusCodeForEmptyIpAddressWithoutAddingMachineToDatabase()
    {
        var machineAddRequest = _fixture.Build<MachineAddRequest>()
            .With(x => x.MachineName, _faker.Person.FirstName)
            .With(x => x.IpAddress, string.Empty)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineAddRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineIdDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Name ==
            machineAddRequest.MachineName && x.IpAddress == machineAddRequest.IpAddress);
        machineIdDatabase.Should().BeNull();
    }

    [Fact]
    public async Task PostMachineShouldRetunBadRequestStatusCodeForNullIpAddressWithoutAddingMachineToDatabase()
    {
        var machineAddRequest = _fixture.Build<MachineAddRequest>()
            .With(x => x.MachineName, _faker.Person.FirstName)
            .With(x => x.IpAddress, value: null)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineAddRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineIdDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Name ==
            machineAddRequest.MachineName && x.IpAddress == machineAddRequest.IpAddress);
        machineIdDatabase.Should().BeNull();
    }

    [Fact]
    public async Task PostMachineShouldRetunBadRequestStatusCodeForInvalidIpAddressWithoutAddingMachineToDatabase()
    {
        var machineAddRequest = _fixture.Build<MachineAddRequest>()
            .With(x => x.MachineName, _faker.Person.FirstName)
            .With(x => x.IpAddress, _faker.Person.LastName)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineAddRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineIdDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Name ==
            machineAddRequest.MachineName && x.IpAddress == machineAddRequest.IpAddress);
        machineIdDatabase.Should().BeNull();
    }

    [Fact]
    public async Task PostMachineShouldReturnBadRequestStatusCodeForMachineAlreadyExistingWithSameMachineNameInDatabase()
    {
        Machine machine;
        var machineId = await AddMachine();
        var dbContext = await _dbContextFactory.CreateDbContextAsync();
        machine = await dbContext.Machines.FirstAsync(x => x.Id == machineId);
        await dbContext.DisposeAsync();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(_fixture.Build<MachineAddRequest>()
            .With(x => x.MachineName, machine.Name)
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .Create());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machinesCount = await dbContext.Machines.CountAsync(x => x.Name ==  machine.Name);
        machinesCount.Should().Be(1);
        await dbContext.DisposeAsync();
    }

    [Fact]
    public async Task PostMachineShouldReturnBadRequestStatusCodeForMachineAlreadyExistingWithSameIpAddressInDatabase()
    {
        Machine machine;
        var machineId = await AddMachine();
        var dbContext = await _dbContextFactory.CreateDbContextAsync();
        machine = await dbContext.Machines.FirstAsync(x => x.Id == machineId);
        await dbContext.DisposeAsync();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(_fixture.Build<MachineAddRequest>()
            .With(x => x.MachineName, _faker.Person.FirstName)
            .With(x => x.IpAddress, machine.IpAddress)
            .Create());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machinesCount = await dbContext.Machines.CountAsync(x => x.IpAddress ==  machine.IpAddress);
        machinesCount.Should().Be(1);
        await dbContext.DisposeAsync();
    }

    [Fact]
    public async Task PostMachineShouldReturnUnsupportedMediaTypeStatusCodeForNullRequestBody()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = null;

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.UnsupportedMediaType);
    }

    [Fact]
    public async Task PostMachineShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/machines");
        request.Headers.Authorization = new("Bearer", _fixture.Create<string>());
        request.Content = JsonContent.Create(_fixture.Create<MachineAddRequest>());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PostMachineShouldReturnUnauthorizedStatusCodeForNotSendingJWTToken()
    {
        var response = await _client.PostAsJsonAsync("/api/machines", _fixture.Create<MachineAddRequest>());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
    #region PutMachineUpdate

    [Fact]
    public async Task PutMachineUpdateShouldUpdateMachineForCorrectRequest()
    {
        var machineId = await AddMachine();
        var machineUpdateRequest = _fixture.Build<MachineUpdateRequest>()
            .With(x => x.MachineId, machineId)
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .With(x => x.MachineName, _faker.Person.FirstName)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineUpdateRequest);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineInDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Id == machineId);
        machineInDatabase.Should().NotBeNull();
        machineInDatabase.Name.Should().BeEquivalentTo(machineUpdateRequest.MachineName);
        machineInDatabase.IpAddress.Should().BeEquivalentTo(machineUpdateRequest.IpAddress);
    }

    [Fact]
    public async Task PutMachineUpdateShouldReturnBadRequestStatusCodeForInvalidMachineId()
    {
        var machineUpdateRequest = _fixture.Build<MachineUpdateRequest>()
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .With(x => x.MachineName, _faker.Person.LastName)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineUpdateRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutMachineUpdateShouldReturnBadRequestStatusCodeForEmptyMachineNameWithoutUpdatingMachine()
    {
        var machineId = await AddMachine();
        var machineUpdateRequest = _fixture.Build<MachineUpdateRequest>()
            .With(x => x.MachineId, machineId)
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .With(x => x.MachineName, string.Empty)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineUpdateRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineInDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Id == machineId);
        machineInDatabase.Should().NotBeNull();
        machineInDatabase.Name.Should().NotBeEquivalentTo(machineUpdateRequest.MachineName);
        machineInDatabase.IpAddress.Should().NotBeEquivalentTo(machineUpdateRequest.IpAddress);
    }

    [Fact]
    public async Task PutMachineUpdateShouldReturnBadRequestStatusCodeForNullMachineNameWithoutUpdatingMachine()
    {
        var machineId = await AddMachine();
        var machineUpdateRequest = _fixture.Build<MachineUpdateRequest>()
            .With(x => x.MachineId, machineId)
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .With(x => x.MachineName, value: null)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineUpdateRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineInDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Id == machineId);
        machineInDatabase.Should().NotBeNull();
        machineInDatabase.Name.Should().NotBeEquivalentTo(machineUpdateRequest.MachineName);
        machineInDatabase.IpAddress.Should().NotBeEquivalentTo(machineUpdateRequest.IpAddress);
    }

    [Fact]
    public async Task PutMachineUpdateShouldReturnBadRequestStatusCodeForTooLongMachineNameWithoutUpdatingMachine()
    {
        var machineId = await AddMachine();
        var machineUpdateRequest = _fixture.Build<MachineUpdateRequest>()
            .With(x => x.MachineId, machineId)
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .With(x => x.MachineName, new string('a', 1001))
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineUpdateRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineInDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Id == machineId);
        machineInDatabase.Should().NotBeNull();
        machineInDatabase.Name.Should().NotBeEquivalentTo(machineUpdateRequest.MachineName);
        machineInDatabase.IpAddress.Should().NotBeEquivalentTo(machineUpdateRequest.IpAddress);
    }

    [Fact]
    public async Task PutMachineUpdateShouldReturnBadRequestStatusCodeForEmptyIpAddressWithoutUpdatingMachine()
    {
        var machineId = await AddMachine();
        var machineUpdateRequest = _fixture.Build<MachineUpdateRequest>()
            .With(x => x.MachineId, machineId)
            .With(x => x.IpAddress, string.Empty)
            .With(x => x.MachineName, _faker.Person.LastName)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineUpdateRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineInDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Id == machineId);
        machineInDatabase.Should().NotBeNull();
        machineInDatabase.Name.Should().NotBeEquivalentTo(machineUpdateRequest.MachineName);
        machineInDatabase.IpAddress.Should().NotBeEquivalentTo(machineUpdateRequest.IpAddress);
    }

    [Fact]
    public async Task PutMachineUpdateShouldReturnBadRequestStatusCodeForNullIpAddressWithoutUpdatingMachine()
    {
        var machineId = await AddMachine();
        var machineUpdateRequest = _fixture.Build<MachineUpdateRequest>()
            .With(x => x.MachineId, machineId)
            .With(x => x.IpAddress, value: null)
            .With(x => x.MachineName, _faker.Person.LastName)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineUpdateRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineInDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Id == machineId);
        machineInDatabase.Should().NotBeNull();
        machineInDatabase.Name.Should().NotBeEquivalentTo(machineUpdateRequest.MachineName);
        machineInDatabase.IpAddress.Should().NotBeEquivalentTo(machineUpdateRequest.IpAddress);
    }

    [Fact]
    public async Task PutMachineUpdateShouldReturnBadRequestStatusCodeForInvalidIpAddressWithoutUpdatingMachine()
    {
        var machineId = await AddMachine();
        var machineUpdateRequest = _fixture.Build<MachineUpdateRequest>()
            .With(x => x.MachineId, machineId)
            .With(x => x.IpAddress, _faker.Person.LastName)
            .With(x => x.MachineName, _faker.Person.LastName)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = JsonContent.Create(machineUpdateRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineInDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Id == machineId);
        machineInDatabase.Should().NotBeNull();
        machineInDatabase.Name.Should().NotBeEquivalentTo(machineUpdateRequest.MachineName);
        machineInDatabase.IpAddress.Should().NotBeEquivalentTo(machineUpdateRequest.IpAddress);
    }

    [Fact]
    public async Task PutMachineUpdateShouldReturnUnsupportedMediaTypeStatusCodeForNullRequestBody()
    {
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/machines");
        request.Headers.Authorization = new("Bearer", (await GetValidTestUserAuthenticationResponse()).JWTToken);
        request.Content = null;

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.UnsupportedMediaType);
    }

    [Fact]
    public async Task PutMachineUpdateShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/machines");
        request.Headers.Authorization = new("Bearer", _fixture.Create<string>());
        request.Content = JsonContent.Create(_fixture.Create<MachineUpdateRequest>());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PutMachineUpdateShouldReturnUnauthorizedStatusCodeForNotSendingJWTToken()
    {
        var response = await _client.PutAsJsonAsync("/api/machines", _fixture.Create<MachineUpdateRequest>());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
    #region PutMachineConnectionUpdate

    [Fact]
    public async Task PutMachineConnectionUpdateShouldUpdateMachineConnectionStatusForCorrectRequest()
    {
        var machineId = await AddMachine();
        var machineConnectionUpdateRequest = _fixture.Build<MachineConnectionUpdateRequest>()
            .With(x => x.MachineId, machineId)
            .With(x => x.ConnectionStatus, ConnectionStatus.connected)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/machines/connectionUpdate");
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, _validAPIKey);
        request.Content = JsonContent.Create(machineConnectionUpdateRequest);

        var response = await _client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineInDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Id == machineId);
        machineInDatabase.Should().NotBeNull();
        machineInDatabase.ConnectionStatus.Should().Be(machineConnectionUpdateRequest.ConnectionStatus);
    }

    [Fact]
    public async Task PutMachineConnectionUpdateShouldReturnBadRequestStatusCodeForInvalidMachineId()
    {
        var machineConnectionUpdateRequest = _fixture.Build<MachineConnectionUpdateRequest>()
            .With(x => x.ConnectionStatus, ConnectionStatus.connected)
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/machines/connectionUpdate");
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, _validAPIKey);
        request.Content = JsonContent.Create(machineConnectionUpdateRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutMachineConnectionUpdateShouldReturnBadRequestStatusCodeForInvalidConnectionStatus()
    {
        var machineId = await AddMachine();
        var machineConnectionUpdateRequest = _fixture.Build<MachineConnectionUpdateRequest>()
            .With(x => x.MachineId, machineId)
            .With(x => x.ConnectionStatus, (ConnectionStatus)(-1))
            .Create();
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/machines/connectionUpdate");
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, _validAPIKey);
        request.Content = JsonContent.Create(machineConnectionUpdateRequest);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var machineInDatabase = await dbContext.Machines.FirstOrDefaultAsync(x => x.Id == machineId);
        machineInDatabase.Should().NotBeNull();
        machineInDatabase.ConnectionStatus.Should().NotBe(machineConnectionUpdateRequest.ConnectionStatus);
    }

    [Fact]
    public async Task PutMachineConnectionUpdateShouldReturnUnsupportedMediaTypeStatusCodeForNullRequestBody()
    {
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/machines/connectionUpdate");
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, _validAPIKey);
        request.Content = null;

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.UnsupportedMediaType);
    }

    [Fact]
    public async Task PutMachineConnectionUpdateShouldReturnUnauthorizedStatusCodeForInvalidAPIKey()
    {
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/machines/connectionUpdate");
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, _fixture.Create<string>());
        request.Content = JsonContent.Create(_fixture.Create<MachineConnectionUpdateRequest>());

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PutMachineConnectionUpdateShouldReturnUnauthorizedStatusCodeForNotSendingAPIKey()
    {
        var response = await _client.PutAsJsonAsync("/api/machines/connectionUpdate",
            _fixture.Create<MachineConnectionUpdateRequest>());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
}