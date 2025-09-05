using System;
using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore;
using Querying;
using static Querying.ETradeDbContext;
Console.WriteLine("Çalıştı");
//List<Product> products = await context.Products.ToListAsync();
// List<Product> products =await (from product in context.Products
//                                select product).ToListAsync();

ETradeDbContext context = new();

List<Product> products = await context.Products!.Where(p => p.Id > 5).ToListAsync();


