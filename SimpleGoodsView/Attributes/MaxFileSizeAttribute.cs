using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SimpleGoodsView.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public class MaxFileSizeAttribute : ValidationAttribute
    {
        private readonly int _maxBytes;

        public MaxFileSizeAttribute(int maxBytes)
        {
            _maxBytes = maxBytes;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
                return ValidationResult.Success;

            if (value is not IFormFile file)
                return new ValidationResult("The uploaded value is not a valid file.");

            return file.Length <= _maxBytes
                ? ValidationResult.Success
                : new ValidationResult($"The file size must not exceed {_maxBytes} bytes.");
        }
    }
}
