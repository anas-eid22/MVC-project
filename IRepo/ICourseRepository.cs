using mvcLab.Models;

namespace mvcLab.Repositories
{
    public interface ICourseRepository : IRepository<Course>
    {
        IEnumerable<Course> GetAllWithRelations();
        Course GetByIdWithRelations(int id);
        void AddCourseWithRelations(Course course, int[] instructorIds, int[] departmentIds);
        void UpdateCourseWithInstructors(int id, Course course, int[] instructorIds);
        void DeleteCourseWithRelations(int id);
        bool IsCourseNameDuplicateInDepartments(string courseName, int[] departmentIds, int? excludeCourseId = null);
    }
}