using CallWebApiMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;

namespace CallWebApiMvcApp.Controllers
{
    public class PostController : Controller {
        static HttpClient client = new HttpClient() { BaseAddress = new Uri("https://jsonplaceholder.typicode.com/posts/") };
        public async Task<ActionResult> Index() {
            List<Post>? posts = await client.GetFromJsonAsync<List<Post>>("");
            return View(posts);
        }
        public async Task<ActionResult> Details(int id) {
            Post? post = await client.GetFromJsonAsync<Post>(id.ToString());
            return View(post);
        }
        public ActionResult Create() {
            Post post = new Post();
            return View(post);
        }
        [HttpPost]
        public async Task<ActionResult> Create(Post post) {
            try {
                await client.PostAsJsonAsync<Post>("", post);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        public async Task<ActionResult> Edit(int id) {
            Post? post = await client.GetFromJsonAsync<Post>(id.ToString());
            return View(post);
        }
        [HttpPost]
        public async Task<ActionResult> Edit(int id, Post post) {
            try {
                await client.PutAsJsonAsync<Post>(id.ToString(), post);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        public async Task<ActionResult> Delete(int id) {
            Post? post = await client.GetFromJsonAsync<Post>(id.ToString());
            return View(post);
        }
        [HttpPost]
        public async Task<ActionResult> Delete(int id, object x) {
            try {
                await client.DeleteAsync(id.ToString());
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
    }
}
