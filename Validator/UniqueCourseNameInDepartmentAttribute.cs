using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using mvcLab.Models;
using System.ComponentModel.DataAnnotations;

namespace mvcLab.Validator
{
    public class UniqueCourseNameInDepartmentAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            var courseName = value.ToString();
            var course = validationContext.ObjectInstance as Course;

            if (course == null || string.IsNullOrEmpty(courseName))
                return ValidationResult.Success;

            var dbContext = (ApplicationDbContext)validationContext.GetService(typeof(ApplicationDbContext))!;

            // Get HTTP context to read form data
            var httpContextAccessor = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;

            if (httpContextAccessor?.HttpContext == null)
                return ValidationResult.Success;

            // Get selected departments from the form
            var selectedDepartments = httpContextAccessor.HttpContext.Request.Form["selectedDepartments"]
                .Where(d => !string.IsNullOrEmpty(d))
                .Select(d => int.TryParse(d, out var id) ? id : 0)
                .Where(id => id > 0)
                .ToList();

            if (!selectedDepartments.Any())
                return ValidationResult.Success;

            // Check if any course with the same name exists in any of the selected departments
            var conflictExists = dbContext.DepartmentCourses
                .Include(dc => dc.Course)
                .Where(dc => selectedDepartments.Contains(dc.DepartmentId ?? 0))
                .Where(dc => dc.Course!.Name == courseName)
                .Where(dc => dc.Course!.Num != course.Num) // Exclude current course in Edit mode
                .Any();

            if (conflictExists)
            {
                return new ValidationResult("This course name already exists in one of the selected departments");
            }

            return ValidationResult.Success;
        }
    }
}