using System.ComponentModel.DataAnnotations;

namespace MachinesManagementSystem.Core.Helpers;

public static class ValidationHelper
{
    public static bool IsObjectValid(object obj)
    {
        List<ValidationResult> validationResults = [];
        if(!Validator.TryValidateObject(obj, new(obj), validationResults, true))
        {
            return false;
        }
        return true;
    }
}
