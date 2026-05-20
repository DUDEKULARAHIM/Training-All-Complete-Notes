using Microsoft.AspNetCore.Mvc;
using PurchaseOrderMvcApp.Models;

namespace PurchaseOrderMvcApp.Controllers
{
    public class SupplierController : Controller {
        static HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5290/api/Supplier/") };
        public async Task<ActionResult> Index() {
            List<Supplier>? suppliers = await client.GetFromJsonAsync<List<Supplier>>("");
            return View(suppliers);
        }
        public async Task<ActionResult> Details(string sno) {
            Supplier? supplier = await client.GetFromJsonAsync<Supplier>(sno);
            return View(supplier);
        }
        public ActionResult Create() {
            Supplier supplier = new Supplier();
            return View(supplier);
        }
        [HttpPost]
        public async Task<ActionResult> Create(Supplier supplier) {
            try {
                await client.PostAsJsonAsync<Supplier>("", supplier);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        [Route("Supplier/Edit/{sno}")]
        public async Task<ActionResult> Edit(string sno) {
            Supplier? supplier = await client.GetFromJsonAsync<Supplier>(sno);
            return View(supplier);
        }
        [Route("Supplier/Edit/{sno}")]
        [HttpPost]
        public async Task<ActionResult> Edit(string sno, Supplier supplier) {
            try {
                await client.PostAsJsonAsync<Supplier>(sno, supplier);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        [Route("Supplier/Delete/{sno}")]
        public async Task<ActionResult> Delete(string sno) {
            Supplier? supplier = await client.GetFromJsonAsync<Supplier>(sno);
            return View(supplier);
        }
        [Route("Supplier/Delete/{sno}")]
        [HttpPost]
        public async Task<ActionResult> Delete(string sno, object x) {
            try {
                await client.DeleteAsync(sno);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
    }
}
