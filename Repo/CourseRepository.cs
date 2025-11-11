using Microsoft.EntityFrameworkCore;
using mvcLab.Models;

namespace mvcLab.Repositories
{
    public class CourseRepository : Repository<Course>, ICourseRepository
    {
        public CourseRepository(ApplicationDbContext context) : base(context)
        {
        }

        public IEnumerable<Course> GetAllWithRelations()
        {
            return _context.Courses
                .Include(c => c.StudCourses)
                    .ThenInclude(sc => sc.Student)
                .Include(c => c.InstructorCourses)
                    .ThenInclude(ic => ic.Instructor)
                .Include(c => c.DepartmentCourses)
                    .ThenInclude(dc => dc.Department)
                .ToList();
        }

        public Course GetByIdWithRelations(int id)
        {
            return _context.Courses
                .Include(c => c.StudCourses)
                    .ThenInclude(sc => sc.Student)
                .Include(c => c.InstructorCourses)
                    .ThenInclude(ic => ic.Instructor)
                .Include(c => c.DepartmentCourses)
                    .ThenInclude(dc => dc.Department)
                .FirstOrDefault(c => c.Num == id);
        }

        public void AddCourseWithRelations(Course course, int[] instructorIds, int[] departmentIds)
        {
            _context.Courses.Add(course);
            _context.SaveChanges();

            if (instructorIds != null && instructorIds.Length > 0)
            {
                foreach (var instructorId in instructorIds)
                {
                    _context.InstructorCourses.Add(new InstructorCourse
                    {
                        InstructorId = instructorId,
                        CourseId = course.Num
                    });
                }
            }

            if (departmentIds != null && departmentIds.Length > 0)
            {
                foreach (var deptId in departmentIds)
                {
                    _context.DepartmentCourses.Add(new DepartmentCourse
                    {
                        DepartmentId = deptId,
                        CourseId = course.Num
                    });
                }
            }

            _context.SaveChanges();
        }

        public void UpdateCourseWithInstructors(int id, Course course, int[] instructorIds)
        {
            var existingCourse = _context.Courses
                .Include(c => c.InstructorCourses)
                .FirstOrDefault(c => c.Num == id);

            if (existingCourse != null)
            {
                existingCourse.Name = course.Name;
                existingCourse.Description = course.Description;
                existingCourse.Degree = course.Degree;
                existingCourse.MinDegree = course.MinDegree;

                _context.InstructorCourses.RemoveRange(existingCourse.InstructorCourses);

                if (instructorIds != null && instructorIds.Length > 0)
                {
                    foreach (var insId in instructorIds)
                    {
                        _context.InstructorCourses.Add(new InstructorCourse
                        {
                            CourseId = id,
                            InstructorId = insId
                        });
                    }
                }

                _context.SaveChanges();
            }
        }

        public void DeleteCourseWithRelations(int id)
        {
            var course = _context.Courses
                .Include(c => c.StudCourses)
                .Include(c => c.InstructorCourses)
                .Include(c => c.DepartmentCourses)
                .FirstOrDefault(c => c.Num == id);

            if (course != null)
            {
                _context.StudCourses.RemoveRange(course.StudCourses);
                _context.InstructorCourses.RemoveRange(course.InstructorCourses);
                _context.DepartmentCourses.RemoveRange(course.DepartmentCourses);
                _context.Courses.Remove(course);
                _context.SaveChanges();
            }
        }

        public bool IsCourseNameDuplicateInDepartments(string courseName, int[] departmentIds, int? excludeCourseId = null)
        {
            if (departmentIds == null || departmentIds.Length == 0)
                return false;

            var query = _context.DepartmentCourses
                .Include(dc => dc.Course)
                .Where(dc => departmentIds.Contains(dc.DepartmentId ?? 0) &&
                            dc.Course.Name == courseName);

            if (excludeCourseId.HasValue)
            {
                query = query.Where(dc => dc.Course.Num != excludeCourseId.Value);
            }

            return query.Any();
        }
    }
}