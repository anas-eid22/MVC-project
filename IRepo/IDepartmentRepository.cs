using mvcLab.Models;

namespace mvcLab.Repositories
{
    public interface IDepartmentRepository : IRepository<Department>
    {
        IEnumerable<Department> GetAllWithRelations();
        Department GetByIdWithRelations(int id);
        void AddDepartmentWithCourses(Department department, int[] courseIds);
        void UpdateDepartmentWithCourses(int id, Department department, int[] courseIds);
        void DeleteDepartmentWithCourses(int id);
    }
}