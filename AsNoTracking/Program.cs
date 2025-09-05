// See https://aka.ms/new-console-template for more information
using AsNoTracking;
using Microsoft.EntityFrameworkCore;


ETradeDbContext2 context = new();

var users = await context.Users.Include(r => r.Roles)
                               .AsNoTrackingWithIdentityResolution()
                               .ToListAsync();






