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

            new Movie { Id = 1, Title ="Inesteller" , ReleaseDate = System.DateTime.Now, Rating = 4.5,
                ImageURL="https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTwIBD4v3-aa6rNJ69KaaLp--xlx2lrM91ffX2Z5vvZU2Tglde2TOHSuWs&s=10"},

            new Movie { Id = 2, Title ="Fight Club" , ReleaseDate = System.DateTime.Now, Rating = 2.5, 
                ImageURL = "https://image.tmdb.org/t/p/original/jSziioSwPVrOy9Yow3XhWIBDjq1.jpg"},

            new Movie { Id = 3, Title ="The Matrix" , ReleaseDate = System.DateTime.Now, Rating = 3.5,
                ImageURL = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRe9pV-De1DIX3NoGsIcOwhSttTp1Y59ri6bBDsnfJrSV2vmy_SJLi-A4o&s=10"
            },

            new Movie { Id = 4, Title ="Ninja Assassin" , ReleaseDate = System.DateTime.Now, Rating = 4.5 , 
                ImageURL = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSxY15VO2DGSxS9p-W24SlqJsU8-AnaALIrrUFH8jDDNg&s=10"
            }
            );
        }
    }
}
