using Microsoft.AspNetCore.Mvc;
using TallerPractico3_DogAPI.Services;

namespace TallerPractico3_DogAPI.Controllers
{
    public class DogsController : Controller
    {
        private readonly DogService _dogService;

        public DogsController(DogService dogService)
        {
            _dogService = dogService;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            int limit = 10;

            var dogs = await _dogService.GetBreedsAsync(page, limit);

            ViewBag.Page = page;

            return View(dogs);
        }

        public async Task<IActionResult> Editex(string id)
        {
            var dog = await _dogService.GetBreed(id);
            return View(dog);
        }
    }
}