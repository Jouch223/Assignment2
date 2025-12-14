using System.Collections.Generic;

namespace BookManagementSystem.Models
{
    /// <summary>
    /// ViewModel for statistics page
    /// </summary>
    public class StatisticsViewModel
    {
        public int TotalBooks { get; set; }
        public int TotalReviews { get; set; }
        public double AverageRating { get; set; }
        public string MostPopularGenre { get; set; }
        public List<Book> LatestBooks { get; set; }
        public List<BookReviewCount> MostReviewedBooks { get; set; }
        public List<GenreCount> BooksByGenre { get; set; }
        public List<YearCount> BooksByYear { get; set; }
    }

    /// <summary>
    /// Helper class for book review counts
    /// </summary>
    public class BookReviewCount
    {
        public Book Book { get; set; }
        public int ReviewCount { get; set; }
    }

    /// <summary>
    /// Helper class for genre counts
    /// </summary>
    public class GenreCount
    {
        public string Genre { get; set; }
        public int Count { get; set; }
    }

    /// <summary>
    /// Helper class for year counts
    /// </summary>
    public class YearCount
    {
        public int Year { get; set; }
        public int Count { get; set; }
    }
}