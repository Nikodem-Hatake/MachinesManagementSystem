using AutoFixture;
using Bogus;
using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Infrastructure;
using MachinesManagementSystem.Shared.DTO.Accounts;
using MachinesManagementSystem.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MachinesManagementSystem.IntegrationTests.Base;

public class BaseIntegrationTest : IClassFixture<WebAPIApplicationFactory>
{
    protected const string VALID_TEST_USER_EMAIL = "user@example.com";
    protected const string VALID_TEST_USER_PASSWORD = "User123.";
    protected HttpClient _client;
    protected IDbContextFactory<ApplicationDbContext> _dbContextFactory;
    protected Faker _faker = new();
    protected Fixture _fixture = new();
    protected readonly string _validAPIKey;

    public BaseIntegrationTest(WebAPIApplicationFactory webAPIApplicationFactory)
    {
        _validAPIKey = webAPIApplicationFactory.ValidAPIKey;
        _client = webAPIApplicationFactory.CreateClient();
        var scope = webAPIApplicationFactory.Services.CreateScope();
        _dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
    }

    protected async Task<Guid> AddMachine()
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

    protected async Task<List<MachineData>> AddMachineDatas(Guid machineId, Guid machineValueTypeToCheckId,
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

    protected async Task<Guid> AddMachineDataValueTypeToCheck(Guid machineId)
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

    protected async Task<AuthenticationResponse> GetValidTestUserAuthenticationResponse()
    {
        var response = await _client.PostAsJsonAsync<LoginRequest>("/api/accounts/Login", new LoginRequest()
        {
            Email = VALID_TEST_USER_EMAIL,
            Password = VALID_TEST_USER_PASSWORD
        });

        if(!response.IsSuccessStatusCode)
        {
            await _client.PostAsJsonAsync<RegisterRequest>("/api/accounts/Register", new RegisterRequest()
            {
                ConfirmPassword = VALID_TEST_USER_PASSWORD,
                Email = VALID_TEST_USER_EMAIL,
                Password = VALID_TEST_USER_PASSWORD
            });
            response = await _client.PostAsJsonAsync<LoginRequest>("/api/accounts/Login", new LoginRequest()
            {
                Email = VALID_TEST_USER_EMAIL,
                Password = VALID_TEST_USER_PASSWORD
            });
        }

        return await response.Content.ReadFromJsonAsync<AuthenticationResponse>();
    }
}