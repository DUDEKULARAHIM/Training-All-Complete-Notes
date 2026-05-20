using EFEmployeeLibrary.Models;
using EFEmployeeLibrary.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase {
        IEmployeeRepository empRepo;
        public EmployeeController(IEmployeeRepository repository) {
            empRepo = repository;
        }
        [HttpGet]
        public ActionResult GetAll() {
            List<Employee> employees = empRepo.GetAllEmployees();
            return Ok(employees);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public ActionResult GetOne(int id) {
            try {
                Employee employee = empRepo.GetEmployee(id);
                return Ok(employee);
            }
            catch(EmployeeException ex) {
                return NotFound(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public ActionResult Insert(Employee employee) {
            try {
                empRepo.AddEmployee(employee);
                return Created($"api/Employee/{employee.EmpId}", employee);
            }
            catch (EmployeeException ex) {
                return BadRequest(ex.Message);
            }
        }
    }
}
