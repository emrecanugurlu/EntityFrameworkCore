using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Many_To_Many_Relationship
{

    internal class SchoolDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost, 1433;Database=SchoolDb;User Id=sa;Password=Password_123#;TrustServerCertificate=True");
            base.OnConfiguring(optionsBuilder);
        }

        DbSet<Student>? Students { get; set; }
        DbSet<Course>? Courses { get; set; }
    }


    public class Student
    {
        public int Id { get; set; }
        public String StudentName { get; set; } = "";
        public ICollection<Course>? Courses { get; set; }

    }

    public class Course
    {
        public int Id { get; set; }
        public String CourseName { get; set; } = "";
        public ICollection<Student>? Students { get; set; }
    }


}
