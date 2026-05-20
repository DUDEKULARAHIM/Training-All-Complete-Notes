using EFEmployeeLibrary.Models;
using EFEmployeeLibrary.Repos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EmployeeRazorApp.Pages.Employees
{
    public class DetailsModel : PageModel
    {
        public Employee emp { get; set; }
        IEmployeeRepository empRepo = new EFEmployeeRepository();
        public void OnGet(int eid)
        {
            emp = empRepo.GetEmployee(eid);
        }
    }
}
