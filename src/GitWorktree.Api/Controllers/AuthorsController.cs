using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using GitWorktree.Api.Data;
using GitWorktree.Api.Models;

namespace GitWorktree.Api.Controllers;

public class AuthorsController : ODataController
{
    private readonly BookstoreContext _context;

    public AuthorsController(BookstoreContext context)
    {
        _context = context;
    }

    [EnableQuery]
    public IActionResult Get()
    {
        return Ok(_context.Authors.Include(a => a.Books));
    }

    [EnableQuery]
    public IActionResult Get(int key)
    {
        var author = _context.Authors
            .Include(a => a.Books)
            .FirstOrDefault(a => a.Id == key);

        if (author == null)
        {
            return NotFound();
        }

        return Ok(author);
    }

    public IActionResult Post([FromBody] Author author)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.Authors.Add(author);
        _context.SaveChanges();

        return Created(author);
    }

    public IActionResult Put(int key, [FromBody] Author author)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var existingAuthor = _context.Authors.Find(key);
        if (existingAuthor == null)
        {
            return NotFound();
        }

        existingAuthor.Name = author.Name;
        existingAuthor.Country = author.Country;
        existingAuthor.BirthDate = author.BirthDate;

        _context.SaveChanges();

        return Updated(existingAuthor);
    }

    public IActionResult Delete(int key)
    {
        var author = _context.Authors.Find(key);
        if (author == null)
        {
            return NotFound();
        }

        _context.Authors.Remove(author);
        _context.SaveChanges();

        return NoContent();
    }
}
