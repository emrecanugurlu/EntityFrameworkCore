using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace One_To_Many_Add_Data
{
    public class ETradeDbContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost, 1433;Database=ETradeDb;User Id=sa;Password=Password_123#;TrustServerCertificate=True");
            base.OnConfiguring(optionsBuilder);
        }


        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
    }


    public class Product
    {
        public int Id { get; set; }
        public String ProductName { get; set; } = "";
        public String ProductDescription { get; set; } = "";
        public long Price { get; set; }
        public Category? Category { get; set; }

    }

    public class Category
    {
        public Category()
        {
            Products = new HashSet<Product>();
        }

        public int Id { get; set; }
        public String CategoryName { get; set; } = "";
        public String CategoryDescription { get; set; } = "";
        public ICollection<Product>? Products { get; set; }
    }


}
