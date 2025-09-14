using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Many_To_Many_Add_Data
{
    internal class LibraryDbContext : DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost, 1433;Database=LibraryDb;User Id=sa;Password=Password_123#;TrustServerCertificate=True");
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AuthorBook>()
                .HasKey(ab => new { ab.AuthorId, ab.BookId });
            modelBuilder.Entity<AuthorBook>()
                .HasOne(ab => ab.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(ab => ab.AuthorId);
            modelBuilder.Entity<AuthorBook>()
                .HasOne(ab => ab.Book)
                .WithMany(b => b.Authors)
                .HasForeignKey(ab => ab.BookId);
            base.OnModelCreating(modelBuilder);
        }




        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<AuthorBook> AuthorBook { get; set; }
    }

    public class Author
    {
        public Author() {
            Books = new HashSet<AuthorBook>();
        }
        public int Id { get; set; }
        public string? Name { get; set; }
        public ICollection<AuthorBook>? Books { get; set; }

    }

    public class AuthorBook
    {
        public int AuthorId { get; set; }
        public Author Author { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; }

    }

    public class Book
    {
        public Book()
        {
            Authors = new HashSet<AuthorBook>();
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<AuthorBook> Authors { get; set; }

    }


}

