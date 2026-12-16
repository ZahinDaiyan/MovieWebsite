using MovieAPI.Models;

namespace MovieAPI.Repository
{
    public interface IMovieService
    {
        public List<Movie> GetAllMovies();
        public Movie GetMovieById(int id);
        public void AddMovie(Movie movie);
        public void UpdateMovie(int Id ,Movie movie);
        public void DeleteMovie(int Id);
    }
}
