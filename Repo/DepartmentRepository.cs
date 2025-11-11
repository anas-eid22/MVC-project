using Microsoft.EntityFrameworkCore;
using mvcLab.Models;

namespace mvcLab.Repositories
{
    public class DepartmentRepository : Repository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public IEnumerable<Department> GetAllWithRelations()
        {
            return _context.Departments
                .Include(d => d.Instructors)
                .Include(d => d.Students)
                .Include(d => d.DepartmentCourses)
                    .ThenInclude(dc => dc.Course)
                .ToList();
        }

        public Department GetByIdWithRelations(int id)
        {
            return _context.Departments
                .Include(d => d.Instructors)
                .Include(d => d.Students)
                .Include(d => d.DepartmentCourses)
                    .ThenInclude(dc => dc.Course)
                .FirstOrDefault(d => d.Id == id);
        }

        public void AddDepartmentWithCourses(Department department, int[] courseIds)
        {
            _context.Departments.Add(department);
            _context.SaveChanges();

            if (courseIds != null && courseIds.Length > 0)
            {
                foreach (var courseId in courseIds)
                {
                    _context.DepartmentCourses.Add(new DepartmentCourse
                    {
                        DepartmentId = department.Id,
                        CourseId = courseId
                    });
                }
                _context.SaveChanges();
            }
        }

        public void UpdateDepartmentWithCourses(int id, Department department, int[] courseIds)
        {
            var existing = _context.Departments
                .Include(d => d.DepartmentCourses)
                .FirstOrDefault(d => d.Id == id);

            if (existing != null)
            {
                existing.Name = department.Name;
                existing.Manager = department.Manager;
                existing.Location = department.Location;

                _context.DepartmentCourses.RemoveRange(existing.DepartmentCourses);

                if (courseIds != null && courseIds.Length > 0)
                {
                    foreach (var courseId in courseIds)
                    {
                        _context.DepartmentCourses.Add(new DepartmentCourse
                        {
                            DepartmentId = id,
                            CourseId = courseId
                        });
                    }
                }

                _context.SaveChanges();
            }
        }

        public void DeleteDepartmentWithCourses(int id)
        {
            var department = _context.Departments
                .Include(d => d.DepartmentCourses)
                .FirstOrDefault(d => d.Id == id);

            if (department != null)
            {
                _context.DepartmentCourses.RemoveRange(department.DepartmentCourses);
                _context.Departments.Remove(department);
                _context.SaveChanges();
            }
        }
    }
}