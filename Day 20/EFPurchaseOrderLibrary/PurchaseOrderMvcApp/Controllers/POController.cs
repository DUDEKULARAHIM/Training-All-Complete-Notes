using EFPurchaseOrderLibrary.Models;
using EFPurchaseOrderLibrary.Repos;
using Microsoft.AspNetCore.Mvc;

namespace PurchaseOrderMvcApp.Controllers
{
    public class POController : Controller {
        IPOMasterRepository masterRepo;
        IPODetailRepository detailRepo;
        public POController(IPOMasterRepository repository, IPODetailRepository detailRepository) {
            masterRepo = repository;
            detailRepo = detailRepository;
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
        [Route("PO/Delete/{pono}")]
        public async Task<ActionResult> Delete(string pono) {
            POMaster master = await masterRepo.GetPOMasterAsync(pono);
            return View(master);
        }
        [Route("PO/Delete/{pono}")]
        [HttpPost]
        public ActionResult Delete(string pono, object x) {
            try {
                masterRepo.DeletePOMasterAsync(pono);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        public async Task<ActionResult> BySupplier(string sno) {
            List<POMaster> masters = await masterRepo.GetPOMastersBySuplAsync(sno);
            return View(masters);
        }
        public async Task<ActionResult> ItemIndex(string pono) {
            List<PODetail> details;
            try {
                details = await detailRepo.GetPODetailsByPOAsync(pono);
            }
            catch {
                details = new List<PODetail>();
            }
            ViewData["PONO"] = pono;
            return View(details);
        }
        public ActionResult CreateDetail(string pono) {
            PODetail detail = new PODetail();
            detail.PONo = pono;
            return View(detail);
        }
        [HttpPost]
        public async Task<ActionResult> CreateDetail(PODetail detail) {
            try {
                await detailRepo.AddPODetailAsync(detail);
                return RedirectToAction(nameof(ItemIndex), new { pono = detail.PONo });
            }
            catch {
                return View();
            }
        }
        public async Task<ActionResult> DetailDetails(string pono, string icode) {
            PODetail detail = await detailRepo.GetPODetailAsync(pono, icode);
            return View(detail);
        }
        [Route("PO/DetailEdit/{pono}/{icode}")]
        public async Task<ActionResult> DetailEdit(string pono, string icode) {
            PODetail detail = await detailRepo.GetPODetailAsync(pono, icode);
            return View(detail);
        }
        [Route("PO/DetailEdit/{pono}/{icode}")]
        [HttpPost]
        public async Task<ActionResult> DetailEdit(string pono, string icode, PODetail detail) {
            try {
                await detailRepo.UpdatePODetailAsync(pono, icode, detail);
                return RedirectToAction(nameof(ItemIndex), new { pono = pono });
            }   
            catch {
                return View();
            }
        }
        [Route("PO/DetailDelete/{pono}/{icode}")]
        public async Task<ActionResult> DetailDelete(string pono, string icode) {
            PODetail detail = await detailRepo.GetPODetailAsync(pono, icode);
            return View(detail);
        }
        [Route("PO/DetailDelete/{pono}/{icode}")]
        [HttpPost]
        public async Task<ActionResult> DetailDelete(string pono, string icode, object x) {
            try {
                await detailRepo.DeletePODetailAsync(pono, icode);
                return RedirectToAction(nameof(ItemIndex), new { pono = pono });
            }   
            catch {
                return View();
            }
        }
        public async Task<ActionResult> DetailByItem(string icode) {
            List<PODetail> details = await detailRepo.GetPODetailsByItemAsync(icode);
            return View(details);
        }
    }
}
