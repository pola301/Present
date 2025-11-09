using Present.DAL.Database;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Present.DAL.Entities;

namespace Present.BLL.Validation
{
    public class CustomNameUniqueAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            var _db = validationContext.GetService(typeof(ApplicationDbContext)) as ApplicationDbContext;

            if (_db == null)
                return new ValidationResult("Database context is not available.");

            string? name = value as string;

            if (string.IsNullOrWhiteSpace(name))
                return ValidationResult.Success!; // Use null-forgiving operator to suppress CS8603

            bool exists = _db.Users.Any(e => e.Name == name);

            if (exists)
                return new ValidationResult("Name must be unique");

            return ValidationResult.Success!;
        }
    }
}
