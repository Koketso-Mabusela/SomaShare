using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomaShare.Models;

public class TextbookListing
{
    public int Id { get; set; }

    [Required, MaxLength(250)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Author { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? ISBN { get; set; }

    [MaxLength(50)]
    public string? CourseCode { get; set; }

    [Required]
    public BookCondition Condition { get; set; }

    [Required, Column(TypeName = "decimal(10,2)")]
    [Range(0.01, 100000, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }

    [Required, MaxLength(100)]
    public string Campus { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    /// <summary>
    /// Africanisation: Language in which the textbook is written/used for instruction.
    /// Helps students find books matching their course's language of delivery.
    /// </summary>
    [MaxLength(50)]
    public string? LanguageOfInstruction { get; set; } = "English";

    public ListingStatus Status { get; set; } = ListingStatus.Available;

    [Required]
    public string SellerId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ApplicationUser Seller { get; set; } = null!;
    public ICollection<Offer> Offers { get; set; } = new List<Offer>();

    // Many-to-Many
    public ICollection<UserSavedListing> SavedByUsers { get; set; } = new List<UserSavedListing>();
}
