using Microsoft.AspNetCore.Identity;

namespace MachinesManagementSystem.Domain.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string JWTRefreshToken { get; set; } = string.Empty;
    public DateTime JWTRefreshTokenExpirationDate { get; set; }
}