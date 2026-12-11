using System.ComponentModel.DataAnnotations;

namespace MachinesManagementSystem.Shared.Validators;

public class EnumValidatorAttribute(Type enumType) : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if(value is null)
        {
            return true;
        }
        return Enum.IsDefined(enumType, value);
    }
}