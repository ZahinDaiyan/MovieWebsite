using Microsoft.EntityFrameworkCore;
using MovieAPI.Models;
namespace MovieAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions option) : base(option) { }

        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>().HasData(
            new Movie { Id = 1, Title =" Movie 1" , ReleaseDate = System.DateTime.Now, Rating = 4.5},
            new Movie { Id = 2, Title =" Movie 1" , ReleaseDate = System.DateTime.Now, Rating = 2.5},
            new Movie { Id = 3, Title =" Movie 3" , ReleaseDate = System.DateTime.Now, Rating = 3.5},
            new Movie { Id = 4, Title =" Movie 4" , ReleaseDate = System.DateTime.Now, Rating = 4.5}
            );
        }
    }
}
