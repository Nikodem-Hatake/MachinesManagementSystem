using System.ComponentModel.DataAnnotations;

namespace MachinesManagementSystem.Shared.DTO.Accounts;

public class JWTTokenRequest
{
    [Required]
    public string JWTRefreshToken { get; set; }
    [Required]
    public string JWTToken { get; set; }
}