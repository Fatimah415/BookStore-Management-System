using BookStore.Api.Controllers;
using BookStore.Api.Dtos;
using BookStore.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace BookStore.Api.Tests;

public class BooksControllerTests
{
    [Fact]
    public async Task GetBooks_ReturnsExistingBooks()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var controller = new BooksController(database.Context);

        var actionResult = await controller.GetBooks();

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var books = Assert.IsAssignableFrom<IEnumerable<Book>>(okResult.Value).ToList();
        Assert.Equal(3, books.Count);
        Assert.Contains(books, book => book.Id == 1 && book.Title == "Clean Code");
        Assert.Contains(books, book => book.Id == 2 && book.Title == "The Pragmatic Programmer");
        Assert.Contains(books, book => book.Id == 3 && book.Title == "Design Patterns");
    }

    [Fact]
    public async Task GetBook_WithExistingId_ReturnsCorrectBook()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var controller = new BooksController(database.Context);

        var actionResult = await controller.GetBook(2);

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var book = Assert.IsType<Book>(okResult.Value);
        Assert.Equal(2, book.Id);
        Assert.Equal("The Pragmatic Programmer", book.Title);
        Assert.Equal("David Thomas & Andrew Hunt", book.Author);
        Assert.Equal("Software Engineering", book.Genre);
        Assert.Equal(49.95m, book.Price);
    }

    [Fact]
    public async Task GetBook_WithMissingId_ReturnsNotFound()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var controller = new BooksController(database.Context);

        var actionResult = await controller.GetBook(999);

        Assert.IsType<NotFoundObjectResult>(actionResult.Result);
    }

    [Fact]
    public async Task CreateBook_WithValidBook_ReturnsCreatedAndPersistsBook()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var controller = new BooksController(database.Context);
        var input = new CreateBookRequest
        {
            Title = "Refactoring",
            Author = "Martin Fowler",
            Genre = "Software Engineering",
            Price = 44.50m
        };

        var actionResult = await controller.CreateBook(input);

        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        Assert.Equal(nameof(BooksController.GetBook), createdResult.ActionName);

        var createdBook = Assert.IsType<Book>(createdResult.Value);
        Assert.True(createdBook.Id > 0);
        Assert.Equal(createdBook.Id, createdResult.RouteValues!["id"]);

        var persistedBook = await database.Context.Books.FindAsync(createdBook.Id);
        Assert.NotNull(persistedBook);
        Assert.Equal("Refactoring", persistedBook.Title);
        Assert.Equal("Martin Fowler", persistedBook.Author);
        Assert.Equal("Software Engineering", persistedBook.Genre);
        Assert.Equal(44.50m, persistedBook.Price);
    }

    [Fact]
    public async Task CreateBook_ClientCannotControlGeneratedDatabaseId()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var controller = new BooksController(database.Context);
        const string json = """
            {
              "Id": 999,
              "Title": "Domain-Driven Design",
              "Author": "Eric Evans",
              "Genre": "Software Engineering",
              "Price": 59.99
            }
            """;
        var request = JsonSerializer.Deserialize<CreateBookRequest>(json);
        Assert.NotNull(request);
        Assert.Null(typeof(CreateBookRequest).GetProperty(nameof(Book.Id)));

        var actionResult = await controller.CreateBook(request);

        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var createdBook = Assert.IsType<Book>(createdResult.Value);
        Assert.NotEqual(999, createdBook.Id);
        Assert.False(await database.Context.Books.AnyAsync(book => book.Id == 999));
        Assert.True(await database.Context.Books.AnyAsync(book =>
            book.Id == createdBook.Id &&
            book.Title == "Domain-Driven Design"));
    }

    [Fact]
    public async Task UpdateBook_RouteIdControlsRecordAndClientCannotChangeEntityId()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var controller = new BooksController(database.Context);
        var untouchedBook = await database.Context.Books
            .AsNoTracking()
            .SingleAsync(book => book.Id == 2);
        const string json = """
            {
              "Id": 2,
              "Title": "Changed Title",
              "Author": "Changed Author",
              "Genre": "Changed Genre",
              "Price": 99.99
            }
            """;
        var request = JsonSerializer.Deserialize<UpdateBookRequest>(json);
        Assert.NotNull(request);
        Assert.Null(typeof(UpdateBookRequest).GetProperty(nameof(Book.Id)));

        var result = await controller.UpdateBook(1, request);

        Assert.IsType<NoContentResult>(result);
        database.Context.ChangeTracker.Clear();

        var updatedBook = await database.Context.Books
            .AsNoTracking()
            .SingleAsync(book => book.Id == 1);
        Assert.Equal(1, updatedBook.Id);
        Assert.Equal("Changed Title", updatedBook.Title);
        Assert.Equal("Changed Author", updatedBook.Author);
        Assert.Equal("Changed Genre", updatedBook.Genre);
        Assert.Equal(99.99m, updatedBook.Price);

        var persistedUntouchedBook = await database.Context.Books
            .AsNoTracking()
            .SingleAsync(book => book.Id == 2);
        Assert.Equal(untouchedBook.Title, persistedUntouchedBook.Title);
        Assert.Equal(untouchedBook.Author, persistedUntouchedBook.Author);
        Assert.Equal(untouchedBook.Genre, persistedUntouchedBook.Genre);
        Assert.Equal(untouchedBook.Price, persistedUntouchedBook.Price);
    }

    [Fact]
    public async Task UpdateBook_WithExistingId_ReturnsNoContentAndPersistsChanges()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var controller = new BooksController(database.Context);
        var input = new UpdateBookRequest
        {
            Title = "Clean Code Updated",
            Author = "Robert C. Martin",
            Genre = "Programming",
            Price = 39.99m
        };

        var result = await controller.UpdateBook(1, input);

        Assert.IsType<NoContentResult>(result);
        database.Context.ChangeTracker.Clear();

        var persistedBook = await database.Context.Books
            .AsNoTracking()
            .SingleAsync(book => book.Id == 1);
        Assert.Equal("Clean Code Updated", persistedBook.Title);
        Assert.Equal("Robert C. Martin", persistedBook.Author);
        Assert.Equal("Programming", persistedBook.Genre);
        Assert.Equal(39.99m, persistedBook.Price);
    }

    [Fact]
    public async Task UpdateBook_WithMissingId_ReturnsNotFound()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var controller = new BooksController(database.Context);
        var input = new UpdateBookRequest
        {
            Title = "Missing Book",
            Author = "Valid Author",
            Genre = "Fiction",
            Price = 10.00m
        };

        var result = await controller.UpdateBook(999, input);

        Assert.IsType<NotFoundObjectResult>(result);
        Assert.False(await database.Context.Books.AnyAsync(book => book.Id == 999));
    }

    [Fact]
    public async Task DeleteBook_WithExistingId_ReturnsNoContentAndRemovesBook()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var controller = new BooksController(database.Context);

        var result = await controller.DeleteBook(1);

        Assert.IsType<NoContentResult>(result);
        Assert.False(await database.Context.Books.AnyAsync(book => book.Id == 1));
    }

    [Fact]
    public async Task DeleteBook_WithMissingId_ReturnsNotFound()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var controller = new BooksController(database.Context);
        var originalCount = await database.Context.Books.CountAsync();

        var result = await controller.DeleteBook(999);

        Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(originalCount, await database.Context.Books.CountAsync());
    }
}
