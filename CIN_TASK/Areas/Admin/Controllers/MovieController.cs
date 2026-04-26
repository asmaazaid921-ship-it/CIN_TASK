using CIN_TASK.DataAcces;
using CIN_TASK.DataAccess.Enum;
using CIN_TASK.Models;
using CIN_TASK.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CIN_TASK.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MovieController : Controller
    {
        ApplicationDbContext _context=new ApplicationDbContext();
        private readonly IGenericRepository<Movie> _movieRepo;
        private readonly IGenericRepository<Cinema> _cinemaRepo;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public MovieController(IGenericRepository<Movie> movieRepo,
                               IGenericRepository<Cinema> cinemaRepo,
                               IWebHostEnvironment webHostEnvironment)
        {
            _movieRepo = movieRepo;
            _cinemaRepo = cinemaRepo;
            _webHostEnvironment = webHostEnvironment;
        }


        public async Task<IActionResult> Index()
        {
            
            var movies = await _context.Movies.Include(m => m.Cinema).ToListAsync();
            return View(movies);
        }

        public async Task<IActionResult> Create()
        {
           
            var cinemas = await _cinemaRepo.GetAllAsync();
            ViewBag.Cinemas = new SelectList(cinemas, "Id", "Name");

          
            ViewBag.Categories = new SelectList(Enum.GetValues(typeof(MovieCategory)));

            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie, IFormFile? movieImage)
        {
           

            if (movieImage != null)
            {
                
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(movieImage.FileName);
                string path = Path.Combine(wwwRootPath, "images", fileName);

                using (var fileStream = new FileStream(path, FileMode.Create))
                {
                    await movieImage.CopyToAsync(fileStream);
                }

                
                movie.ImageURL = fileName;
            }

            await _movieRepo.AddAsync(movie);
            await _movieRepo.SaveAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _movieRepo.GetByIdAsync(id);
            if (movie == null) return NotFound();

            var cinemas = await _cinemaRepo.GetAllAsync();
            ViewBag.Cinemas = new SelectList(cinemas, "Id", "Name", movie.CinemaId);
            ViewBag.Categories = new SelectList(Enum.GetValues(typeof(MovieCategory)), movie.MovieCategory);

            return View(movie);
        }
        
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _movieRepo.GetByIdAsync(id);
            if (movie == null) return NotFound();

            return View(movie);
        }

       
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _movieRepo.GetByIdAsync(id);

            if (movie != null)
            {
                if (!string.IsNullOrEmpty(movie.ImageURL))
                {
                    var oldPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", movie.ImageURL);
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                }

                _movieRepo.Delete(movie); 
                await _movieRepo.SaveAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}