using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relationship
{
    internal class PersonelSystemDbContext : DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost, 1433;Database=PersonelSystemDb;User Id=sa;Password=Password_123#;");
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PersonelCard>()
                .HasKey(pc => pc.Id);

            modelBuilder.Entity<Personel>()
                .HasOne(p => p.PersonelCard)
                .WithOne(pc => pc.Personel)
                .HasForeignKey<PersonelCard>(pc => pc.Id);

            base.OnModelCreating(modelBuilder);
        }




        DbSet<Personel>? Personels { get; set; }
        DbSet<PersonelCard>? PersonelCards { get; set; }
    }

    public class Personel
    {
        public int Id { get; set; }
        public String? PersonelName { get; set; }
        public PersonelCard? PersonelCard { get; set; }

    }

    public class PersonelCard
    {
        public int Id { get; set; }
        public String? CardNumber { get; set; }
        public Personel? Personel { get; set; }
    }


}




