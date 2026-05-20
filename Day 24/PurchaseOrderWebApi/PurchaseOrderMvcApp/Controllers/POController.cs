using Microsoft.AspNetCore.Mvc;
using PurchaseOrderMvcApp.Models;

namespace PurchaseOrderMvcApp.Controllers
{
    public class POController : Controller {
        static HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5290/api/POMaster/") };
        static HttpClient client2 = new HttpClient() { BaseAddress = new Uri("http://localhost:5290/api/PODetail/") };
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
        public async Task<ActionResult> DetailIndex(string pono) {
            List<PODetail>? details;
            try {
                details = await client2.GetFromJsonAsync<List<PODetail>>($"ByPO/{pono}");
            }
            catch {
                details = new List<PODetail>();
            }
            ViewData["PONO"] = pono;
            //ViewBag.PONO = pono;
            return View(details);
        }
        public ActionResult DetailCreate(string pono) {
            PODetail detail = new PODetail();
            detail.PONo = pono;
            return View(detail);
        }
        [HttpPost]
        public async Task<ActionResult> DetailCreate(PODetail detail) {
            try {
                await client2.PostAsJsonAsync<PODetail>("", detail);
                return RedirectToAction(nameof(DetailIndex), new { pono = detail.PONo });
            }
            catch {
                return View();
            }
        }
        public async Task<ActionResult> DetailDetails(string pono, string icode) {
            PODetail? detail = await client2.GetFromJsonAsync<PODetail>($"{pono}/{icode}");
            return View(detail);
        }
        [Route("PO/DetailEdit/{pono}/{icode}")]
        public async Task<ActionResult> DetailEdit(string pono, string icode) {
            PODetail? detail = await client2.GetFromJsonAsync<PODetail>($"{pono}/{icode}");
            return View(detail);
        }
        [Route("PO/DetailEdit/{pono}/{icode}")]
        [HttpPost]
        public async Task<ActionResult> DetailEdit(string pono, string icode, PODetail detail) {
            try {
                await client2.PutAsJsonAsync<PODetail>($"{pono}/{icode}", detail);
                return RedirectToAction(nameof(DetailIndex), new { pono = pono });
            }
            catch {
                return View();
            }
        }
        [Route("PO/DetailDelete/{pono}/{icode}")]
        public async Task<ActionResult> DetailDelete(string pono, string icode) {
            PODetail? detail = await client2.GetFromJsonAsync<PODetail>($"{pono}/{icode}");
            return View(detail);
        }
        [Route("PO/DetailDelete/{pono}/{icode}")]
        [HttpPost]
        public async Task<ActionResult> DetailDelete(string pono, string icode, object x) {
            try {
                await client2.DeleteAsync($"{pono}/{icode}");
                return RedirectToAction(nameof(DetailIndex), new { pono = pono });
            }
            catch {
                return View();
            }
        }
    }
}
