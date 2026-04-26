using CIN_TASK.Models;
using CIN_TASK.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CIN_TASK.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ActorController : Controller
    {
        private readonly IGenericRepository<Actor> _actorRepo;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ActorController(IGenericRepository<Actor> actorRepo, IWebHostEnvironment webHostEnvironment)
        {
            _actorRepo = actorRepo;
            _webHostEnvironment = webHostEnvironment;
        }

        
        public async Task<IActionResult> Index()
        {
            var actors = await _actorRepo.GetAllAsync();
            return View(actors);
        }

        
        public IActionResult Create() => View();

       
        [HttpPost]
        public async Task<IActionResult> Create(Actor actor, IFormFile? profilePicture)
        {
            if (profilePicture != null)
            {
                actor.ProfilePicture = UploadImage(profilePicture);
            }
            await _actorRepo.AddAsync(actor);
            await _actorRepo.SaveAsync();
            return RedirectToAction(nameof(Index));
        }

        
        public async Task<IActionResult> Edit(int id)
        {
            var actor = await _actorRepo.GetByIdAsync(id);
            if (actor == null) return NotFound();
            return View(actor);
        }

        
        [HttpPost]
        public async Task<IActionResult> Edit(Actor actor, IFormFile? profilePicture)
        {
            if (profilePicture != null)
            {
                
                if (!string.IsNullOrEmpty(actor.ProfilePicture))
                    DeleteImage(actor.ProfilePicture);

                actor.ProfilePicture = UploadImage(profilePicture);
            }
            _actorRepo.Update(actor);
            await _actorRepo.SaveAsync();
            return RedirectToAction(nameof(Index));
        }

        
        public async Task<IActionResult> Delete(int id)
        {
            var actor = await _actorRepo.GetByIdAsync(id);
            if (actor != null)
            {
                if (!string.IsNullOrEmpty(actor.ProfilePicture))
                    DeleteImage(actor.ProfilePicture);

                _actorRepo.Delete(actor);
                await _actorRepo.SaveAsync();
            }
            return RedirectToAction(nameof(Index));
        }

       
        private string UploadImage(IFormFile file)
        {
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string path = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);
            using (var stream = new FileStream(path, FileMode.Create))
            {
                file.CopyTo(stream);
            }
            return fileName;
        }

       
        private void DeleteImage(string fileName)
        {
            string path = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
        }
    }
}
