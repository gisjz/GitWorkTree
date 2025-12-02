using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using GitWorktree.Api.Data;
using GitWorktree.Api.Models;

namespace GitWorktree.Api.Controllers;

public class SalesController : ODataController
{
    private readonly BookstoreContext _context;

    public SalesController(BookstoreContext context)
    {
        _context = context;
    }

    [EnableQuery]
    public IActionResult Get()
    {
        return Ok(_context.Sales.Include(s => s.Book).ThenInclude(b => b.Author));
    }

    [EnableQuery]
    public IActionResult Get(int key)
    {
        var sale = _context.Sales
            .Include(s => s.Book)
            .ThenInclude(b => b.Author)
            .FirstOrDefault(s => s.Id == key);

        if (sale == null)
        {
            return NotFound();
        }

        return Ok(sale);
    }

    public IActionResult Post([FromBody] Sale sale)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.Sales.Add(sale);
        _context.SaveChanges();

        return Created(sale);
    }

    public IActionResult Put(int key, [FromBody] Sale sale)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var existingSale = _context.Sales.Find(key);
        if (existingSale == null)
        {
            return NotFound();
        }

        existingSale.BookId = sale.BookId;
        existingSale.SaleDate = sale.SaleDate;
        existingSale.Quantity = sale.Quantity;
        existingSale.TotalAmount = sale.TotalAmount;
        existingSale.CustomerName = sale.CustomerName;

        _context.SaveChanges();

        return Updated(existingSale);
    }

    public IActionResult Delete(int key)
    {
        var sale = _context.Sales.Find(key);
        if (sale == null)
        {
            return NotFound();
        }

        _context.Sales.Remove(sale);
        _context.SaveChanges();

        return NoContent();
    }
}
