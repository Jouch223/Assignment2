using BookManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;

namespace BookManagementSystem.DAL
{
    public class DatabaseInitializer : DropCreateDatabaseIfModelChanges<BookDbContext>
    {
        protected override void Seed(BookDbContext context)
        {
            var books = new List<Book>
            {
                new Book {
                    Title = "The Great Gatsby",
                    Author = "F. Scott Fitzgerald",
                    ISBN = "9780743273565",
                    PublicationYear = 1925,
                    Genre = "Classic",
                    Rating = 4.2m,
                    Price = 12.99m,
                    InStock = true,
                    Description = "A classic novel of the Jazz Age",
                    CoverImageUrl = "https://images-na.ssl-images-amazon.com/images/I/51Qu9y1bDaL._SX331_BO1,204,203,200_.jpg"
                },
                new Book {
                    Title = "To Kill a Mockingbird",
                    Author = "Harper Lee",
                    ISBN = "9780061120084",
                    PublicationYear = 1960,
                    Genre = "Fiction",
                    Rating = 4.5m,
                    Price = 14.99m,
                    InStock = true,
                    Description = "A novel about racial injustice in the American South",
                    CoverImageUrl = "https://images-na.ssl-images-amazon.com/images/I/51IXWZzlgSL._SX331_BO1,204,203,200_.jpg"
                },
                // Add more sample books...
            };

            books.ForEach(b => context.Books.Add(b));
            context.SaveChanges();

            base.Seed(context);

            var reviews = new List<Review>
    {
        new Review
        {
            BookId = 1, // The Great Gatsby
            ReviewerName = "John Doe",
            ReviewText = "A timeless classic! The portrayal of the American Dream is still relevant today.",
            Rating = 5,
            ReviewDate = DateTime.Now.AddDays(-30)
        },
        new Review
        {
            BookId = 1,
            ReviewerName = "Jane Smith",
            ReviewText = "Beautiful writing style, though the characters could be more relatable.",
            Rating = 4,
            ReviewDate = DateTime.Now.AddDays(-15)
        },
        new Review
        {
            BookId = 2, // To Kill a Mockingbird
            ReviewerName = "Robert Johnson",
            ReviewText = "A powerful story about justice and morality. Everyone should read this book.",
            Rating = 5,
            ReviewDate = DateTime.Now.AddDays(-10)
        }
    };

            reviews.ForEach(r => context.Reviews.Add(r));
            context.SaveChanges();

            base.Seed(context);
        }
    }
}