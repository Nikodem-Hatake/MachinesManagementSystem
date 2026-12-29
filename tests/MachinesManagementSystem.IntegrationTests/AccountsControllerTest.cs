using AutoFixture;
using FluentAssertions;
using MachinesManagementSystem.IntegrationTests.Base;
using MachinesManagementSystem.Shared.DTO.Accounts;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace MachinesManagementSystem.IntegrationTests;

[TestCaseOrderer(ordererTypeName: "MachinesManagementSystem.IntegrationTests.Orderers.AlphabeticalOrderer",
    ordererAssemblyName: "MachinesManagementSystem.IntegrationTests")]
public class AccountsControllerTest(WebAPIApplicationFactory webAPIApplicationFactory)
    : BaseIntegrationTest(webAPIApplicationFactory)
{
    #region PostGenerateJWTToken

    [Fact]
    public async Task PostGenerateJWTTokenShouldReturnAuthenticationResponseForValidRequest()
    {
        var testUserAuthenticationResponse = await GetValidTestUserAuthenticationResponse();
        
        var result = await _client.PostAsJsonAsync("/api/accounts/generateJWTToken", new JWTTokenRequest()
        {
            JWTRefreshToken = testUserAuthenticationResponse.JWTRefreshToken,
            JWTToken = testUserAuthenticationResponse.JWTToken
        });

        result.EnsureSuccessStatusCode();
        var authenticationResponseFromResult = await result.Content.ReadFromJsonAsync<AuthenticationResponse>();
        authenticationResponseFromResult.Should().NotBeNull();
        authenticationResponseFromResult.JWTRefreshToken.Should()
            .NotBeEquivalentTo(testUserAuthenticationResponse.JWTRefreshToken);
        authenticationResponseFromResult.JWTRefreshTokenExpirationDate.Should().NotBe
            (testUserAuthenticationResponse.JWTRefreshTokenExpirationDate);
        authenticationResponseFromResult.JWTToken.Should().NotBeEquivalentTo
            (testUserAuthenticationResponse.JWTToken);
        authenticationResponseFromResult.JWTTokenExpirationDate.Should().NotBe
            (testUserAuthenticationResponse.JWTTokenExpirationDate);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var testUser = await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL);
        testUser.JWTRefreshToken.Should().BeEquivalentTo(authenticationResponseFromResult.JWTRefreshToken);
        testUser.JWTRefreshTokenExpirationDate.Should().BeCloseTo(authenticationResponseFromResult
            .JWTRefreshTokenExpirationDate, TimeSpan.FromMinutes(6));
    }

    [Fact]
    public async Task PostGenerateJWTTokenShouldReturnBadRequestStatusCodeForNullJWTRefreshToken()
    {
        var testUserAuthenticationResponse = await GetValidTestUserAuthenticationResponse();

        var result = await _client.PostAsJsonAsync("/api/accounts/generateJWTToken", new JWTTokenRequest()
        {
            JWTRefreshToken = null,
            JWTToken = testUserAuthenticationResponse.JWTToken
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostGenerateJWTTokenShouldReturnBadRequestStatusCodeForEmptyJWTRefreshToken()
    {
        var testUserAuthenticationResponse = await GetValidTestUserAuthenticationResponse();

        var result = await _client.PostAsJsonAsync("/api/accounts/generateJWTToken", new JWTTokenRequest()
        {
            JWTRefreshToken = string.Empty,
            JWTToken = testUserAuthenticationResponse.JWTToken
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostGenerateJWTTokenShouldReturnUnauthorizedStatusCodeForInvalidJWTRefreshToken()
    {
        var testUserAuthenticationResponse = await GetValidTestUserAuthenticationResponse();

        var result = await _client.PostAsJsonAsync("/api/accounts/generateJWTToken", new JWTTokenRequest()
        {
            JWTRefreshToken = _fixture.Create<string>(),
            JWTToken = testUserAuthenticationResponse.JWTToken
        });

        result.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PostGenerateJWTTokenShouldReturnBadRequestStatusCodeForNullJWTToken()
    {
        var testUserAuthenticationResponse = await GetValidTestUserAuthenticationResponse();

        var result = await _client.PostAsJsonAsync("/api/accounts/generateJWTToken", new JWTTokenRequest()
        {
            JWTRefreshToken = testUserAuthenticationResponse.JWTRefreshToken,
            JWTToken = null
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostGenerateJWTTokenShouldReturnBadRequestStatusCodeForEmptyJWTToken()
    {
        var testUserAuthenticationResponse = await GetValidTestUserAuthenticationResponse();

        var result = await _client.PostAsJsonAsync("/api/accounts/generateJWTToken", new JWTTokenRequest()
        {
            JWTRefreshToken = testUserAuthenticationResponse.JWTRefreshToken,
            JWTToken = string.Empty
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostGenerateJWTTokenShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var testUserAuthenticationResponse = await GetValidTestUserAuthenticationResponse();

        var result = await _client.PostAsJsonAsync("/api/accounts/generateJWTToken", new JWTTokenRequest()
        {
            JWTRefreshToken = testUserAuthenticationResponse.JWTRefreshToken,
            JWTToken = _fixture.Create<string>()
        });

        result.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PostGenerateJWTTokenShouldReturnUnsupportedMediaTypeStatusCodeForNullRequestBody()
    {
        var result = await _client.PostAsync("/api/accounts/generateJWTToken", null);

        result.StatusCode.Should().Be(HttpStatusCode.UnsupportedMediaType);
    }

    #endregion
    #region PostLogin

    [Fact]
    public async Task PostLoginShouldReturnAuthenticationResponseForValidRequest()
    {
        await GetValidTestUserAuthenticationResponse();

        var result = await _client.PostAsJsonAsync("/api/accounts/login", new LoginRequest()
        {
            Email = VALID_TEST_USER_EMAIL,
            Password = VALID_TEST_USER_PASSWORD
        });

        result.EnsureSuccessStatusCode();
        var authenticationResponseFromResult = await result.Content.ReadFromJsonAsync<AuthenticationResponse>();
        authenticationResponseFromResult.Should().NotBeNull();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var testUser = await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL);
        testUser.JWTRefreshToken.Should().BeEquivalentTo(authenticationResponseFromResult.JWTRefreshToken);
        testUser.JWTRefreshTokenExpirationDate.Should().BeCloseTo(authenticationResponseFromResult
            .JWTRefreshTokenExpirationDate, TimeSpan.FromMinutes(6));
    }

    [Fact]
    public async Task PostLoginShouldReturnBadRequestForNullEmail()
    {
        var result = await _client.PostAsJsonAsync("/api/accounts/login", new LoginRequest()
        {
            Email = null,
            Password = VALID_TEST_USER_PASSWORD
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostLoginShouldReturnBadRequestForEmptyEmail()
    {
        var result = await _client.PostAsJsonAsync("/api/accounts/login", new LoginRequest()
        {
            Email = string.Empty,
            Password = VALID_TEST_USER_PASSWORD
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostLoginShouldReturnBadRequestForInvalidEmail()
    {
        var result = await _client.PostAsJsonAsync("/api/accounts/login", new LoginRequest()
        {
            Email = _faker.Person.FirstName,
            Password = VALID_TEST_USER_PASSWORD
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostLoginShouldReturnBadRequestForEmailNotFound()
    {
        var result = await _client.PostAsJsonAsync("/api/accounts/login", new LoginRequest()
        {
            Email = nameof(PostLoginShouldReturnBadRequestForEmailNotFound) + _faker.Person.Email,
            Password = VALID_TEST_USER_PASSWORD
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostLoginShouldReturnBadRequestForNullPassword()
    {
        var result = await _client.PostAsJsonAsync("/api/accounts/login", new LoginRequest()
        {
            Email = _faker.Person.Email,
            Password = null
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostLoginShouldReturnBadRequestForEmptyPassword()
    {
        var result = await _client.PostAsJsonAsync("/api/accounts/login", new LoginRequest()
        {
            Email = _faker.Person.Email,
            Password = string.Empty
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostLoginShouldReturnBadRequestForInvalidPassword()
    {
        var result = await _client.PostAsJsonAsync("/api/accounts/login", new LoginRequest()
        {
            Email = _faker.Person.Email,
            Password = _faker.Person.FirstName
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostLoginShouldReturnBadRequestForPasswordNotMatching()
    {
        await GetValidTestUserAuthenticationResponse();
        var result = await _client.PostAsJsonAsync("/api/accounts/login", new LoginRequest()
        {
            Email = VALID_TEST_USER_EMAIL,
            Password = _faker.Person.FirstName
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostLoginShouldReturnUnsupportedMediaTypeForNullRequestBody()
    {
        var result = await _client.PostAsync("/api/accounts/login", null);

        result.StatusCode.Should().Be(HttpStatusCode.UnsupportedMediaType);
    }

    #endregion
    #region PostLogout

    [Fact]
    public async Task PostLogoutShouldLogoutUserSuccessfullyForValidRequest()
    {
        var testUserAuthenticationResponse = await GetValidTestUserAuthenticationResponse();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/accounts/logout");
        request.Headers.Authorization = new("Bearer", testUserAuthenticationResponse.JWTToken);

        var result = await _client.SendAsync(request);

        result.EnsureSuccessStatusCode();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var testUser = await dbContext.Users.FirstAsync(x => x.Email == VALID_TEST_USER_EMAIL);
        testUser.JWTRefreshToken.Should().NotBeEquivalentTo(testUserAuthenticationResponse.JWTRefreshToken);
        testUser.JWTRefreshTokenExpirationDate.Should().BeCloseTo(DateTime.UtcNow.AddDays(-1), 
            TimeSpan.FromMinutes(6));
    }

    [Fact]
    public async Task PostLogoutShouldReturnUnauthorizedStatusCodeForInvalidJWTToken()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/accounts/logout");
        request.Headers.Authorization = new("Bearer", _fixture.Create<string>());

        var result = await _client.SendAsync(request);

        result.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PostLogoutShouldReturnUnauthorizedStatusCodeForNotSendingJWTToken()
    {
        var result = await _client.PostAsync("/api/accounts/logout", null);

        result.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion
    #region PostRegister

    [Fact]
    public async Task PostRegisterShouldReturnAuthenticationResponseWithRegisteringUserForValidRequest()
    {
        var email = _faker.Person.Email;
        var result = await _client.PostAsJsonAsync("/api/accounts/register", new RegisterRequest()
        {
            ConfirmPassword = VALID_TEST_USER_PASSWORD,
            Email = email,
            Password = VALID_TEST_USER_PASSWORD
        });

        result.EnsureSuccessStatusCode();
        var authenticationResponse = await result.Content.ReadFromJsonAsync<AuthenticationResponse>();
        authenticationResponse.Should().NotBeNull();
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Email == email);
        user.Should().NotBeNull();
        user.Email.Should().Be(email);
        user.JWTRefreshToken.Should().BeEquivalentTo(authenticationResponse.JWTRefreshToken);
        user.JWTRefreshTokenExpirationDate.Should().BeCloseTo(authenticationResponse
            .JWTRefreshTokenExpirationDate, TimeSpan.FromMinutes(6));
    }

    [Fact]
    public async Task PostRegisterShouldReturnBadRequestStatusCodeForNullEmail()
    {
        var result = await _client.PostAsJsonAsync("/api/accounts/register", new RegisterRequest()
        {
            ConfirmPassword = VALID_TEST_USER_PASSWORD,
            Email = null,
            Password = VALID_TEST_USER_PASSWORD
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostRegisterShouldReturnBadRequestStatusCodeForEmptyEmail()
    {
        var result = await _client.PostAsJsonAsync("/api/accounts/register", new RegisterRequest()
        {
            ConfirmPassword = VALID_TEST_USER_PASSWORD,
            Email = string.Empty,
            Password = VALID_TEST_USER_PASSWORD
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostRegisterShouldReturnBadRequestStatusCodeForInvalidEmailWithoutRegisteringUser()
    {
        var email = _faker.Person.FirstName; 

        var result = await _client.PostAsJsonAsync("/api/accounts/register", new RegisterRequest()
        {
            ConfirmPassword = VALID_TEST_USER_PASSWORD,
            Email = email,
            Password = VALID_TEST_USER_PASSWORD
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        (await dbContext.Users.AnyAsync(x => x.Email == email)).Should().BeFalse();
    }

    [Fact]
    public async Task PostRegisterShouldReturnBadRequestStatusCodeForNullPasswordWithoutRegisteringUser()
    {
        var email = _faker.Person.Email; 

        var result = await _client.PostAsJsonAsync("/api/accounts/register", new RegisterRequest()
        {
            ConfirmPassword = null,
            Email = email,
            Password = null
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        (await dbContext.Users.AnyAsync(x => x.Email == email)).Should().BeFalse();
    }

    [Fact]
    public async Task PostRegisterShouldReturnBadRequestStatusCodeForEmptyPasswordWithoutRegisteringUser()
    {
        var email = _faker.Person.Email; 

        var result = await _client.PostAsJsonAsync("/api/accounts/register", new RegisterRequest()
        {
            ConfirmPassword = string.Empty,
            Email = email,
            Password = string.Empty
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        (await dbContext.Users.AnyAsync(x => x.Email == email)).Should().BeFalse();
    }

    [Fact]
    public async Task PostRegisterShouldReturnBadRequestStatusCodeForInvalidPasswordWithoutRegisteringUser()
    {
        var email = _faker.Person.Email;
        var password = _faker.Person.FirstName;

        var result = await _client.PostAsJsonAsync("/api/accounts/register", new RegisterRequest()
        {
            ConfirmPassword = password,
            Email = email,
            Password = password
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        (await dbContext.Users.AnyAsync(x => x.Email == email)).Should().BeFalse();
    }

    [Fact]
    public async Task PostRegisterShouldReturnBadRequestStatusCodeForPasswordNotMatchingWithConfirmPasswordWithoutRegisteringUser()
    {
        var email = _faker.Person.Email;

        var result = await _client.PostAsJsonAsync("/api/accounts/register", new RegisterRequest()
        {
            ConfirmPassword = _faker.Person.FirstName,
            Email = email,
            Password = _faker.Person.LastName
        });

        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        (await dbContext.Users.AnyAsync(x => x.Email == email)).Should().BeFalse();
    }

    [Fact]
    public async Task PostRegisterShouldReturnUnsupportedMediaTypeStatusCodeForNullRequestBody()
    {
        var result = await _client.PostAsync("/api/accounts/register", null);

        result.StatusCode.Should().Be(HttpStatusCode.UnsupportedMediaType);
    }

    #endregion
}