using BookManagementSystem.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace BookManagementSystem.Controllers
{
    /// <summary>
    /// Controller for managing books
    /// </summary>
    public class BooksController : Controller
    {
        private BookDbContext db = new BookDbContext();

        // GET: Books/Index - Main page with search, filter, and sort functionality
        public ActionResult Index(string searchString, string genreFilter, string sortOrder)
        {
            // Set ViewBag for sort parameters
            ViewBag.TitleSortParam = String.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            ViewBag.AuthorSortParam = sortOrder == "author" ? "author_desc" : "author";
            ViewBag.YearSortParam = sortOrder == "year" ? "year_desc" : "year";
            ViewBag.RatingSortParam = sortOrder == "rating" ? "rating_desc" : "rating";

            // Get all books
            var books = db.Books.AsQueryable();

            // SEARCH functionality: Search in title or author
            if (!String.IsNullOrEmpty(searchString))
            {
                books = books.Where(b => b.Title.Contains(searchString)
                                      || b.Author.Contains(searchString)
                                      || b.ISBN.Contains(searchString));
                ViewBag.SearchString = searchString;
            }

            // FILTER functionality: Filter by genre
            if (!String.IsNullOrEmpty(genreFilter) && genreFilter != "All")
            {
                books = books.Where(b => b.Genre == genreFilter);
                ViewBag.GenreFilter = genreFilter;
            }

            // SORT functionality: Sort by different criteria
            switch (sortOrder)
            {
                case "title_desc":
                    books = books.OrderByDescending(b => b.Title);
                    break;
                case "author":
                    books = books.OrderBy(b => b.Author);
                    break;
                case "author_desc":
                    books = books.OrderByDescending(b => b.Author);
                    break;
                case "year":
                    books = books.OrderBy(b => b.PublicationYear);
                    break;
                case "year_desc":
                    books = books.OrderByDescending(b => b.PublicationYear);
                    break;
                case "rating":
                    books = books.OrderBy(b => b.Rating);
                    break;
                case "rating_desc":
                    books = books.OrderByDescending(b => b.Rating);
                    break;
                default: // Default sort by title ascending
                    books = books.OrderBy(b => b.Title);
                    break;
            }

            // Get distinct genres for filter dropdown
            ViewBag.Genres = db.Books.Select(b => b.Genre).Distinct().ToList();

            return View(books.ToList());
        }

        // GET: Books/Details/5 - Show book details
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }

            Book book = db.Books.Find(id);
            if (book == null)
            {
                return HttpNotFound();
            }

            // Get reviews for this book
            var reviews = db.Reviews.Where(r => r.BookId == id).ToList();
            ViewBag.Reviews = reviews;

            return View(book);
        }

        // GET: Books/Create - Show create form
        public ActionResult Create()
        {
            return View();
        }

        // POST: Books/Create - Handle form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Book book)
        {
            if (ModelState.IsValid)
            {
                db.Books.Add(book);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(book);
        }

        // GET: Books/Edit/5 - Show edit form
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }

            Book book = db.Books.Find(id);
            if (book == null)
            {
                return HttpNotFound();
            }

            return View(book);
        }

        // POST: Books/Edit/5 - Handle edit form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Book book)
        {
            if (ModelState.IsValid)
            {
                db.Entry(book).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(book);
        }

        // GET: Books/Delete/5 - Show delete confirmation
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }

            Book book = db.Books.Find(id);
            if (book == null)
            {
                return HttpNotFound();
            }

            return View(book);
        }

        // POST: Books/Delete/5 - Handle delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Book book = db.Books.Find(id);
            db.Books.Remove(book);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // AJAX method for quick search
        [HttpGet]
        public JsonResult QuickSearch(string term)
        {
            var results = db.Books
                .Where(b => b.Title.Contains(term) || b.Author.Contains(term))
                .Select(b => new { label = b.Title + " by " + b.Author, value = b.Id })
                .Take(10)
                .ToList();

            return Json(results, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}