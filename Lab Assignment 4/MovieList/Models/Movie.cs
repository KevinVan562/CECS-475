using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace MovieList.Models
{
    public class Movie
    {
        // EF will instruct the db to automatically generate this value
        public int MovieId { get; set; }

        // Name
        [Required(ErrorMessage = "Please enter a name.")]

        public string Name { get; set; } = string.Empty;

        // Year
        [Required(ErrorMessage = "Please enter a year.")]
        [Range(1889, 2050, ErrorMessage = "Year must be between 1889 and 2050.")]
        public int? Year { get; set; }

        // Rating
        [Required(ErrorMessage = "Please enter a rating.")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int? Rating { get; set; }

        // Genre
        [Required(ErrorMessage = "Please enter a genre.")]
        public string GenreId { get; set; } = string.Empty;
        [ValidateNever]
        public Genre Genre { get; set; } = null!;
    }
}
