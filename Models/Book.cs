using System;
using System.ComponentModel.DataAnnotations;

namespace BookManagementSystem.Models
{
    /// <summary>
    /// Book model representing a book in the system
    /// </summary>
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, ErrorMessage = "Title cannot be longer than 100 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author is required")]
        [StringLength(50, ErrorMessage = "Author name cannot be longer than 50 characters")]
        public string Author { get; set; }

        [Required(ErrorMessage = "ISBN is required")]
        [RegularExpression(@"^\d{10}(\d{3})?$", ErrorMessage = "Invalid ISBN format")]
        public string ISBN { get; set; }

        [Required(ErrorMessage = "Publication year is required")]
        [Range(1000, 2100, ErrorMessage = "Invalid publication year")]
        public int PublicationYear { get; set; }

        [Required(ErrorMessage = "Genre is required")]
        public string Genre { get; set; }

        [Range(0, 5, ErrorMessage = "Rating must be between 0 and 5")]
        public decimal Rating { get; set; }

        [DataType(DataType.Currency)]
        public decimal? Price { get; set; }

        [Display(Name = "In Stock")]
        public bool InStock { get; set; }

        [DataType(DataType.MultilineText)]
        [StringLength(500, ErrorMessage = "Description cannot be longer than 500 characters")]
        public string Description { get; set; }

        [Display(Name = "Cover Image URL")]
        [Url(ErrorMessage = "Please enter a valid URL")]
        public string CoverImageUrl { get; set; }
    }
}