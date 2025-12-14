using System.Collections.Generic;
using System.Data.Entity;

namespace BookManagementSystem.Models
{
    /// <summary>
    /// Database context for the Book Management System
    /// </summary>
    public class BookDbContext : DbContext
    {
        public BookDbContext() : base("name=BookDbConnection")
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Review>()
                .HasRequired(r => r.Book)
                .WithMany()
                .HasForeignKey(r => r.BookId)
                .WillCascadeOnDelete(true);
        }
    }
}