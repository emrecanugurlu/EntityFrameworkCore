using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace One_To_One_Update
{
    internal class PersonDbContext : DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost, 1433;Database=PersonDb;User Id=sa;Password=Password_123#;TrustServerCertificate=True");
            base.OnConfiguring(optionsBuilder);
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Person>()
                .HasOne(p => p.Address)
                .WithOne(a => a.Person)
                .HasForeignKey<Address>(a => a.Id);
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Person> Persons { get; set; }
        public DbSet<Address> Addresses { get; set; }

    }



    public class Person
    {
        public int Id { get; set; }
        public String PersonName { get; set; }
        public Address Address { get; set; }

    }

    public class Address
    {
        public int Id { get; set; }
        public String AddressDetail { get; set; }
        public Person Person { get; set; }

    }

}
