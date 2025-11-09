using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Present.BLL.Validation
{
    public class CustomPasswordValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            string? password = value as string;

            if (string.IsNullOrWhiteSpace(password))
                return new ValidationResult("Password is required.");

            bool hasUppercase = password.Any(char.IsUpper);
            bool hasLowercase = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecialChar = password.Any(c => !char.IsLetterOrDigit(c));

            if (password.Length < 8 || !hasUppercase || !hasLowercase || !hasDigit || !hasSpecialChar)
            {
                return new ValidationResult("Password must be at least 8 characters long and contain at least one uppercase, one lowercase, one digit, and one special character.");
            }

            return ValidationResult.Success!;
        }
    }
}
