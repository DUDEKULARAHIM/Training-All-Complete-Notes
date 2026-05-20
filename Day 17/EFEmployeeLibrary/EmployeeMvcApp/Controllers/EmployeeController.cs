using EFEmployeeLibrary.Models;
using EFEmployeeLibrary.Repos;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeMvcApp.Controllers
{
    public class EmployeeController : Controller {
        IEmployeeRepository empRepo;
        public EmployeeController(IEmployeeRepository repository) {
            empRepo = repository;
        }
        public ActionResult Index() {
            List<Employee> employees = empRepo.GetAllEmployees();
            return View(employees);
        }
        public ActionResult Details(int id) {
            Employee employee = empRepo.GetEmployee(id);
            return View(employee);
        }
        public ActionResult Create() {
            Employee employee = new Employee();
            return View(employee);
        }
        [HttpPost]
        public ActionResult Create(Employee employee) {
            try {
                empRepo.AddEmployee(employee);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        public ActionResult Edit(int id) {
            Employee employee = empRepo.GetEmployee(id);
            return View(employee);
        }
        [HttpPost]
        public ActionResult Edit(int id, Employee employee) {
            try {
                empRepo.UpdateEmployee(id, employee);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        public ActionResult Delete(int id) {
            Employee employee = empRepo.GetEmployee(id);
            return View(employee);
        }
        [HttpPost]
        public ActionResult Delete(int id, object x) {
            try {
                empRepo.DeleteEmployee(id);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
    }
}
