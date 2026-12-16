using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Repository;

namespace MovieAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly IMovieService _service;
        public MovieController(IMovieService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetMovies()
        {
            var data = _service.GetAllMovies();
            if (data == null)
                return NotFound("Movies not found");
            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult GetMovie(int id) 
        { 
            var data = _service.GetMovieById(id);
            if (data == null)
                return NotFound("Movie not found");

            return Ok(data);
        
        }

        
    }
}
