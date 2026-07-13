using System.ComponentModel.DataAnnotations;

namespace BookStore.Api.Models;

public class Book
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    // An author is a person's name: letters plus the punctuation real names use
    // (spaces, ".", ",", "'", "-", and "&" for co-authors). No digits allowed.
    [RegularExpression(@"^[A-Za-z .,'&-]+$",
        ErrorMessage = "Author may only contain letters and the characters . , ' & - (no numbers).")]
    public string Author { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    // A genre is a category name: letters, spaces, "-" and "/" (e.g. "Sci-Fi",
    // "Non-Fiction", "Fantasy/Adventure"). No digits allowed.
    [RegularExpression(@"^[A-Za-z /-]+$",
        ErrorMessage = "Genre may only contain letters, spaces, - and / (no numbers).")]
    public string Genre { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 10000.00)]
    public decimal Price { get; set; }
}
