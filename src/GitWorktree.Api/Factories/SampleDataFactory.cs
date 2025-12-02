using GitWorktree.Api.Data;
using GitWorktree.Api.Models;

namespace GitWorktree.Api.Factories;

public class SampleDataFactory : ISampleDataFactory
{
    public void Initialize(BookstoreContext context)
    {
        if (context.Authors.Any())
        {
            return; // Database has been seeded
        }

        var authors = CreateAuthors();
        context.Authors.AddRange(authors);
        context.SaveChanges();

        var books = CreateBooks(context);
        context.Books.AddRange(books);
        context.SaveChanges();

        var sales = CreateSales(context);
        context.Sales.AddRange(sales);
        context.SaveChanges();
    }

    private List<Author> CreateAuthors()
    {
        return new List<Author>
        {
            new Author
            {
                Name = "J.K. Rowling",
                Country = "United Kingdom",
                BirthDate = new DateTime(1965, 7, 31)
            },
            new Author
            {
                Name = "George R.R. Martin",
                Country = "United States",
                BirthDate = new DateTime(1948, 9, 20)
            },
            new Author
            {
                Name = "J.R.R. Tolkien",
                Country = "United Kingdom",
                BirthDate = new DateTime(1892, 1, 3)
            },
            new Author
            {
                Name = "Stephen King",
                Country = "United States",
                BirthDate = new DateTime(1947, 9, 21)
            },
            new Author
            {
                Name = "Agatha Christie",
                Country = "United Kingdom",
                BirthDate = new DateTime(1890, 9, 15)
            }
        };
    }

    private List<Book> CreateBooks(BookstoreContext context)
    {
        var authors = context.Authors.ToList();

        return new List<Book>
        {
            new Book
            {
                Title = "Harry Potter and the Philosopher's Stone",
                ISBN = "978-0747532699",
                Price = 29.99m,
                PublishedDate = new DateTime(1997, 6, 26),
                Genre = "Fantasy",
                AuthorId = authors.First(a => a.Name == "J.K. Rowling").Id
            },
            new Book
            {
                Title = "Harry Potter and the Chamber of Secrets",
                ISBN = "978-0747538493",
                Price = 32.99m,
                PublishedDate = new DateTime(1998, 7, 2),
                Genre = "Fantasy",
                AuthorId = authors.First(a => a.Name == "J.K. Rowling").Id
            },
            new Book
            {
                Title = "A Game of Thrones",
                ISBN = "978-0553103540",
                Price = 35.99m,
                PublishedDate = new DateTime(1996, 8, 1),
                Genre = "Fantasy",
                AuthorId = authors.First(a => a.Name == "George R.R. Martin").Id
            },
            new Book
            {
                Title = "A Clash of Kings",
                ISBN = "978-0553108033",
                Price = 37.99m,
                PublishedDate = new DateTime(1998, 11, 16),
                Genre = "Fantasy",
                AuthorId = authors.First(a => a.Name == "George R.R. Martin").Id
            },
            new Book
            {
                Title = "The Hobbit",
                ISBN = "978-0547928227",
                Price = 28.99m,
                PublishedDate = new DateTime(1937, 9, 21),
                Genre = "Fantasy",
                AuthorId = authors.First(a => a.Name == "J.R.R. Tolkien").Id
            },
            new Book
            {
                Title = "The Lord of the Rings",
                ISBN = "978-0544003415",
                Price = 45.99m,
                PublishedDate = new DateTime(1954, 7, 29),
                Genre = "Fantasy",
                AuthorId = authors.First(a => a.Name == "J.R.R. Tolkien").Id
            },
            new Book
            {
                Title = "The Shining",
                ISBN = "978-0307743657",
                Price = 24.99m,
                PublishedDate = new DateTime(1977, 1, 28),
                Genre = "Horror",
                AuthorId = authors.First(a => a.Name == "Stephen King").Id
            },
            new Book
            {
                Title = "It",
                ISBN = "978-1501142970",
                Price = 27.99m,
                PublishedDate = new DateTime(1986, 9, 15),
                Genre = "Horror",
                AuthorId = authors.First(a => a.Name == "Stephen King").Id
            },
            new Book
            {
                Title = "Murder on the Orient Express",
                ISBN = "978-0062693662",
                Price = 22.99m,
                PublishedDate = new DateTime(1934, 1, 1),
                Genre = "Mystery",
                AuthorId = authors.First(a => a.Name == "Agatha Christie").Id
            },
            new Book
            {
                Title = "And Then There Were None",
                ISBN = "978-0062073488",
                Price = 21.99m,
                PublishedDate = new DateTime(1939, 11, 6),
                Genre = "Mystery",
                AuthorId = authors.First(a => a.Name == "Agatha Christie").Id
            }
        };
    }

    private List<Sale> CreateSales(BookstoreContext context)
    {
        var books = context.Books.ToList();
        var random = new Random(42); // Fixed seed for consistent data
        var sales = new List<Sale>();

        foreach (var book in books)
        {
            var numberOfSales = random.Next(1, 6);
            for (int i = 0; i < numberOfSales; i++)
            {
                var quantity = random.Next(1, 11);
                sales.Add(new Sale
                {
                    BookId = book.Id,
                    SaleDate = DateTime.Now.AddDays(-random.Next(1, 365)),
                    Quantity = quantity,
                    TotalAmount = book.Price * quantity,
                    CustomerName = $"Customer {random.Next(1, 101)}"
                });
            }
        }

        return sales;
    }
}
