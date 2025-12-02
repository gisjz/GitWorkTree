using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using GitWorktree.Api.Data;
using GitWorktree.Api.Models;

namespace GitWorktree.Api.Controllers;

public class BooksController : ODataController
{
    private readonly BookstoreContext _context;

    public BooksController(BookstoreContext context)
    {
        _context = context;
    }

    [EnableQuery]
    public IActionResult Get()
    {
        return Ok(_context.Books.Include(b => b.Author).Include(b => b.Sales));
    }

    [EnableQuery]
    public IActionResult Get(int key)
    {
        var book = _context.Books
            .Include(b => b.Author)
            .Include(b => b.Sales)
            .FirstOrDefault(b => b.Id == key);

        if (book == null)
        {
            return NotFound();
        }

        return Ok(book);
    }

    public IActionResult Post([FromBody] Book book)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.Books.Add(book);
        _context.SaveChanges();

        return Created(book);
    }

    public IActionResult Put(int key, [FromBody] Book book)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var existingBook = _context.Books.Find(key);
        if (existingBook == null)
        {
            return NotFound();
        }

        existingBook.Title = book.Title;
        existingBook.ISBN = book.ISBN;
        existingBook.Price = book.Price;
        existingBook.PublishedDate = book.PublishedDate;
        existingBook.Genre = book.Genre;
        existingBook.AuthorId = book.AuthorId;

        _context.SaveChanges();

        return Updated(existingBook);
    }

    public IActionResult Delete(int key)
    {
        var book = _context.Books.Find(key);
        if (book == null)
        {
            return NotFound();
        }

        _context.Books.Remove(book);
        _context.SaveChanges();

        return NoContent();
    }
}
