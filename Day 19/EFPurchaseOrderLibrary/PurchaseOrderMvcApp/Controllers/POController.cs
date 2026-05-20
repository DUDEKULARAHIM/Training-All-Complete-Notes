using EFPurchaseOrderLibrary.Models;
using EFPurchaseOrderLibrary.Repos;
using Microsoft.AspNetCore.Mvc;

namespace PurchaseOrderMvcApp.Controllers
{
    public class POController : Controller {
        IPOMasterRepository masterRepo;
        public POController(IPOMasterRepository repository) {
            masterRepo = repository;
        }
        public async Task<ActionResult> Index() {
            List<POMaster> masters = await masterRepo.GetAllPOMastersAsync();
            return View(masters);
        }
        public ActionResult Create() {
            POMaster master = new POMaster();
            return View(master);
        }
        [HttpPost]
        public async Task<ActionResult> Create(POMaster master) {
            try {
                await masterRepo.AddPOMasterAsync(master);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        public async Task<ActionResult> Details(string pono) {
            POMaster master = await masterRepo.GetPOMasterAsync(pono);
            return View(master);
        }
        [Route("PO/Edit/{pono}")]
        public async Task<ActionResult> Edit(string pono) {
            POMaster master = await masterRepo.GetPOMasterAsync(pono);
            return View(master);
        }
        [Route("PO/Edit/{pono}")]
        [HttpPost]
        public async Task<ActionResult> Edit(string pono, POMaster master) {
            try {
                await masterRepo.UpdatePOMasterAsync(pono, master);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
    }
}
