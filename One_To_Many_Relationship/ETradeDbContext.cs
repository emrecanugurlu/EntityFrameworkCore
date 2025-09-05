using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace One_To_Many_Relationship
{
    public class ETradeDbContext: Microsoft.EntityFrameworkCore.DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost, 1433;Database=ETradeDb;User Id=sa;Password=Password_123#;TrustServerCertificate=True");
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CId);

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Product> Products{ get; set; }
        public DbSet<Category> Categories { get; set; }
    }

    public class Product
    {
        public int Id { get; set; }
        public String ProductName { get; set; } = "";
        public String ProductDescription { get; set; } = "";
        public long Price { get; set; }
        public int CId { get; set; }
        public Category? Category { get; set; }

    }


    public class Category
    {
        public int Id { get; set; }
        public String CategoryName { get; set; } = "";
        public String CategoryDescription { get; set; } = "";
        public ICollection<Product>? Products { get; set; }

    }


}



