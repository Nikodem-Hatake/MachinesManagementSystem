using AutoFixture;
using Bogus;
using FluentAssertions;
using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Core.Services;
using MachinesManagementSystem.Domain.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;

namespace MachinesManagementSystem.ServiceTests;

public class JWTServiceTest
{
    private Mock<IConfiguration> _configurationMock = new();
    private Faker _faker = new();
    private Fixture _fixture = new();
    private IJWTService _JWTService;

    public JWTServiceTest()
    {
        _JWTService = new JWTService(_configurationMock.Object, new Mock<ILogger<JWTService>>().Object);
    }

    #region GenerateJWTRefreshToken

    [Fact]
    public async Task GenerateJWTRefreshTokenShouldReturnRandomString()
    {
        var result = _JWTService.GenerateJWTRefreshToken();
        var anotherResult = _JWTService.GenerateJWTRefreshToken();

        result.Should().NotBeNullOrWhiteSpace();
        anotherResult.Should().NotBeNullOrWhiteSpace();
        result.Should().NotBeEquivalentTo(anotherResult);
    }

    #endregion
    #region GenerateJWTToken

    [Fact]
    public async Task GenerateJWTTokenShouldReturnAuthenticationResponseContainingUserInformations()
    {
        var user = _fixture.Build<ApplicationUser>()
            .With(x => x.Email, _faker.Person.Email)
            .Create();
        var roles = _fixture.Create<List<string>>();
        int refreshTokenExpirationDays = 30;
        int tokenExpirationMinutes = 5;
        _configurationMock.Setup(x => x["JWTSettings:TokenExpirationMinutes"])
            .Returns(tokenExpirationMinutes.ToString());
        _configurationMock.Setup(x => x["JWTSettings:Key"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:Issuer"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:Audience"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:RefreshTokenExpirationDays"])
            .Returns(refreshTokenExpirationDays.ToString());

        var result = _JWTService.GenerateJWTToken(user, roles);

        result.Should().NotBeNull();
        result.JWTRefreshToken.Should().NotBeNullOrWhiteSpace();
        result.JWTRefreshTokenExpirationDate.Should().BeCloseTo(DateTime.UtcNow
            .AddDays(refreshTokenExpirationDays), TimeSpan.FromMinutes(1));
        result.JWTToken.Should().NotBeNullOrWhiteSpace();
        result.JWTTokenExpirationDate.Should().BeCloseTo(DateTime.UtcNow
            .AddMinutes(tokenExpirationMinutes), TimeSpan.FromMinutes(1));
    }

    #endregion
    #region GetPrincipalFromJWTToken

    [Fact]
    public async Task GetPrincipalFromJWTTokenShouldReturnClaimsPrincipalForValidToken()
    {
        var user = _fixture.Build<ApplicationUser>()
            .With(x => x.Email, _faker.Person.Email)
            .Create();
        var roles = _fixture.Create<List<string>>();
        _configurationMock.Setup(x => x["JWTSettings:TokenExpirationMinutes"])
            .Returns(_fixture.Create<int>().ToString());
        _configurationMock.Setup(x => x["JWTSettings:Key"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:Issuer"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:Audience"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:RefreshTokenExpirationDays"])
            .Returns(_fixture.Create<int>().ToString());
        var token = _JWTService.GenerateJWTToken(user, roles).JWTToken;

        var result = _JWTService.GetPrincipalFromJWTToken(token);

        result.Should().NotBeNull();
        foreach(var role in roles)
        {
            result.IsInRole(role).Should().BeTrue();
        }
        result.FindFirstValue(ClaimTypes.Email).Should().BeEquivalentTo(user.Email);
    }

    [Fact]
    public async Task GetPrincipalFromJWTTokenShouldReturnNullForInvalidKey()
    {
        var user = _fixture.Build<ApplicationUser>()
            .With(x => x.Email, _faker.Person.Email)
            .Create();
        var roles = _fixture.Create<List<string>>();
        _configurationMock.Setup(x => x["JWTSettings:TokenExpirationMinutes"])
            .Returns(_fixture.Create<int>().ToString());
        _configurationMock.Setup(x => x["JWTSettings:Key"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:Issuer"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:Audience"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:RefreshTokenExpirationDays"])
            .Returns(_fixture.Create<int>().ToString());
        var token = _JWTService.GenerateJWTToken(user, roles).JWTToken;
        _configurationMock.Setup(x => x["JWTSettings:Key"])
            .Returns(_fixture.Create<string>());

        var result = _JWTService.GetPrincipalFromJWTToken(token);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetPrincipalFromJWTTokenShouldReturnNullForInvalidIssuer()
    {
        var user = _fixture.Build<ApplicationUser>()
            .With(x => x.Email, _faker.Person.Email)
            .Create();
        var roles = _fixture.Create<List<string>>();
        _configurationMock.Setup(x => x["JWTSettings:TokenExpirationMinutes"])
            .Returns(_fixture.Create<int>().ToString());
        _configurationMock.Setup(x => x["JWTSettings:Key"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:Issuer"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:Audience"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:RefreshTokenExpirationDays"])
            .Returns(_fixture.Create<int>().ToString());
        var token = _JWTService.GenerateJWTToken(user, roles).JWTToken;
        _configurationMock.Setup(x => x["JWTSettings:Issuer"])
            .Returns(_fixture.Create<string>());

        var result = _JWTService.GetPrincipalFromJWTToken(token);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetPrincipalFromJWTTokenShouldReturnNullForInvalidAudience()
    {
        var user = _fixture.Build<ApplicationUser>()
            .With(x => x.Email, _faker.Person.Email)
            .Create();
        var roles = _fixture.Create<List<string>>();
        _configurationMock.Setup(x => x["JWTSettings:TokenExpirationMinutes"])
            .Returns(_fixture.Create<int>().ToString());
        _configurationMock.Setup(x => x["JWTSettings:Key"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:Issuer"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:Audience"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:RefreshTokenExpirationDays"])
            .Returns(_fixture.Create<int>().ToString());
        var token = _JWTService.GenerateJWTToken(user, roles).JWTToken;
        _configurationMock.Setup(x => x["JWTSettings:Audience"])
            .Returns(_fixture.Create<string>());

        var result = _JWTService.GetPrincipalFromJWTToken(token);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetPrincipalFromJWTTokenShouldReturnNullForInvalidToken()
    {
        var user = _fixture.Build<ApplicationUser>()
            .With(x => x.Email, _faker.Person.Email)
            .Create();
        var roles = _fixture.Create<List<string>>();
        _configurationMock.Setup(x => x["JWTSettings:Key"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:Issuer"])
            .Returns(_fixture.Create<string>());
        _configurationMock.Setup(x => x["JWTSettings:Audience"])
            .Returns(_fixture.Create<string>());

        var result = _JWTService.GetPrincipalFromJWTToken(_fixture.Create<string>());

        result.Should().BeNull();
    }

    #endregion
}