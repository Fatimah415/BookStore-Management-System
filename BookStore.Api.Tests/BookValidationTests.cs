using System.ComponentModel.DataAnnotations;
using BookStore.Api.Controllers;
using BookStore.Api.Dtos;
using BookStore.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Tests;

public class BookValidationTests
{
    [Fact]
    public async Task Book_WithMissingRequiredInput_ReturnsBadRequestAndIsNotPersisted()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var controller = new BooksController(database.Context);
        var originalCount = await database.Context.Books.CountAsync();
        var books = new[]
        {
            new CreateBookRequest { Title = "", Author = "Valid Author", Genre = "Fiction", Price = 10m },
            new CreateBookRequest { Title = "Valid Title", Author = "", Genre = "Fiction", Price = 10m },
            new CreateBookRequest { Title = "Valid Title", Author = "Valid Author", Genre = "", Price = 10m }
        };

        foreach (var book in books)
        {
            var results = Validate(book);
            Assert.NotEmpty(results);

            AddValidationErrors(controller, results);
            var actionResult = await controller.CreateBook(book);

            Assert.IsType<BadRequestObjectResult>(actionResult.Result);
            controller.ModelState.Clear();
        }

        Assert.Equal(originalCount, await database.Context.Books.CountAsync());
    }

    [Fact]
    public async Task Book_WithPricesOutsideCurrentRange_ReturnsBadRequestAndIsNotPersisted()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var controller = new BooksController(database.Context);
        var originalCount = await database.Context.Books.CountAsync();
        var invalidPrices = new[] { -0.01m, 0m, 10000.01m };

        foreach (var price in invalidPrices)
        {
            var book = new CreateBookRequest
            {
                Title = "Valid Title",
                Author = "Valid Author",
                Genre = "Fiction",
                Price = price
            };

            var results = Validate(book);

            Assert.Contains(results, result =>
                result.MemberNames.Contains(nameof(Book.Price)));

            AddValidationErrors(controller, results);
            var actionResult = await controller.CreateBook(book);

            Assert.IsType<BadRequestObjectResult>(actionResult.Result);
            controller.ModelState.Clear();
        }

        Assert.Equal(originalCount, await database.Context.Books.CountAsync());
    }

    [Fact]
    public async Task Book_WithWhitespaceOnlyText_IsCurrentlyRejectedAndNotPersisted()
    {
        var input = new CreateBookRequest
        {
            Title = "   ",
            Author = "   ",
            Genre = "   ",
            Price = 10m
        };

        var validationResults = Validate(input);

        Assert.Contains(validationResults, result =>
            result.MemberNames.Contains(nameof(Book.Title)));
        Assert.Contains(validationResults, result =>
            result.MemberNames.Contains(nameof(Book.Author)));
        Assert.Contains(validationResults, result =>
            result.MemberNames.Contains(nameof(Book.Genre)));

        await using var database = await SqliteTestDatabase.CreateAsync();
        var controller = new BooksController(database.Context);
        var originalCount = await database.Context.Books.CountAsync();

        AddValidationErrors(controller, validationResults);
        var actionResult = await controller.CreateBook(input);

        Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        Assert.Equal(originalCount, await database.Context.Books.CountAsync());
    }

    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            results,
            validateAllProperties: true);

        return results;
    }

    private static void AddValidationErrors(
        ControllerBase controller,
        IEnumerable<ValidationResult> validationResults)
    {
        foreach (var result in validationResults)
        {
            var members = result.MemberNames.DefaultIfEmpty(string.Empty);
            foreach (var member in members)
            {
                controller.ModelState.AddModelError(
                    member,
                    result.ErrorMessage ?? "Validation failed.");
            }
        }
    }
}
