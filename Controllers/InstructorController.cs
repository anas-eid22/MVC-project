using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using mvcLab.Models;
using mvcLab.Repositories;

namespace mvcLab.Controllers
{
    public class InstructorController : Controller
    {
        private readonly IInstructorRepository _instructorRepository;
        private readonly IRepository<Department> _departmentRepository;
        private readonly IRepository<Course> _courseRepository;

        public InstructorController(
            IInstructorRepository instructorRepository,
            IRepository<Department> departmentRepository,
            IRepository<Course> courseRepository)
        {
            _instructorRepository = instructorRepository;
            _departmentRepository = departmentRepository;
            _courseRepository = courseRepository;
        }

        public IActionResult Index()
        {
            var instructors = _instructorRepository.GetAllWithRelations();
            return View(instructors);
        }

        public IActionResult Details(int id)
        {
            var instructor = _instructorRepository.GetByIdWithRelations(id);

            if (instructor == null)
                return NotFound();

            return View(instructor);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.DepartmentId = new SelectList(_departmentRepository.GetAll(), "Id", "Name");
            ViewBag.Courses = new MultiSelectList(_courseRepository.GetAll(), "Num", "Name");
            return View(new Instructor());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Instructor instructor, int[] selectedCourses)
        {
            ModelState.Remove("InstructorCourses");
            ModelState.Remove("Department");

            if (!ModelState.IsValid)
            {
                ViewBag.DepartmentId = new SelectList(_departmentRepository.GetAll(), "Id", "Name", instructor.DepartmentId);
                ViewBag.Courses = new MultiSelectList(_courseRepository.GetAll(), "Num", "Name", selectedCourses);
                return View(instructor);
            }

            try
            {
                _instructorRepository.AddInstructorWithCourses(instructor, selectedCourses);
                TempData["Success"] = "Instructor created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while saving the instructor.");
                ViewBag.DepartmentId = new SelectList(_departmentRepository.GetAll(), "Id", "Name", instructor.DepartmentId);
                ViewBag.Courses = new MultiSelectList(_courseRepository.GetAll(), "Num", "Name", selectedCourses);
                return View(instructor);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var instructor = _instructorRepository.GetByIdWithRelations(id);

            if (instructor == null)
                return NotFound();

            if (User.IsInRole("Instructor"))
            {
                if (User.Identity.Name != instructor.Email)
                    return Forbid();
            }


            ViewBag.IsAdmin = User.IsInRole("Admin");

            ViewBag.DepartmentId = new SelectList(_departmentRepository.GetAll(), "Id", "Name", instructor.DepartmentId);
            ViewBag.Courses = new MultiSelectList(
                _courseRepository.GetAll(),
                "Num",
                "Name",
                instructor.InstructorCourses?.Select(ic => ic.CourseId)
            );

            return View(instructor);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Instructor instructor, int[] selectedCourses)
        {
            if (id != instructor.Id)
                return NotFound();

            if (User.IsInRole("Instructor"))
            {
                var existing = _instructorRepository.GetByIdWithRelations(id);

                if (User.Identity.Name != existing.Email)
                    return Forbid();

                instructor.Salary = existing.Salary;
            }

            ModelState.Remove("InstructorCourses");
            ModelState.Remove("Department");

            if (!ModelState.IsValid)
            {
                ViewBag.DepartmentId = new SelectList(_departmentRepository.GetAll(), "Id", "Name", instructor.DepartmentId);
                ViewBag.Courses = new MultiSelectList(_courseRepository.GetAll(), "Num", "Name", selectedCourses);
                return View(instructor);
            }

            try
            {
                _instructorRepository.UpdateInstructorWithCourses(id, instructor, selectedCourses);
                TempData["Success"] = "Instructor updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "An error occurred while updating the instructor.");
                ViewBag.DepartmentId = new SelectList(_departmentRepository.GetAll(), "Id", "Name", instructor.DepartmentId);
                ViewBag.Courses = new MultiSelectList(_courseRepository.GetAll(), "Num", "Name", selectedCourses);
                return View(instructor);
            }
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            var instructor = _instructorRepository.GetByIdWithRelations(id);

            if (instructor == null)
                return NotFound();

            _instructorRepository.DeleteInstructorWithCourses(id);
            TempData["Success"] = "Instructor deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}