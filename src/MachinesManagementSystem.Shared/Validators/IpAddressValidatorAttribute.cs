using System.ComponentModel.DataAnnotations;
using System.Net;

namespace MachinesManagementSystem.Shared.Validators;

public class IpAddressValidatorAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if(value is null)
        {
            return true;
        }
        
        if(!IPAddress.TryParse(value.ToString(), out var iPAddress))
        {
            return false;
        }
        return iPAddress.ToString() == value.ToString();
    }
}