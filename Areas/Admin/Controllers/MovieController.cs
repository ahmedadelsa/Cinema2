namespace Cinema.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MovieController : Controller
    {
        private readonly IRepository<CinemaName> _cinemaRepository;
        private readonly IRepository<Category> _categoryRepository;
        private readonly IRepository<Movie> _movieRepository;
        private readonly IMovieSubImageRepository _movieSubImageRepository;

        public MovieController(
            IRepository<CinemaName> cinemaRepository,
            IRepository<Category> categoryRepository,
            IRepository<Movie> movieRepository,
            IMovieSubImageRepository movieSubImageRepository)
        {
            _cinemaRepository = cinemaRepository;
            _categoryRepository = categoryRepository;
            _movieRepository = movieRepository;
            _movieSubImageRepository = movieSubImageRepository;
        }
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var movies = await _movieRepository.GetAsync(
                include: [e => e.Category, e => e.Cinema],
                tracked: false,
                cancellationToken: cancellationToken
            );

            return View(movies.AsEnumerable());
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            var viewModel = new MovieVM
            {
                CinemaNames = await _cinemaRepository.GetAsync(cancellationToken: cancellationToken),
                Categories = await _categoryRepository.GetAsync(cancellationToken: cancellationToken),
                Movie = new Movie()
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Movie movie, IFormFile MainImg, List<IFormFile> SubImg, CancellationToken cancellationToken)
        {
            #region Main Image
            if (MainImg is not null && MainImg.Length > 0)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(MainImg.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "MovieImages", fileName);

                using var stream = System.IO.File.Create(filePath);
                await MainImg.CopyToAsync(stream, cancellationToken);

                movie.MainImg = fileName;
            }
            #endregion

            var createdMovie = await _movieRepository.CreateAsync(movie, cancellationToken: cancellationToken);
            await _movieRepository.CommitAsync(cancellationToken);

            #region Sub Images
            if (SubImg is not null && SubImg.Count > 0)
            {
                foreach (var item in SubImg)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(item.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "MovieImages", "SubImages", fileName);

                    using var stream = System.IO.File.Create(filePath);
                    await item.CopyToAsync(stream, cancellationToken);

                    await _movieSubImageRepository.CreateAsync(new MovieSubImage
                    {
                        Img = fileName,
                        MovieId = createdMovie.Id
                    }, cancellationToken: cancellationToken);
                }

                await _movieRepository.CommitAsync(cancellationToken);
            }
            #endregion

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var movie = (await _movieRepository.GetAsync(
                e => e.Id == id,
                include: [e => e.MovieSubImgs],
                tracked: false,
                cancellationToken: cancellationToken)).FirstOrDefault();

            if (movie is null)
                return RedirectToAction("NotFoundPage", "Home");

            return View(new MovieVM
            {
                Movie = movie,
                CinemaNames = await _cinemaRepository.GetAsync(cancellationToken: cancellationToken),
                Categories = await _categoryRepository.GetAsync(cancellationToken: cancellationToken),
                MovieSubImage = await _movieSubImageRepository.GetAsync(e => e.MovieId == id, cancellationToken: cancellationToken)
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Movie movie, IFormFile? MainImg, List<IFormFile>? SubImgs, CancellationToken cancellationToken)
        {
            var movieInDb = (await _movieRepository.GetAsync(
                e => e.Id == movie.Id,
                tracked: false,
                cancellationToken: cancellationToken)).FirstOrDefault();

            if (movieInDb is null)
                return RedirectToAction(nameof(Index));

            #region Update Main Image
            if (MainImg is not null && MainImg.Length > 0)
            {
                var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "MovieImages", movieInDb.MainImg);
                if (System.IO.File.Exists(oldFilePath))
                    System.IO.File.Delete(oldFilePath);

                var newFileName = Guid.NewGuid() + Path.GetExtension(MainImg.FileName);
                var newFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "MovieImages", newFileName);

                using var stream = System.IO.File.Create(newFilePath);
                await MainImg.CopyToAsync(stream, cancellationToken);

                movie.MainImg = newFileName;
            }
            else
            {
                movie.MainImg = movieInDb.MainImg;
            }
            #endregion

            #region Update Sub Images
            if (SubImgs is not null && SubImgs.Count > 0)
            {
                var oldSubImages = await _movieSubImageRepository.GetAsync(
                    e => e.MovieId == movie.Id,
                    tracked: false,
                    cancellationToken: cancellationToken);

                foreach (var item in oldSubImages)
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "MovieImages", "SubImages", item.Img);
                    if (System.IO.File.Exists(oldFilePath))
                        System.IO.File.Delete(oldFilePath);
                }

                _movieSubImageRepository.RemoveRange(oldSubImages);

                foreach (var item in SubImgs)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(item.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "MovieImages", "SubImages", fileName);

                    using var stream = System.IO.File.Create(filePath);
                    await item.CopyToAsync(stream, cancellationToken);

                    await _movieSubImageRepository.CreateAsync(new MovieSubImage
                    {
                        Img = fileName,
                        MovieId = movie.Id
                    }, cancellationToken: cancellationToken);
                }
            }
            #endregion

            movieInDb.Title = movie.Title;
            movieInDb.Description = movie.Description;
            movieInDb.Price = movie.Price;
            movieInDb.ShowTime = movie.ShowTime;
            movieInDb.Status = movie.Status;
            movieInDb.CategoryId = movie.CategoryId;
            movieInDb.CinemaId = movie.CinemaId;
            movieInDb.MainImg = movie.MainImg;

            _movieRepository.Update(movieInDb);
            await _movieRepository.CommitAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var movie = await _movieRepository.GetOne(e => e.Id == id, cancellationToken: cancellationToken);

            if (movie is null)
                return RedirectToAction(nameof(Index));

            _movieRepository.Delete(movie);
            await _movieRepository.CommitAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }
    }
}
