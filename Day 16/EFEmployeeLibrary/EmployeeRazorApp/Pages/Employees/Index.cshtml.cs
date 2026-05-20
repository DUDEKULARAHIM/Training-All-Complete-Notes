using EFEmployeeLibrary.Models;
using EFEmployeeLibrary.Repos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EmployeeRazorApp.Pages.Employees
{
    public class IndexModel : PageModel
    {
        public List<Employee> employees = new List<Employee>();
        IEmployeeRepository empRepo = new EFEmployeeRepository();
        public void OnGet()
        {
            employees = empRepo.GetAllEmployees();
        }
    }
}
