using mvcLab.Models;

namespace mvcLab.Repositories
{
    public interface IStudentRepository : IRepository<Student>
    {
        IEnumerable<Student> GetAllWithDepartmentAndCourses();
        Student GetByIdWithDepartmentAndCourses(int id);
        void AddStudentWithCourses(Student student, int[] courseIds);
        void UpdateStudentWithCourses(int id, Student student, int[] courseIds);
        void DeleteStudentWithCourses(int id);
    }
}