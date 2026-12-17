using System.ComponentModel.DataAnnotations;
namespace MovieAPI.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        [Display(Name = "Release Date")]
        public DateTime ReleaseDate { get; set; }

        [Required]
        public double Rating { get; set; }

        public string ImageURL { get; set; }

    }
}
