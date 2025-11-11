using Microsoft.EntityFrameworkCore;
using mvcLab.Models;

namespace mvcLab.Repositories
{
    public class StudentRepository : Repository<Student>, IStudentRepository
    {
        public StudentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public IEnumerable<Student> GetAllWithDepartmentAndCourses()
        {
            return _context.Students
                .Include(s => s.Department)
                .Include(s => s.StudCourses)
                    .ThenInclude(sc => sc.Course)
                .ToList();
        }

        public Student GetByIdWithDepartmentAndCourses(int id)
        {
            return _context.Students
                .Include(s => s.Department)
                .Include(s => s.StudCourses)
                    .ThenInclude(sc => sc.Course)
                .FirstOrDefault(s => s.SSN == id);
        }

        public void AddStudentWithCourses(Student student, int[] courseIds)
        {
            _context.Students.Add(student);
            _context.SaveChanges();

            if (courseIds != null && courseIds.Length > 0)
            {
                foreach (var courseId in courseIds)
                {
                    _context.StudCourses.Add(new StudCourse
                    {
                        StudId = student.SSN,
                        CourseId = courseId,
                        Grade = 0
                    });
                }
                _context.SaveChanges();
            }
        }

        public void UpdateStudentWithCourses(int id, Student student, int[] courseIds)
        {
            _context.Update(student);

            var existingCourses = _context.StudCourses.Where(sc => sc.StudId == id);
            _context.StudCourses.RemoveRange(existingCourses);

            if (courseIds != null && courseIds.Length > 0)
            {
                foreach (var courseId in courseIds)
                {
                    _context.StudCourses.Add(new StudCourse
                    {   
                        StudId = id,
                        CourseId = courseId,
                        Grade = 0
                    });
                }
            }

            _context.SaveChanges();
        }

        public void DeleteStudentWithCourses(int id)
        {
            var student = _context.Students
                .Include(s => s.StudCourses)
                .FirstOrDefault(s => s.SSN == id);

            if (student != null)
            {
                _context.StudCourses.RemoveRange(student.StudCourses);
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
        }
    }
}