using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using mvcLab.Filters;
using mvcLab.Models;
using mvcLab.Repositories;

namespace mvcLab.Controllers
{
    //[RoleAuthorize("Admin")]
    [ExecutionTimeFilter]
    [ResourceFilter]
    [ExceptionFilter]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IRepository<Course> _courseRepository;

        public DepartmentController(
            IDepartmentRepository departmentRepository,
            IRepository<Course> courseRepository)
        {
            _departmentRepository = departmentRepository;
            _courseRepository = courseRepository;
        }

        public IActionResult Index()
        {
            // Remove this line after testing
            // throw new Exception("Test Exception inside Department Index!");

            var departments = _departmentRepository.GetAllWithRelations();
            return View(departments);
        }

        public IActionResult Details(int id)
        {
            var department = _departmentRepository.GetByIdWithRelations(id);

            if (department == null)
                return NotFound();

            return View(department);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Courses = new MultiSelectList(_courseRepository.GetAll(), "Num", "Name");
            return View(new Department());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateDepartmentLocation]
        public IActionResult Create(Department department, int[] selectedCourses)
        {
            ModelState.Remove("Instructors");
            ModelState.Remove("Students");
            ModelState.Remove("DepartmentCourses");

            if (!ModelState.IsValid)
            {
                ViewBag.Courses = new MultiSelectList(_courseRepository.GetAll(), "Num", "Name", selectedCourses);
                return View(department);
            }

            try
            {
                _departmentRepository.AddDepartmentWithCourses(department, selectedCourses);
                TempData["Success"] = "Department created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "An error occurred while creating the department.");
                ViewBag.Courses = new MultiSelectList(_courseRepository.GetAll(), "Num", "Name", selectedCourses);
                return View(department);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var department = _departmentRepository.GetByIdWithRelations(id);

            if (department == null)
                return NotFound();

            ViewBag.Courses = new MultiSelectList(
                _courseRepository.GetAll(),
                "Num",
                "Name",
                department.DepartmentCourses?.Select(dc => dc.CourseId)
            );

            return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateDepartmentLocation]
        public IActionResult Edit(int id, Department department, int[] selectedCourses)
        {
            if (id != department.Id)
                return NotFound();

            ModelState.Remove("Instructors");
            ModelState.Remove("Students");
            ModelState.Remove("DepartmentCourses");

            if (!ModelState.IsValid)
            {
                ViewBag.Courses = new MultiSelectList(_courseRepository.GetAll(), "Num", "Name", selectedCourses);
                return View(department);
            }

            try
            {
                _departmentRepository.UpdateDepartmentWithCourses(id, department, selectedCourses);
                TempData["Success"] = "Department updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "An error occurred while updating the department.");
                ViewBag.Courses = new MultiSelectList(_courseRepository.GetAll(), "Num", "Name", selectedCourses);
                return View(department);
            }
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var department = _departmentRepository.GetByIdWithRelations(id);

            if (department == null)
                return NotFound();

            _departmentRepository.DeleteDepartmentWithCourses(id);
            TempData["Success"] = "Department deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult TestSession()
        {
            HttpContext.Session.SetString("UserRole", "Admin");
            var role = HttpContext.Session.GetString("UserRole");
            return Content($"Your role is: {role}");
        }
    }
}