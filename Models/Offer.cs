using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomaShare.Models;

public class Offer
{
    public int Id { get; set; }

    [Required, Column(TypeName = "decimal(10,2)")]
    [Range(0.01, 100000, ErrorMessage = "Offer amount must be greater than zero.")]
    public decimal Amount { get; set; }

    [MaxLength(500)]
    public string? Message { get; set; }

    public OfferStatus Status { get; set; } = OfferStatus.Pending;

    [Required]
    public int ListingId { get; set; }

    [Required]
    public string BuyerId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public TextbookListing Listing { get; set; } = null!;
    public ApplicationUser Buyer { get; set; } = null!;
    public Transaction? Transaction { get; set; }
}
