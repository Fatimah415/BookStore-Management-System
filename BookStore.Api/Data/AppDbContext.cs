using BookStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Data;

public class AppDbContext : DbContext
{
    // Constructor receives options (connection string, provider, etc.)
    // configured externally in Program.cs — keeps DbContext provider-agnostic.
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Represents the "Books" table in the database.
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Fluent API configuration ─────────────────────────────────────────
        // Decimal precision: DECIMAL(10,2) → supports up to 99,999,999.99
        // DataAnnotations cannot configure precision/scale — Fluent API is required.
        modelBuilder.Entity<Book>()
            .Property(b => b.Price)
            .HasColumnType("decimal(10,2)");

        // ── Seed Data ────────────────────────────────────────────────────────
        // Explicit IDs are required for EF Core seed data so it can track
        // whether each row already exists during migrations.
        modelBuilder.Entity<Book>().HasData(
            new Book
            {
                Id     = 1,
                Title  = "Clean Code",
                Author = "Robert C. Martin",
                Genre  = "Software Engineering",
                Price  = 35.99m
            },
            new Book
            {
                Id     = 2,
                Title  = "The Pragmatic Programmer",
                Author = "David Thomas & Andrew Hunt",
                Genre  = "Software Engineering",
                Price  = 49.95m
            },
            new Book
            {
                Id     = 3,
                Title  = "Design Patterns",
                Author = "Gang of Four",
                Genre  = "Software Architecture",
                Price  = 54.99m
            }
        );
    }
}
