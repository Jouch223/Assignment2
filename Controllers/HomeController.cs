using BookManagementSystem.Models;
using System.Linq;
using System.Web.Mvc;

namespace BookManagementSystem.Controllers
{
    /// <summary>
    /// Main controller for the application
    /// </summary>
    public class HomeController : Controller
    {
        private BookDbContext db = new BookDbContext();

        // GET: Home/Index - Home page
        public ActionResult Index()
        {
            // Get statistics for home page
            ViewBag.TotalBooks = db.Books.Count();
            ViewBag.TotalReviews = db.Reviews.Count();
            ViewBag.TopRatedBooks = db.Books
                .OrderByDescending(b => b.Rating)
                .Take(5)
                .ToList();

            return View();
        }

        // GET: Home/About - About page
        public ActionResult About()
        {
            ViewBag.Message = "About Book Management System";
            return View();
        }

        // GET: Home/Contact - Contact page
        public ActionResult Contact()
        {
            ViewBag.Message = "Contact Us";
            return View();
        }

        // GET: Home/Statistics - Statistics page
        public ActionResult Statistics()
        {
            var db = new BookDbContext();

            var stats = new StatisticsViewModel
            {
                TotalBooks = db.Books.Count(),
                TotalReviews = db.Reviews.Count(),
                AverageRating = db.Books.Any() ? db.Books.Average(b => (double?)b.Rating) ?? 0 : 0,
                MostPopularGenre = db.Books
                    .GroupBy(b => b.Genre)
                    .OrderByDescending(g => g.Count())
                    .Select(g => g.Key)
                    .FirstOrDefault() ?? "No data",
                LatestBooks = db.Books
                    .OrderByDescending(b => b.PublicationYear)
                    .Take(3)
                    .ToList(),
                MostReviewedBooks = db.Books
                    .Select(b => new BookReviewCount
                    {
                        Book = b,
                        ReviewCount = db.Reviews.Count(r => r.BookId == b.Id)
                    })
                    .OrderByDescending(br => br.ReviewCount)
                    .Take(3)
                    .ToList(),
                BooksByGenre = db.Books
                    .GroupBy(b => b.Genre)
                    .Select(g => new GenreCount
                    {
                        Genre = g.Key,
                        Count = g.Count()
                    })
                    .OrderByDescending(g => g.Count)
                    .ToList(),
                BooksByYear = db.Books
                    .GroupBy(b => b.PublicationYear)
                    .Select(g => new YearCount
                    {
                        Year = g.Key,
                        Count = g.Count()
                    })
                    .OrderBy(g => g.Year)
                    .ToList()
            };

            return View(stats);
        }
    }
}