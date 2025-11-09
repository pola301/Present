using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using Present.DAL.Database;

namespace Present.BLL.Validation
{
    public class CustomEmailValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            var _db = validationContext.GetService(typeof(ApplicationDbContext)) as ApplicationDbContext;

            if (_db == null)
                return new ValidationResult("Database context is not available.");

            string? email = value as string;

            if (string.IsNullOrWhiteSpace(email))
                return new ValidationResult("Email is required.");

            var pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (!Regex.IsMatch(email, pattern))
            {
                return new ValidationResult("Invalid email format.");
            }

            //bool exists = _db.Employees.Any(e => e.Email == email);
            //if (exists)
            //{
            //    return new ValidationResult("This email is already registered.");
            //}

            return ValidationResult.Success!;
        }
    }
}
