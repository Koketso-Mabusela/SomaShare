using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomaShare.Models;

public class Transaction
{
    public int Id { get; set; }

    [Required, Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }

    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CashOnMeetup;

    /// <summary>
    /// Africanisation: Links to a curated campus-approved Safe Exchange Zone.
    /// </summary>
    public int? SafeExchangeZoneId { get; set; }

    [MaxLength(300)]
    public string? MeetupLocation { get; set; }

    /// <summary>
    /// Campus security emergency contact displayed during meetup.
    /// </summary>
    [MaxLength(20)]
    public string? EmergencyContactNumber { get; set; }

    public TransactionStatus Status { get; set; } = TransactionStatus.Pending;

    public int OfferId { get; set; }

    [Required]
    public string BuyerId { get; set; } = string.Empty;

    [Required]
    public string SellerId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    // Navigation
    public Offer Offer { get; set; } = null!;
    public ApplicationUser Buyer { get; set; } = null!;
    public ApplicationUser Seller { get; set; } = null!;
    public SafeExchangeZone? SafeExchangeZone { get; set; }
    public Review? Review { get; set; }
}
