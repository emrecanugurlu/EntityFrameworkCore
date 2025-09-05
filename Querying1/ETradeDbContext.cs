using System;
using Microsoft.EntityFrameworkCore;

namespace Querying;

public class ETradeDbContext : DbContext
{

    public  DbSet<Product>? Products { get; set; }
    public DbSet<Piece>? Pieces { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost, 1433;Database=ETradeDb1;User Id=sa;Password=Password_123#;");
        base.OnConfiguring(optionsBuilder);
    }


}


public class Product
{
    public int Id { get; set; }
    public String? Name { get; set; }
    public float Price { get; set; }
    public ICollection<Piece>? Pieces { get; set; }
}

public class Piece
{
    public int Id { get; set; }
    public string? PieceName { get; set; }
    public Product? Product { get; set; }
}