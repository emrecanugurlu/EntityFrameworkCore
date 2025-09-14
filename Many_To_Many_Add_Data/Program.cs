// See https://aka.ms/new-console-template for more information
using Many_To_Many_Add_Data;

Console.WriteLine("Hello, World!");


LibraryDbContext context = new();


Author author = new Author()
{
    Name = "Author 3",
    Books = new HashSet<AuthorBook>()
    {
        new AuthorBook()
        {
            Book = new Book()
            {
                Name = "Book 5"
            },
        },
        new AuthorBook()
        {
            BookId = 1
        }
    }
};

await context.Authors!.AddAsync(author);
await context.SaveChangesAsync();