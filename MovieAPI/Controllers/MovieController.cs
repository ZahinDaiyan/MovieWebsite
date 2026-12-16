using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Repository;
using MovieAPI.Models;
       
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

        [HttpPost]
        public IActionResult AddMovie(Movie movie)
        {
            _service.AddMovie(movie);
            return Ok("Movie Added");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateMovie( int id , Movie movie)
        {
            var data = _service.GetMovieById(id);
            if (data == null)
                return BadRequest("Movie Not Found");
            _service.UpdateMovie(id, movie);
            return Ok("Movie Saved");


        }



        [HttpDelete("{id}")]
        public IActionResult RemoveMovie(int id)
        {
            var data = _service.GetMovieById(id);
            if (data == null)
                return NotFound("Movie not found");
            _service.DeleteMovie(id);
            return Ok();
        }
        
    }
}
