// See https://aka.ms/new-console-template for more information
using One_To_Many_Add_Data;

Console.WriteLine("Hello, World!");

ETradeDbContext context = new();

Product product = new()
{
    ProductName = "Sample Product",
    ProductDescription = "This is a sample product.",
    Price = 99,
    Category  = new Category
    {
        CategoryDescription = "Sample Category Description",
        CategoryName = "Sample Category"
    }
};


await context.Products.AddAsync(product);
await context.SaveChangesAsync();





