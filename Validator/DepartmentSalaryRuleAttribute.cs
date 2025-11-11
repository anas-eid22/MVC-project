using System.ComponentModel.DataAnnotations;
using mvcLab.Models;

namespace mvcLab.Validator
{
    public class DepartmentSalaryRuleAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var instructor = validationContext.ObjectInstance as Instructor;
            if (instructor == null || instructor.DepartmentId == null)
                return ValidationResult.Success;

            var dbContext = (ApplicationDbContext)validationContext
                .GetService(typeof(ApplicationDbContext))!;

            var department = dbContext.Departments
                .FirstOrDefault(d => d.Id == instructor.DepartmentId);

            if (department == null)
                return ValidationResult.Success;

            if (value == null)
                return new ValidationResult("Salary is required");

            decimal salary = Convert.ToDecimal(value);
            string deptName = department.Name.ToLower();

            if (deptName == "computer science" && salary <= 15000)
            {
                return new ValidationResult("For Computer Science department, salary must be greater than 15,000.");
            }
            else if (deptName == "software engineering" && (salary < 10000 || salary > 50000))
            {
                return new ValidationResult("For Software Engineering department, salary must be between 10,000 and 50,000.");
            }

            return ValidationResult.Success;
        }
    }
}
