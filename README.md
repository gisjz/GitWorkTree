# Bookstore Web API

A comprehensive ASP.NET Core Web API built with OData v4, Entity Framework Core In-Memory database, implementing the Factory Pattern for sample data generation.

## Features

- **OData v4 Support**: Full OData query capabilities including $filter, $expand, $orderby, $top, $skip, $count
- **Entity Framework Core In-Memory Database**: Fast, lightweight database for development and testing
- **Factory Pattern**: Clean implementation for sample data initialization
- **Swagger/OpenAPI**: Interactive API documentation available in development mode
- **RESTful CRUD Operations**: Complete Create, Read, Update, Delete operations for all entities

## Entities

### Author
- Id (int)
- Name (string, required, max 100)
- Country (string, max 50)
- BirthDate (DateTime?)
- Books (collection)

### Book
- Id (int)
- Title (string, required, max 200)
- ISBN (string, required, unique, max 20)
- Price (decimal)
- PublishedDate (DateTime)
- Genre (string, max 50)
- AuthorId (int, foreign key)
- Author (navigation property)
- Sales (collection)

### Sale
- Id (int)
- BookId (int, foreign key)
- Book (navigation property)
- SaleDate (DateTime)
- Quantity (int)
- TotalAmount (decimal)
- CustomerName (string, max 100)

## Sample Data

The factory pattern implementation seeds the database with:
- 5 Authors (J.K. Rowling, George R.R. Martin, J.R.R. Tolkien, Stephen King, Agatha Christie)
- 10 Books across various genres (Fantasy, Horror, Mystery)
- 29 Sales transactions with random customers and quantities

## Getting Started

### Run the Application

```bash
dotnet run
```

The API will start on `http://localhost:5287` (or the port shown in console output)

### Access Swagger UI

In development mode, access the interactive API documentation at:
```
http://localhost:5287/swagger
```

## OData Endpoints

### Authors
```
GET /odata/Authors
GET /odata/Authors(1)
POST /odata/Authors
PUT /odata/Authors(1)
DELETE /odata/Authors(1)
```

### Books
```
GET /odata/Books
GET /odata/Books(1)
POST /odata/Books
PUT /odata/Books(1)
DELETE /odata/Books(1)
```

### Sales
```
GET /odata/Sales
GET /odata/Sales(1)
POST /odata/Sales
PUT /odata/Sales(1)
DELETE /odata/Sales(1)
```

## Example OData Queries

### Filter books by price
```
GET /odata/Books?$filter=Price gt 30
```

### Get books with author information
```
GET /odata/Books?$expand=Author
```

### Get authors with their books
```
GET /odata/Authors?$expand=Books
```

### Order books by price descending
```
GET /odata/Books?$orderby=Price desc
```

### Get top 5 sales with book and author details
```
GET /odata/Sales?$expand=Book($expand=Author)&$top=5
```

### Get count of all books
```
GET /odata/Books/$count
```

### Filter by genre and expand author
```
GET /odata/Books?$filter=Genre eq 'Fantasy'&$expand=Author
```

## Project Structure

```
src/GitWorktree.Api/
├── Controllers/           # OData controllers
│   ├── AuthorsController.cs
│   ├── BooksController.cs
│   └── SalesController.cs
├── Data/                  # Database context
│   └── BookstoreContext.cs
├── Factories/             # Factory pattern implementation
│   ├── ISampleDataFactory.cs
│   └── SampleDataFactory.cs
├── Models/                # Entity models
│   ├── Author.cs
│   ├── Book.cs
│   └── Sale.cs
└── Program.cs             # Application configuration
```

## Technologies Used

- **.NET 10.0**
- **ASP.NET Core Web API**
- **Microsoft.AspNetCore.OData 9.1.0** - OData v4 support
- **Microsoft.EntityFrameworkCore.InMemory 10.0.0** - In-memory database
- **Swashbuckle.AspNetCore 7.2.0** - Swagger/OpenAPI documentation

## Design Patterns

### Factory Pattern
The `ISampleDataFactory` interface and `SampleDataFactory` implementation provide a clean way to initialize sample data:

```csharp
public interface ISampleDataFactory
{
    void Initialize(BookstoreContext context);
}
```

Benefits:
- Separation of concerns
- Easy to test
- Can be extended with different implementations
- Dependency injection friendly

## Development

### Build the Project
```bash
dotnet build
```

### Run Tests
```bash
dotnet test
```

### Restore Dependencies
```bash
dotnet restore
```

## Configuration

The application uses in-memory database, so no connection string configuration is needed. All settings are configured in [Program.cs](src/GitWorktree.Api/Program.cs:1).

## API Testing

A test file [test-api.http](test-api.http:1) is provided with example requests for all endpoints. You can use tools like:
- REST Client (VS Code extension)
- Postman
- curl
- Swagger UI (built-in)
