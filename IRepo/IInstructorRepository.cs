using mvcLab.Models;

namespace mvcLab.Repositories
{
    public interface IInstructorRepository : IRepository<Instructor>
    {
        IEnumerable<Instructor> GetAllWithRelations();
        Instructor GetByIdWithRelations(int id);
        void AddInstructorWithCourses(Instructor instructor, int[] courseIds);
        void UpdateInstructorWithCourses(int id, Instructor instructor, int[] courseIds);
        void DeleteInstructorWithCourses(int id);
    }
}