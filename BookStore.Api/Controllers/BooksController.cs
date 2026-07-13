using BookStore.Api.Data;
using BookStore.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;

    // AppDbContext is injected by the DI container — no manual instantiation.
    public BooksController(AppDbContext context)
    {
        _context = context;
    }

    // ── GET /api/books ───────────────────────────────────────────────────────
    /// <summary>Returns all books in the database.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Book>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
    {
        var books = await _context.Books.ToListAsync();
        return Ok(books);
    }

    // ── GET /api/books/{id} ──────────────────────────────────────────────────
    /// <summary>Returns a single book by its ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Book), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Book>> GetBook(int id)
    {
        var book = await _context.Books.FindAsync(id);

        if (book is null)
            return NotFound(new { message = $"Book with ID {id} was not found." });

        return Ok(book);
    }

    // ── POST /api/books ──────────────────────────────────────────────────────
    /// <summary>Creates a new book. Returns the created resource with its Location header.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Book), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Book>> CreateBook([FromBody] Book book)
    {
        // [ApiController] automatically returns 400 if ModelState is invalid,
        // but explicit guard makes the intent clear when ModelState is checked manually.
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        // 201 Created + Location header pointing to GET /api/books/{id}
        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
    }

    // ── PUT /api/books/{id} ──────────────────────────────────────────────────
    /// <summary>Replaces all fields of an existing book.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateBook(int id, [FromBody] Book book)
    {
        // Route ID and body ID must match to prevent accidental overwrites.
        if (id != book.Id)
            return BadRequest(new { message = "Route ID and book ID must match." });

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Mark entity as modified — EF Core will generate an UPDATE statement.
        _context.Entry(book).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Confirm whether the record actually exists before reporting 404.
            if (!await _context.Books.AnyAsync(b => b.Id == id))
                return NotFound(new { message = $"Book with ID {id} was not found." });

            throw; // Re-throw unexpected concurrency issues.
        }

        return NoContent();
    }

    // ── DELETE /api/books/{id} ───────────────────────────────────────────────
    /// <summary>Deletes a book by ID.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var book = await _context.Books.FindAsync(id);

        if (book is null)
            return NotFound(new { message = $"Book with ID {id} was not found." });

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
