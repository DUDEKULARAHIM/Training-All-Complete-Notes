using EFInstituteLibrary.Models;
using EFInstituteLibrary.Repos;
using Microsoft.AspNetCore.Mvc;

namespace InstituteMvcApp.Controllers
{
    public class BatchController : Controller {
        IBatchRepository batchRepo;
        public BatchController(IBatchRepository repository) {
            batchRepo = repository;
        }
        public async Task<ActionResult> Index() {
            List<Batch> batches = await batchRepo.GetAllBatchesAsync();
            return View(batches);
        }
        public ActionResult Create() {
            Batch batch = new Batch();
            return View(batch);
        }
        [HttpPost]
        public async Task<ActionResult> Create(Batch batch) {
            try {
                await batchRepo.AddBatchAsync(batch);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        public async Task<ActionResult> Details(string bid) {
            Batch batch = await batchRepo.GetBatchAsync(bid);
            return View(batch);
        }
        [Route("Batch/Edit/{bid}")]
        public async Task<ActionResult> Edit(string bid) {
            Batch batch = await batchRepo.GetBatchAsync(bid);
            return View(batch);
        }
        [Route("Batch/Edit/{bid}")]
        [HttpPost]
        public async Task<ActionResult> Edit(string bid, Batch batch) {
            try {
                await batchRepo.UpdateBatchAsync(bid, batch);
                return RedirectToAction(nameof(Index));
            }   
            catch {
                return View();
            }
        }
        [Route("Batch/Delete/{bid}")]
        public async Task<ActionResult> Delete(string bid) {
            Batch batch = await batchRepo.GetBatchAsync(bid);
            return View(batch);
        }
        [Route("Batch/Delete/{bid}")]
        [HttpPost]
        public async Task<ActionResult> Delete(string bid, object x) {
            try {
                await batchRepo.DeleteBatchAsync(bid);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        public async Task<ActionResult> ByCourse(string cid) {
            List<Batch> batches = await batchRepo.GetBatchesByCourseAsync(cid);
            return View(batches);
        }
    }
}
