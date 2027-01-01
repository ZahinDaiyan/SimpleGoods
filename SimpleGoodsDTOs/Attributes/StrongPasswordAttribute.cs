using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsDTOs.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public class StrongPasswordAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null || string.IsNullOrWhiteSpace(value.ToString()))
                return ValidationResult.Success;

            var password = value.ToString()!;
            var missingRequirements = new List<string>();

            if (password.Length < 8)
                missingRequirements.Add("at least 8 characters");
            if (!password.Any(char.IsUpper))
                missingRequirements.Add("one uppercase letter");
            if (!password.Any(char.IsLower))
                missingRequirements.Add("one lowercase letter");
            if (!password.Any(char.IsDigit))
                missingRequirements.Add("one digit");
            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
                missingRequirements.Add("one special character");

            return missingRequirements.Count == 0
                ? ValidationResult.Success
                : new ValidationResult($"Password must contain {string.Join(", ", missingRequirements)}.");
        }
    }
}
