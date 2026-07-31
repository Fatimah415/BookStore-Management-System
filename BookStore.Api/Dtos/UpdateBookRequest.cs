using System.ComponentModel.DataAnnotations;

namespace BookStore.Api.Dtos;

public class UpdateBookRequest
{
    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [RegularExpression(@"^[A-Za-z .,'&-]+$",
        ErrorMessage = "Author may only contain letters and the characters . , ' & - (no numbers).")]
    public string Author { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [RegularExpression(@"^[A-Za-z /-]+$",
        ErrorMessage = "Genre may only contain letters, spaces, - and / (no numbers).")]
    public string Genre { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 10000.00)]
    public decimal Price { get; set; }
}
