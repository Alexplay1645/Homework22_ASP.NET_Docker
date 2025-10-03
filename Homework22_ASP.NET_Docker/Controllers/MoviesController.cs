using Homework22_ASP.NET_Docker.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Homework22_ASP.NET_Docker.Controllers
{
    public class MoviesController
    {
        [ApiController]
        [Route("[controller]")]
        public class MoviesController : ControllerBase
        {
            private readonly AppDbContext _db;
            private readonly ILogger<MoviesController> _logger;

            public MoviesController(AppDbContext db, ILogger<MoviesController> logger)
            {
                _db = db;
                _logger = logger;
            }

            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var movies = await _db.Movies.AsNoTracking().ToListAsync();
                return Ok(movies);
            }

            [HttpPost("/vote/{movieId:int}")]
            public async Task<IActionResult> Vote(int movieId)
            {
                var movie = await _db.Movies.FirstOrDefaultAsync(m => m.Id == movieId);
                if (movie == null) return NotFound(new { message = "Movie not found" });

                movie.Votes += 1;
                await _db.SaveChangesAsync();

                return Ok(new { id = movie.Id, votes = movie.Votes });
            }
        }
    }
}
