using MachinesManagementSystem.Domain.Identity;
using MachinesManagementSystem.Shared.DTO.Accounts;
using System.Security.Claims;

namespace MachinesManagementSystem.Core.ServiceContracts;

public interface IJWTService
{
    string GenerateJWTRefreshToken();
    AuthenticationResponse GenerateJWTToken(ApplicationUser user, IList<string> roles);
    ClaimsPrincipal? GetPrincipalFromJWTToken(string token);
}