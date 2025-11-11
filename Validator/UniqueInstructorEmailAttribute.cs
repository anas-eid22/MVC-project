using mvcLab.Models;
using System.ComponentModel.DataAnnotations;

namespace mvcLab.Validator
{
    public class UniqueInstructorEmailAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            var dbContext = (ApplicationDbContext)validationContext
                .GetService(typeof(ApplicationDbContext))!;

            var instructor = validationContext.ObjectInstance as Instructor;
            var email = value.ToString();

            // Check if another instructor (not the current one) has the same email
            var exists = dbContext.Instructors
                .Any(i => i.Email == email && i.Id != instructor!.Id);

            if (exists)
            {
                return new ValidationResult("This email is already in use by another instructor.");
            }

            return ValidationResult.Success;
        }
    }
}
