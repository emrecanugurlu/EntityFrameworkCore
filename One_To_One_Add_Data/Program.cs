// See https://aka.ms/new-console-template for more information
using One_To_One_Add_Data;

Console.WriteLine("Hello, World!");

//Person person = new()
//{
//    PersonName = "John Doe",
//    PersonCard = new PersonCard
//    {
//        CardNumber = "1234-5678-9012-3456",
//    }

//};


PersonCard personCard = new()
{
    CardNumber = "9876-5432-1098-7654",
    Person = new Person
    {
        PersonName = "Jane Smith"
    }
};


DatabaseDbContext context = new();
await context.PersonCards!.AddAsync(personCard);
await context.SaveChangesAsync();



