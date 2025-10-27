using Cinema.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult Home(FilterVM filterVM, int page = 1)
        {
            const decimal discount = 50;
            var movies = _context.Movies.AsQueryable();

            // Add Filters
            movies = movies.Include(e => e.Category);

            if (filterVM.MovieName is not null)
            {
                movies = movies.Where(e => e.Title.Contains(filterVM.MovieName));
                ViewBag.ProductName = filterVM.MovieName;
            }

            if (filterVM.MinPrice > 0)
            {
                movies = movies.Where(e => e.Price - e.Price * (e.Price / 100) > filterVM.MinPrice);
                ViewBag.MinPrice = filterVM.MinPrice;
            }

            if (filterVM.MaxPrice > 0)
            {
                movies = movies.Where(e => e.Price - e.Price * (e.Price / 100) < filterVM.MaxPrice);
                ViewBag.MaxPrice = filterVM.MaxPrice;
            }

            if (filterVM.CategoryId > 0)
            {
                movies = movies.Where(e => e.CategoryId == filterVM.CategoryId);
                ViewBag.CategoryId = filterVM.CategoryId;
            }

            if (filterVM.IsActive)
            {
                movies = movies.Where(e => e.Price > discount);
                ViewBag.IsHot = filterVM.IsActive;
            }

            return View(movies.ToList());
        }
    }
}
