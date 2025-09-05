using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsNoTracking
{
    internal class ETradeDbContext2: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost, 1433;Database=ETradeDb2;User Id=sa;Password=Password_123#;TrustServerCertificate=True");
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
    }


    public class User
    {
        public User() {
            Console.WriteLine("User nesnesi oluşturuldu");
        }
        public int Id { get; set; }
        public String UserName { get; set; } = "";
        public String Email { get; set; } = "";
        public ICollection<Role> Roles { get; set; }

    }

    public class Role
    {
        public Role()
        {
            Console.WriteLine("Role nesnesi oluşturuldu");
        }
        public int Id { get; set; }
        public String Name { get; set; } = "";
        public ICollection<User> Users { get; set; }
    }
}
