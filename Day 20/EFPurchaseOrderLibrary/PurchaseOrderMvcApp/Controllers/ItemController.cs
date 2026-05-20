using EFPurchaseOrderLibrary.Models;
using EFPurchaseOrderLibrary.Repos;
using Microsoft.AspNetCore.Mvc;

namespace PurchaseOrderMvcApp.Controllers
{
    public class ItemController : Controller {
        IItemRepository itemRepo;
        public ItemController(IItemRepository repository) {
            itemRepo = repository;
        }
        public async Task<ActionResult> Index() {
            List<Item> items = await itemRepo.GetAllItemsAsync();
            return View(items);
        }
        public ActionResult Create() {
            Item item = new Item();
            return View(item);
        }
        [HttpPost]
        public async Task<ActionResult> Create(Item item) {
            try {
                await itemRepo.AddItemAsync(item);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        public async Task<ActionResult> Details(string icode) {
            Item item = await itemRepo.GetItemAsync(icode);
            return View(item);
        }
        [Route("Item/Edit/{icode}")]
        public async Task<ActionResult> Edit(string icode) {
            Item item = await itemRepo.GetItemAsync(icode);
            return View(item);
        }
        [Route("Item/Edit/{icode}")]
        [HttpPost]
        public async Task<ActionResult> Edit(string icode, Item item) {
            try {
                await itemRepo.UpdateItemAsync(icode, item);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        [Route("Item/Delete/{icode}")]
        public async Task<ActionResult> Delete(string icode) {
            Item item = await itemRepo.GetItemAsync(icode);
            return View(item);
        }
        [Route("Item/Delete/{icode}")]
        [HttpPost]
        public async Task<ActionResult> Delete(string icode, object x) {
            try {
                await itemRepo.DeleteItemAsync(icode);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
    }
}
