using EFInstituteLibrary.Models;
using EFInstituteLibrary.Repos;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.AspNetCore.Mvc;

namespace InstituteMvcApp.Controllers
{
    public class StudentController : Controller {
        IStudentRepository studentRepo;
        public StudentController(IStudentRepository repository) {
            studentRepo = repository;
        }
        public async Task<ActionResult> Index() {
            List<Student> students = await studentRepo.GetAllStudentsAsync();
            return View(students);
        }
        public ActionResult Create() {
            Student student = new Student();
            return View(student);
        }
        [HttpPost]
        public async Task<ActionResult> Create(Student student) {
            try {
                await studentRepo.AddStudentAsync(student);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        public async Task<ActionResult> Details(int rno) {
            Student student = await studentRepo.GetStudentAsync(rno);
            return View(student);
        }
        [Route("Student/Edit/{rno}")]
        public async Task<ActionResult> Edit(int rno) {
            Student student = await studentRepo.GetStudentAsync(rno);
            return View(student);
        }
        [Route("Student/Edit/{rno}")]
        [HttpPost]
        public async Task<ActionResult> Edit(int rno, Student student) {
            try {
                await studentRepo.UpdateStudentAsync(rno, student);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        [Route("Student/Delete/{rno}")]
        public async Task<ActionResult> Delete(int rno) {
            Student student = await studentRepo.GetStudentAsync(rno);
            return View(student);
        }
        [Route("Student/Delete/{rno}")]
        [HttpPost]
        public async Task<ActionResult> Delete(int rno, object x) {
            try {
                await studentRepo.DeleteStudentAsync(rno);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        public async Task<ActionResult> ByBatch(string bid) {
            List<Student> students = await studentRepo.GetStudentsByBatchAsync(bid);
            return View(students);
        }
    }
}
