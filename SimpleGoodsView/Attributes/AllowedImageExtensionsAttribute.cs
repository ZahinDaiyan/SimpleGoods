using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SimpleGoodsView.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public class AllowedImageExtensionsAttribute : ValidationAttribute
    {
        private readonly string[] _extensions;

        public AllowedImageExtensionsAttribute(string[] extensions)
        {
            _extensions = extensions;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
                return ValidationResult.Success;

            if (value is not IFormFile file)
                return new ValidationResult("The uploaded value is not a valid file.");

            var extension = Path.GetExtension(file.FileName);
            return _extensions.Any(allowed => string.Equals(allowed, extension, StringComparison.OrdinalIgnoreCase))
                ? ValidationResult.Success
                : new ValidationResult($"Only the following image types are allowed: {string.Join(", ", _extensions)}.");
        }
    }
}
