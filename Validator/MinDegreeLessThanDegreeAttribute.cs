using mvcLab.Models;
using System.ComponentModel.DataAnnotations;

namespace mvcLab.Validator
{
    public class MinDegreeLessThanDegreeAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var course = validationContext.ObjectInstance as Course;
            
            if (course != null)
            {
                if (course.MinDegree >= course.Degree)
                {
                    return new ValidationResult("Minimum degree must be less than total degree");
                }
            }

            return ValidationResult.Success;
        }
    }
}