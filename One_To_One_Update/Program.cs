// See https://aka.ms/new-console-template for more information
using Microsoft.EntityFrameworkCore;
using One_To_One_Update;

Console.WriteLine("Hello, World!");

PersonDbContext context = new();

var address = await context.Addresses.FindAsync(1);
context.Addresses.Remove(address!);
await context.SaveChangesAsync();
Person? person = await context.Persons.FindAsync(2);
person!.Address = address!;
await context.SaveChangesAsync();


