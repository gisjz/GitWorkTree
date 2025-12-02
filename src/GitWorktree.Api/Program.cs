using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using GitWorktree.Api.Data;
using GitWorktree.Api.Factories;
using GitWorktree.Api.Models;

using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using GitWorktree.Api.Data;
using GitWorktree.Api.Factories;
using GitWorktree.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// Add Entity Framework with In-Memory Database
builder.Services.AddDbContext<BookstoreContext>(options =>
    options.UseInMemoryDatabase("BookstoreDb"));

// Register factory pattern for sample data
builder.Services.AddScoped<ISampleDataFactory, SampleDataFactory>();

// Add OData
builder.Services.AddControllers()
    .AddOData(options => options
        .Select()
        .Filter()
        .OrderBy()
        .Expand()
        .Count()
        .SetMaxTop(100)
        .AddRouteComponents("odata", GetEdmModel()));

// Add Swagger for development
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Bookstore API",
        Version = "v1"
    });
});
// Add Entity Framework with In-Memory Database
builder.Services.AddDbContext<BookstoreContext>(options =>
    options.UseInMemoryDatabase("BookstoreDb"));

// Register factory pattern for sample data
builder.Services.AddScoped<ISampleDataFactory, SampleDataFactory>();

// Add OData
builder.Services.AddControllers()
    .AddOData(options => options
        .Select()
        .Filter()
        .OrderBy()
        .Expand()
        .Count()
        .SetMaxTop(100)
        .AddRouteComponents("odata", GetEdmModel()));

// Add Swagger for development
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Bookstore API",
        Version = "v1"
    });
});

var app = builder.Build();

// Initialize sample data using factory pattern
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<BookstoreContext>();
    var dataFactory = services.GetRequiredService<ISampleDataFactory>();
    dataFactory.Initialize(context);
}

// Initialize sample data using factory pattern
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<BookstoreContext>();
    var dataFactory = services.GetRequiredService<ISampleDataFactory>();
    dataFactory.Initialize(context);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Bookstore API V1");
    });
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Bookstore API V1");
    });
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

static IEdmModel GetEdmModel()
static IEdmModel GetEdmModel()
{
    var builder = new ODataConventionModelBuilder();
    builder.EntitySet<Author>("Authors");
    builder.EntitySet<Book>("Books");
    builder.EntitySet<Sale>("Sales");
    return builder.GetEdmModel();
    var builder = new ODataConventionModelBuilder();
    builder.EntitySet<Author>("Authors");
    builder.EntitySet<Book>("Books");
    builder.EntitySet<Sale>("Sales");
    return builder.GetEdmModel();
}
