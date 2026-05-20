using EFEmployeeLibrary.Models;
using EFEmployeeLibrary.Repos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EmployeeRazorApp.Pages.Employees
{
    public class DeleteModel : PageModel
    {
        public Employee Employee { get; set; }
        IEmployeeRepository empRepo;
        public DeleteModel(IEmployeeRepository repository)
        {
            empRepo = repository;
        }
        static int empId;
        public void OnGet(int eid)
        {
            empId = eid;
            Employee = empRepo.GetEmployee(eid);
        }
        public IActionResult OnPost()
        {
            empRepo.DeleteEmployee(empId);
            return RedirectToPage("/Employees/Index");
        }
    }
}
