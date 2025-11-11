using mvcLab.Validator;
using mvcLab.Validator;

using System.ComponentModel.DataAnnotations;

namespace mvcLab.Models
{
    public class Course
    {
        [Key]
        public int Num { get; set; }

        [Required(ErrorMessage = "Course name is required")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 20 characters")]
        [UniqueCourseNameInDepartment]
        public string Name { get; set; }

        public string? Description { get; set; }

        [Range(100, 120, ErrorMessage = "Degree must be between 100 and 120")]
        public decimal Degree { get; set; }

        [Range(50, 60, ErrorMessage = "Minimum Degree must be between 50 and 60")]
        [MinDegreeLessThanDegree]
        public decimal MinDegree { get; set; }

        public ICollection<StudCourse>? StudCourses { get; set; }
        public ICollection<InstructorCourse>? InstructorCourses { get; set; }
        public ICollection<DepartmentCourse>? DepartmentCourses { get; set; }

    }
}
