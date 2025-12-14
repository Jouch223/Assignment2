using System;
using System.ComponentModel.DataAnnotations;

namespace BookManagementSystem.Models
{
    /// <summary>
    /// Review model for book reviews
    /// </summary>
    public class Review
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Book ID is required")]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Reviewer name is required")]
        [StringLength(50, ErrorMessage = "Name cannot be longer than 50 characters")]
        public string ReviewerName { get; set; }

        [Required(ErrorMessage = "Review text is required")]
        [StringLength(500, ErrorMessage = "Review cannot be longer than 500 characters")]
        public string ReviewText { get; set; }

        [Required(ErrorMessage = "Rating is required")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime ReviewDate { get; set; } = DateTime.Now;

        // Navigation property
        public virtual Book Book { get; set; }
    }
}