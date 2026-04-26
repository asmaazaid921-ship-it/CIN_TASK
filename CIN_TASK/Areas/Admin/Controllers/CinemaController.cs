using Microsoft.AspNetCore.Mvc;
using CIN_TASK.Models;
using Microsoft.AspNetCore.Hosting;
using CIN_TASK.Repositories;

namespace CIN_TASK.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CinemaController : Controller
    {
        private readonly IGenericRepository<Cinema> _cinemaRepo;

        private readonly IWebHostEnvironment _webHostEnvironment;
        public CinemaController(IGenericRepository<Cinema> cinemaRepo, IWebHostEnvironment webHostEnvironment)
        {
           
            _cinemaRepo = cinemaRepo;
            _webHostEnvironment = webHostEnvironment;
        }

        
        public async Task<IActionResult> Index()
        {
            var cinemas = await _cinemaRepo.GetAllAsync();
            return View(cinemas);
        }

        
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

       
        [HttpPost]
       
        public async Task<IActionResult> Create(Cinema cinema)
        {

            if (ModelState.IsValid)
            {
                if (cinema.LogoFile != null)
                {

                    string wwwRootPath = _webHostEnvironment.WebRootPath;


                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(cinema.LogoFile.FileName);
                    string path = Path.Combine(wwwRootPath, "images", fileName);


                    using (var fileStream = new FileStream(path, FileMode.Create))
                    {
                        await cinema.LogoFile.CopyToAsync(fileStream);
                    }


                    cinema.Logo = fileName;
                }

                await _cinemaRepo.AddAsync(cinema);


                await _cinemaRepo.SaveAsync();


                return RedirectToAction(nameof(Index));

            }

                return View(cinema);
            
        }

        
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var cinema = await _cinemaRepo.GetByIdAsync(id);
            if (cinema != null)
            {
                _cinemaRepo.Delete(cinema);
                await _cinemaRepo.SaveAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var cinema = await _cinemaRepo.GetByIdAsync(id);
            if (cinema == null)
            {
                return NotFound();
            }
            return View(cinema);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Cinema cinema)
        {
            if (id != cinema.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _cinemaRepo.Update(cinema); 
                await _cinemaRepo.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cinema);
        }
    }
    
}
