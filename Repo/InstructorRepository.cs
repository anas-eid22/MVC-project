using Microsoft.EntityFrameworkCore;
using mvcLab.Models;

namespace mvcLab.Repositories
{
    public class InstructorRepository : Repository<Instructor>, IInstructorRepository
    {
        public InstructorRepository(ApplicationDbContext context) : base(context)
        {
        }

        public IEnumerable<Instructor> GetAllWithRelations()
        {
            return _context.Instructors
                .Include(i => i.Department)
                .Include(i => i.InstructorCourses)
                    .ThenInclude(ic => ic.Course)
                .ToList();
        }

        public Instructor GetByIdWithRelations(int id)
        {
            return _context.Instructors
                .Include(i => i.Department)
                .Include(i => i.InstructorCourses)
                    .ThenInclude(ic => ic.Course)
                .FirstOrDefault(i => i.Id == id);
        }

        public void AddInstructorWithCourses(Instructor instructor, int[] courseIds)
        {
            _context.Instructors.Add(instructor);
            _context.SaveChanges();

            if (courseIds != null && courseIds.Length > 0)
            {
                foreach (var courseId in courseIds)
                {
                    _context.InstructorCourses.Add(new InstructorCourse
                    {
                        InstructorId = instructor.Id,
                        CourseId = courseId
                    });
                }
                _context.SaveChanges();
            }
        }

        public void UpdateInstructorWithCourses(int id, Instructor instructor, int[] courseIds)
        {
            var existing = _context.Instructors
                .Include(i => i.InstructorCourses)
                .FirstOrDefault(i => i.Id == id);

            if (existing != null)
            {
                existing.Name = instructor.Name;
                existing.Address = instructor.Address;
                existing.Age = instructor.Age;
                existing.Salary = instructor.Salary;
                existing.Degree = instructor.Degree;
                existing.DepartmentId = instructor.DepartmentId;

                _context.InstructorCourses.RemoveRange(existing.InstructorCourses);

                if (courseIds != null && courseIds.Length > 0)
                {
                    foreach (var courseId in courseIds)
                    {
                        _context.InstructorCourses.Add(new InstructorCourse
                        {
                            InstructorId = id,
                            CourseId = courseId
                        });
                    }
                }

                _context.SaveChanges();
            }
        }

        public void DeleteInstructorWithCourses(int id)
        {
            var instructor = _context.Instructors
                .Include(i => i.InstructorCourses)
                .FirstOrDefault(i => i.Id == id);

            if (instructor != null)
            {
                _context.InstructorCourses.RemoveRange(instructor.InstructorCourses);
                _context.Instructors.Remove(instructor);
                _context.SaveChanges();
            }
        }
    }
}