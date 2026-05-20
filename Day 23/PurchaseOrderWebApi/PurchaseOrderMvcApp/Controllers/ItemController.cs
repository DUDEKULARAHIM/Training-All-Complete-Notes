using Microsoft.AspNetCore.Mvc;
using PurchaseOrderMvcApp.Models;

namespace PurchaseOrderMvcApp.Controllers
{
    public class ItemController : Controller
    {
        static HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5290/api/Item/") };
        public async Task<ActionResult> Index()
        {
            List<Item>? items = await client.GetFromJsonAsync<List<Item>>("");
            return View(items);
        }

    }
}
