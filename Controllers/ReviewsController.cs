using BookManagementSystem.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace BookManagementSystem.Controllers
{
    /// <summary>
    /// Controller for managing book reviews
    /// </summary>
    public class ReviewsController : Controller
    {
        private BookDbContext db = new BookDbContext();

        // GET: Reviews/Create
        public ActionResult Create(int? bookId)
        {
            if (bookId == null)
            {
                return RedirectToAction("Index", "Books");
            }

            // Check if book exists
            var book = db.Books.Find(bookId);
            if (book == null)
            {
                return HttpNotFound();
            }

            ViewBag.BookTitle = book.Title;
            ViewBag.BookId = bookId;

            var review = new Review
            {
                BookId = bookId.Value,
                ReviewDate = DateTime.Now
            };

            return View(review);
        }

        // POST: Reviews/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Review review)
        {
            if (ModelState.IsValid)
            {
                review.ReviewDate = DateTime.Now;
                db.Reviews.Add(review);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Review added successfully!";
                return RedirectToAction("Details", "Books", new { id = review.BookId });
            }

            // If we got this far, something failed, redisplay form
            var book = db.Books.Find(review.BookId);
            if (book != null)
            {
                ViewBag.BookTitle = book.Title;
                ViewBag.BookId = review.BookId;
            }

            return View(review);
        }

        // GET: Reviews/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index", "Books");
            }

            Review review = db.Reviews.Find(id);
            if (review == null)
            {
                return HttpNotFound();
            }

            var book = db.Books.Find(review.BookId);
            ViewBag.BookTitle = book?.Title;

            return View(review);
        }

        // POST: Reviews/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Review review)
        {
            if (ModelState.IsValid)
            {
                db.Entry(review).State = EntityState.Modified;
                db.SaveChanges();

                TempData["SuccessMessage"] = "Review updated successfully!";
                return RedirectToAction("Details", "Books", new { id = review.BookId });
            }

            var book = db.Books.Find(review.BookId);
            ViewBag.BookTitle = book?.Title;

            return View(review);
        }

        // GET: Reviews/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index", "Books");
            }

            Review review = db.Reviews.Find(id);
            if (review == null)
            {
                return HttpNotFound();
            }

            var book = db.Books.Find(review.BookId);
            ViewBag.BookTitle = book?.Title;

            return View(review);
        }

        // POST: Reviews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Review review = db.Reviews.Find(id);
            int bookId = review.BookId;

            db.Reviews.Remove(review);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Review deleted successfully!";
            return RedirectToAction("Details", "Books", new { id = bookId });
        }

        // AJAX method to get average rating for a book
        [HttpGet]
        public JsonResult GetAverageRating(int bookId)
        {
            var averageRating = db.Reviews
                .Where(r => r.BookId == bookId)
                .Average(r => (double?)r.Rating) ?? 0;

            return Json(new { averageRating = Math.Round(averageRating, 1) }, JsonRequestBehavior.AllowGet);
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