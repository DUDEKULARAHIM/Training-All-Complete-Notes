using EFEmployeeLibrary.Models;
using EFEmployeeLibrary.Repos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Identity.Client;

namespace EmployeeRazorApp.Pages.Employees
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Employee Employee { get; set; }
        IEmployeeRepository empRepo = new EFEmployeeRepository();
        public void OnGet()
        {
            Employee = new Employee();
        }
        public IActionResult OnPost()
        {
            empRepo.AddEmployee(Employee);
            return RedirectToPage("/Employees/Index");
        }
    }
}
