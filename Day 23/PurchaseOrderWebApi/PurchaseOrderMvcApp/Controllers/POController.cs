using Microsoft.AspNetCore.Mvc;
using PurchaseOrderMvcApp.Models;

namespace PurchaseOrderMvcApp.Controllers
{
    public class POController : Controller {
        static HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5290/api/POMaster/") };
        public async Task<ActionResult> Index() {
            List<POMaster>? masters = await client.GetFromJsonAsync<List<POMaster>>("");
            return View(masters);
        }
        public async Task<ActionResult> Details(string pono) {
            POMaster? master = await client.GetFromJsonAsync<POMaster>($"ByPO/{pono}");
            return View(master);
        }
        public ActionResult Create() {
            POMaster master = new POMaster();
            return View(master);
        }
        [HttpPost]
        public async Task<ActionResult> Create(POMaster master) {
            try {
                await client.PostAsJsonAsync<POMaster>("", master);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        [Route("PO/Edit/{pono}")]
        public async Task<ActionResult> Edit(string pono) {
            POMaster? master = await client.GetFromJsonAsync<POMaster>($"ByPO/{pono}");
            return View(master);
        }
        [Route("PO/Edit/{pono}")]
        [HttpPost]
        public async Task<ActionResult> Edit(string pono, POMaster master) {
            try {
                await client.PutAsJsonAsync<POMaster>(pono, master);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        [Route("PO/Delete/{pono}")]
        public async Task<ActionResult> Delete(string pono) {
            POMaster? master = await client.GetFromJsonAsync<POMaster>($"ByPO/{pono}");
            return View(master);
        }
        [Route("PO/Delete/{pono}")]
        [HttpPost]
        public async Task<ActionResult> Delete(string pono, object x) {
            try {
                await client.DeleteAsync(pono);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        public async Task<ActionResult> BySupplier(string sno) {
            List<POMaster>? masters = await client.GetFromJsonAsync<List<POMaster>>($"BySupl/{sno}");
            return View(masters);
        }
    }
}
