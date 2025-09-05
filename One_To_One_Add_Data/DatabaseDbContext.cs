using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace One_To_One_Add_Data
{
    public class DatabaseDbContext : DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost, 1433;Database=PersonelSystemDb;User Id=sa;Password=Password_123#;");
            base.OnConfiguring(optionsBuilder);
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PersonCard>()
                .HasKey(pc => pc.Id);
            modelBuilder.Entity<Person>()
                .HasOne(p => p.PersonCard)
                .WithOne(pc => pc.Person)
                .HasForeignKey<PersonCard>(pc => pc.Id);
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Person>? Persons { get; set; }
        public DbSet<PersonCard>? PersonCards { get; set; }

    }


    public class Person
    {
        public int Id { get; set; }
        public String PersonName { get; set; }
        public PersonCard? PersonCard { get; set; }

    }

    public class PersonCard
    {
        public int Id { get; set; }
        public String CardNumber { get; set; }
        public Person? Person { get; set; }
    }


}
