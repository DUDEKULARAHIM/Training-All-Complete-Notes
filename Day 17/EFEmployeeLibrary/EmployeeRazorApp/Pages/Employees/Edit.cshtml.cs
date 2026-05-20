using EFEmployeeLibrary.Models;
using EFEmployeeLibrary.Repos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EmployeeRazorApp.Pages.Employees
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public Employee Employee { get; set; }
        IEmployeeRepository empRepo;
        public EditModel(IEmployeeRepository repository)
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
            empRepo.UpdateEmployee(empId, Employee);
            return RedirectToPage("/Employees/Index");
        }
    }
}
