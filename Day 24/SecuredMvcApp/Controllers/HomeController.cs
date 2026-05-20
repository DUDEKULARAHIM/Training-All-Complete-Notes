using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecuredMvcApp.Models;

namespace SecuredMvcApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.Identity.IsAuthenticated) 
        {
            string? username = User.Identity.Name;
            //ViewBag.Username = username;
            HttpContext.Session.SetString("Username", username);
            string? role = User.Claims.ToArray()[4].Value;
            //ViewBag.Role = role;
            HttpContext.Session.SetString("Role", role);
        }
        return View();
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
