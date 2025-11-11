using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using mvcLab.Models;
using mvcLab.Repositories;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace mvcLab.Controllers
{
    [Authorize] 
    public class StudentController : Controller
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IRepository<Department> _departmentRepository;
        private readonly IRepository<Course> _courseRepository;
        private readonly ILogger<StudentController> _logger;

        public StudentController(
            IStudentRepository studentRepository,
            IRepository<Department> departmentRepository,
            IRepository<Course> courseRepository,
            ILogger<StudentController> logger)
        {
            _studentRepository = studentRepository;
            _departmentRepository = departmentRepository;
            _courseRepository = courseRepository;
            _logger = logger;
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            var students = _studentRepository.GetAllWithDepartmentAndCourses();
            return View(students);
        }

        [Authorize(Roles = "Admin,Student")]
        public IActionResult Details(int id)
        {
            var student = _studentRepository.GetByIdWithDepartmentAndCourses(id);
            if (student == null) return NotFound();

            if (User.IsInRole("Student"))
            {
                var loggedInEmail = User.Identity?.Name;
                if (student.Email != loggedInEmail)
                {
                    return NotFound();
                }
            }

            return View(student);
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Departments = new SelectList(_departmentRepository.GetAll(), "Id", "Name");
            ViewBag.Courses = _courseRepository.GetAll().ToList(); // رجعنا List<Course>
            return View(new Student());
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student, int[] selectedCourses)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = new SelectList(_departmentRepository.GetAll(), "Id", "Name", student.DepartmentId);
                ViewBag.Courses = _courseRepository.GetAll().ToList();
                return View(student);
            }

            _studentRepository.AddStudentWithCourses(student, selectedCourses);
            return RedirectToAction(nameof(Index));
        }


        [Authorize(Roles = "Admin,Student")]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = _studentRepository.GetByIdWithDepartmentAndCourses(id);
            if (student == null) return NotFound();

            if (User.IsInRole("Student"))
            {
                var loggedInEmail = User.Identity?.Name;
                if (student.Email != loggedInEmail)
                {
                    return NotFound();
                }
            }

            ViewBag.Departments = new SelectList(_departmentRepository.GetAll(), "Id", "Name", student.DepartmentId);
            ViewBag.Courses = _courseRepository.GetAll().ToList(); // List<Course>
            ViewBag.SelectedCourses = student.StudCourses?.Select(sc => sc.CourseId).ToList() ?? new List<int?>();

            return View(student);
        }


        [Authorize(Roles = "Admin,Student")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Student student, int[] selectedCourses)
        {
            if (id != student.SSN) return NotFound();

            if (User.IsInRole("Student"))
            {
                var original = _studentRepository.GetByIdWithDepartmentAndCourses(id);
                student.Salary = original.Salary;
                student.DepartmentId = original.DepartmentId;
                student.Email = original.Email;
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Departments = new SelectList(_departmentRepository.GetAll(), "Id", "Name", student.DepartmentId);
                ViewBag.Courses = _courseRepository.GetAll().ToList();
                ViewBag.SelectedCourses = selectedCourses ?? new int[] { };
                return View(student);
            }

            _studentRepository.UpdateStudentWithCourses(id, student, selectedCourses);
            return RedirectToAction(nameof(Details), new { id = student.SSN });
        }


        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            _studentRepository.DeleteStudentWithCourses(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
