using System.ComponentModel.DataAnnotations;

namespace mvcLab.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Department name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Manager name is required")]
        [StringLength(50, ErrorMessage = "Manager name cannot exceed 50 characters")]
        public string Manager { get; set; }

        [Required(ErrorMessage = "Location is required")]
        [StringLength(100, ErrorMessage = "Location cannot exceed 100 characters")]
        public string Location { get; set; }

        public ICollection<Instructor>? Instructors { get; set; }
        public ICollection<Student>? Students { get; set; }
        public ICollection<DepartmentCourse>? DepartmentCourses { get; set; }
    }
}
