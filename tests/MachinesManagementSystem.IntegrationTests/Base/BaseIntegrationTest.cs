using AutoFixture;
using Bogus;
using MachinesManagementSystem.Infrastructure;
using MachinesManagementSystem.Shared.DTO.Accounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MachinesManagementSystem.IntegrationTests.Base;

[TestCaseOrderer(ordererTypeName: "MachinesManagementSystem.IntegrationTests.Orderers.AlphabeticalOrderer",
    ordererAssemblyName: "MachinesManagementSystem.IntegrationTests")]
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