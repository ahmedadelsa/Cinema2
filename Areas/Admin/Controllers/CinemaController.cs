using Cinema.DataAccess;
using Cinema.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace Cinema.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CinemaController : Controller
    {
        private IRepository<CinemaName> _cinemaRepository;

        public CinemaController(IRepository<CinemaName> cinemaRepository)
        {
            _cinemaRepository = cinemaRepository;
        }
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var cinemaName = await _cinemaRepository.GetAsync(cancellationToken:cancellationToken,tracked: false);
            return View(cinemaName.AsEnumerable());
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CinemaName cinemaName, IFormFile Image, CancellationToken cancellationToken)
        {
            #region CreateImage
            if(Image is not null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\CinemaImage", fileName);

                using(var stream = System.IO.File.Create(filePath))
                {
                    Image.CopyTo(stream);
                }
                cinemaName.Img = fileName;
            }
            #endregion

            await _cinemaRepository.CreateAsync(cinemaName,cancellationToken: cancellationToken);
            await _cinemaRepository.CommitAsync(cancellationToken:cancellationToken);
 
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var cinemaName = await _cinemaRepository.GetOne(e => e.Id == id, cancellationToken: cancellationToken); ;

            if (cinemaName == null)
            {
                return RedirectToAction("Index");
            }
            return View(cinemaName);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(CinemaName cinemaName,IFormFile Image, CancellationToken cancellationToken)
        {
            if (Image is not null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension (Image.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\CinemaImage", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    Image.CopyTo(stream);
                }
                cinemaName.Img = fileName;
            }

            _cinemaRepository.Update(cinemaName);
            await _cinemaRepository.CommitAsync(cancellationToken: cancellationToken);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var cinemaName = await _cinemaRepository.GetOne(e => e.Id == id, cancellationToken: cancellationToken); ;

            if (cinemaName is null)
                return RedirectToAction("Index");

            _cinemaRepository.Delete(cinemaName);
            await _cinemaRepository.CommitAsync(cancellationToken: cancellationToken);

            return RedirectToAction(nameof(Index));
        }

    }
}
