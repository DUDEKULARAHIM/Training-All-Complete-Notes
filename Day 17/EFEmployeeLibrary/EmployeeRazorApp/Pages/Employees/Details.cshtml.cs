using EFEmployeeLibrary.Models;
using EFEmployeeLibrary.Repos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EmployeeRazorApp.Pages.Employees
{
    public class DetailsModel : PageModel
    {
        public Employee emp { get; set; }
        IEmployeeRepository empRepo;
        public DetailsModel(IEmployeeRepository repository)
        {
            empRepo = repository;
        }
        public void OnGet(int eid)
        {
            emp = empRepo.GetEmployee(eid);
        }
    }
}
