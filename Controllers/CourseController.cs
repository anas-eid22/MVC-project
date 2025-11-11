using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using mvcLab.Filters;
using mvcLab.Models;
using mvcLab.Repositories;

namespace mvcLab.Controllers
{
    [AddKeyToHeader("Result-Message", "this is a key from resulted")]
    public class CourseController : Controller
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IRepository<Department> _departmentRepository;
        private readonly IRepository<Instructor> _instructorRepository;

        public CourseController(
            ICourseRepository courseRepository,
            IRepository<Department> departmentRepository,
            IRepository<Instructor> instructorRepository)
        {
            _courseRepository = courseRepository;
            _departmentRepository = departmentRepository;
            _instructorRepository = instructorRepository;
        }

        public IActionResult Index()
        {
            var courses = _courseRepository.GetAllWithRelations();
            return View(courses);
        }

        public IActionResult Details(int id)
        {
            var course = _courseRepository.GetByIdWithRelations(id);

            if (course == null)
                return NotFound();

            return View(course);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Departments = new MultiSelectList(_departmentRepository.GetAll(), "Id", "Name");
            ViewBag.Instructors = _instructorRepository.GetAll().ToList();
            return View(new Course());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Course course, int[] selectedInstructors, int[] selectedDepartments)
        {
            ModelState.Remove("InstructorCourses");
            ModelState.Remove("DepartmentCourses");
            ModelState.Remove("StudCourses");

            if (!ModelState.IsValid)
            {
                ViewBag.Instructors = _instructorRepository.GetAll().ToList();
                ViewBag.Departments = new MultiSelectList(_departmentRepository.GetAll(), "Id", "Name");
                return View(course);
            }

            // Check for duplicate course name in selected departments
            if (selectedDepartments != null && selectedDepartments.Length > 0)
            {
                var isDuplicate = _courseRepository.IsCourseNameDuplicateInDepartments(
                    course.Name,
                    selectedDepartments
                );

                if (isDuplicate)
                {
                    ModelState.AddModelError("Name", "This course name already exists in one of the selected departments.");
                    ViewBag.Instructors = _instructorRepository.GetAll().ToList();
                    ViewBag.Departments = new MultiSelectList(_departmentRepository.GetAll(), "Id", "Name");
                    return View(course);
                }
            }

            _courseRepository.AddCourseWithRelations(course, selectedInstructors, selectedDepartments);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var course = _courseRepository.GetByIdWithRelations(id);

            if (course == null)
                return NotFound();

            var allInstructors = _instructorRepository.GetAll().ToList();
            var selectedIds = course.InstructorCourses?.Select(ic => ic.InstructorId).ToList() ?? new List<int?>();

            ViewBag.Instructors = allInstructors;
            ViewBag.SelectedInstructors = selectedIds;
            ViewBag.Departments = new MultiSelectList(
                _departmentRepository.GetAll(),
                "Id",
                "Name",
                course.DepartmentCourses?.Select(dc => dc.DepartmentId)
            );

            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Course course, int[] selectedInstructors, int[] selectedDepartments)
        {
            if (id != course.Num)
                return NotFound();

            ModelState.Remove("InstructorCourses");
            ModelState.Remove("DepartmentCourses");
            ModelState.Remove("StudCourses");

            if (!ModelState.IsValid)
            {
                ViewBag.Instructors = _instructorRepository.GetAll().ToList();
                ViewBag.SelectedInstructors = selectedInstructors;
                ViewBag.Departments = new MultiSelectList(
                    _departmentRepository.GetAll(),
                    "Id",
                    "Name",
                    selectedDepartments
                );
                return View(course);
            }

            // Check for duplicate course name (excluding current course)
            if (selectedDepartments != null && selectedDepartments.Length > 0)
            {
                var isDuplicate = _courseRepository.IsCourseNameDuplicateInDepartments(
                    course.Name,
                    selectedDepartments,
                    course.Num
                );

                if (isDuplicate)
                {
                    ModelState.AddModelError("Name", "This course name already exists in one of the selected departments.");
                    ViewBag.Instructors = _instructorRepository.GetAll().ToList();
                    ViewBag.SelectedInstructors = selectedInstructors;
                    ViewBag.Departments = new MultiSelectList(_departmentRepository.GetAll(), "Id", "Name", selectedDepartments);
                    return View(course);
                }
            }

            _courseRepository.UpdateCourseWithInstructors(id, course, selectedInstructors);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var course = _courseRepository.GetByIdWithRelations(id);

            if (course == null)
                return NotFound();

            _courseRepository.DeleteCourseWithRelations(id);
            return RedirectToAction(nameof(Index));
        }
    }
}   