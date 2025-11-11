using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using mvcLab.Validator;

namespace mvcLab.Models
{
    public class Instructor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [UniqueInstructorEmail]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Age is required")]
        [Range(25, 65, ErrorMessage = "Age must be between 25 and 65")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Salary is required")]
        [Range(5000, 50000, ErrorMessage = "Salary must be between 5000 and 50000")]
        [DepartmentSalaryRule]
        public decimal Salary { get; set; }

        [Required(ErrorMessage = "Degree is required")]
        [Range(1, 100, ErrorMessage = "Degree must be between 1 and 100")]
        public decimal Degree { get; set; }

        [Display(Name = "Department")]
        [Required(ErrorMessage = "Department is required")]
        [ForeignKey(nameof(Department))]
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }

        public ICollection<InstructorCourse>? InstructorCourses { get; set; } = new List<InstructorCourse>();
    }
}
