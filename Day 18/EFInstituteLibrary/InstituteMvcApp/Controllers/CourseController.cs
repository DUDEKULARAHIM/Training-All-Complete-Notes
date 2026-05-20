using EFInstituteLibrary.Models;
using EFInstituteLibrary.Repos;
using Microsoft.AspNetCore.Mvc;

namespace InstituteMvcApp.Controllers
{
    public class CourseController : Controller {
        ICourseRepository courseRepo;
        public CourseController(ICourseRepository repository) {
            courseRepo = repository;
        }
        public async Task<ActionResult> Index() {
            List<Course> courses = await courseRepo.GetAllCoursesAsync();
            return View(courses);
        }
        public ActionResult Create() {
            Course course = new Course();
            return View(course);
        }
        [HttpPost]
        public async Task<ActionResult> Create(Course course) {
            try {
                await courseRepo.AddCourseAsync(course);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        public async Task<ActionResult> Details(string ccode) {
            Course course = await courseRepo.GetCourseAsync(ccode);
            return View(course);
        }
        [Route("Course/Edit/{ccode}")]
        public async Task<ActionResult> Edit(string ccode) {
            Course course = await courseRepo.GetCourseAsync(ccode);
            return View(course);
        }
        [HttpPost]
        [Route("Course/Edit/{ccode}")]
        public async Task<ActionResult> Edit(string ccode, Course course) {
            try {
                await courseRepo.UpdateCourseAsync(ccode, course);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        [Route("Course/Delete/{ccode}")]
        public async Task<ActionResult> Delete(string ccode) {
            Course course = await courseRepo.GetCourseAsync(ccode);
            return View(course);
        }
        [HttpPost]
        [Route("Course/Delete/{ccode}")]
        public async Task<ActionResult> Delete(string ccode, object x) {
            try {
                await courseRepo.DeleteCourseAsync(ccode);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
    }
}
