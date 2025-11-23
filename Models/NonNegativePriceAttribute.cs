using System.ComponentModel.DataAnnotations;
using Microsoft.IdentityModel.Tokens;


namespace BAD_MA2A_Solution_grp10.Models;


public class NonNegativePriceAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
        {
            return ValidationResult.Success;
        }

        string cleaned = value.ToString().TrimEnd().Trim();

        if (cleaned.EndsWith("DKK", StringComparison.OrdinalIgnoreCase))
        {
            cleaned = cleaned.Substring(0, cleaned.Length - 3).Trim();
        }


        if (!decimal.TryParse(cleaned, out var pris))
        {
            return new ValidationResult("Prisen skal være et tal");
        }

        if (pris < 0)
        {
            return new ValidationResult("Prisen må ikke være negativ");
        }
        else
        {
            return ValidationResult.Success;
        }

    }

}