using EFPurchaseOrderLibrary.Models;
using EFPurchaseOrderLibrary.Repos;
using Microsoft.AspNetCore.Mvc;

namespace PurchaseOrderMvcApp.Controllers
{
    public class SupplierController : Controller {
        ISupplierRepository suplRepo;
        public SupplierController(ISupplierRepository repository) {
            suplRepo = repository;
        }
        public async Task<ActionResult> Index() {
            List<Supplier> suppliers = await suplRepo.GetAllSuppliersAsync();
            return View(suppliers);
        }
        public ActionResult Create() {
            Supplier supplier = new Supplier();
            return View(supplier);
        }
        [HttpPost]
        public async Task<ActionResult> Create(Supplier supplier) {
            try {
                await suplRepo.AddSupplierAsync(supplier);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        public async Task<ActionResult> Details(string sno) {
            Supplier supplier = await suplRepo.GetSupplierAsync(sno);
            return View(supplier);
        }
        [Route("Supplier/Edit/{sno}")]
        public async Task<ActionResult> Edit(string sno) {
            Supplier supplier = await suplRepo.GetSupplierAsync(sno);
            return View(supplier);
        }
        [Route("Supplier/Edit/{sno}")]
        [HttpPost]
        public async Task<ActionResult> Edit(string sno, Supplier supplier) {
            try {
                await suplRepo.UpdateSupplierAsync(sno, supplier);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }   
        }
        [Route("Supplier/Delete/{sno}")]
        public async Task<ActionResult> Delete(string sno) {
            Supplier supplier = await suplRepo.GetSupplierAsync(sno);
            return View(supplier);
        }
        [Route("Supplier/Delete/{sno}")]
        [HttpPost]
        public async Task<ActionResult> Delete(string sno, object x) {
            try {
                await suplRepo.DeleteSupplierAsync(sno);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
    }
}
