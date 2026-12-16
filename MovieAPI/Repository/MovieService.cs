using MovieAPI.Data;
using MovieAPI.Models;

namespace MovieAPI.Repository
{
    public class MovieService : IMovieService
    {
        private readonly AppDbContext _dbContext;

        public MovieService(AppDbContext context)
        {
            _dbContext = context;
        }

        public List<Movie> GetAllMovies()
        {
               var data = _dbContext.Movies.ToList();

                if (data == null)
                    return null;

                return data;

        }

        public void AddMovie(Movie movie)
        {
            _dbContext.Add(movie);
            _dbContext.SaveChanges();

        }

        public Movie GetMovieById(int id)
        {
            var data = _dbContext.Movies.FirstOrDefault(x => x.Id == id);
            if (data == null)
                return null;
            return data;
        }

        public void UpdateMovie(int id, Movie movie)
        {
            var data = _dbContext.Movies.FirstOrDefault(x => x.Id == id);

            data.Title = movie.Title;
            data.ReleaseDate = movie.ReleaseDate;
            data.Rating = movie.Rating;

            _dbContext.SaveChanges();

        }

        public void DeleteMovie(int id)
        {
            var data = _dbContext.Movies.FirstOrDefault(x => x.Id == id);

            if (data == null)
                return;
            _dbContext.Remove(data);
            _dbContext.SaveChanges();

        }


    }
}

