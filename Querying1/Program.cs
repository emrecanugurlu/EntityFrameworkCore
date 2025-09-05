// See https://aka.ms/new-console-template for more information
using Microsoft.EntityFrameworkCore;
using Querying;

Console.WriteLine("Hello, World!");


ETradeDbContext context = new();

var result = context.ChangeTracker.HasChanges();





var products = await context.Products!.ToListAsync();
    context.ChangeTracker.Entries().ToList().ForEach(e =>
    {
        if(e.State == EntityState.Detached)
        {

        }else if(e.State == EntityState.Added) { 
    
        }
    });





Console.WriteLine();









