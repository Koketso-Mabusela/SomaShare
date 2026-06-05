using System.ComponentModel.DataAnnotations;

namespace SomaShare.Models;

/// <summary>
/// Stores community flag/reports on listings or users.
/// Flagged content enters an admin review queue within 24 hours.
/// </summary>
public class FlaggedContent
{
    public int Id { get; set; }

    [Required]
    public FlagType FlagType { get; set; }

    /// <summary>
    /// The ID of the flagged listing (if FlagType == Listing).
    /// </summary>
    public int? ListingId { get; set; }

    /// <summary>
    /// The ID of the flagged user (if FlagType == User).
    /// </summary>
    public string? FlaggedUserId { get; set; }

    [Required, MaxLength(500)]
    public string Reason { get; set; } = string.Empty;

    public FlagStatus Status { get; set; } = FlagStatus.Pending;

    [MaxLength(500)]
    public string? AdminNotes { get; set; }

    [Required]
    public string ReportedByUserId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }

    // Navigation
    public ApplicationUser ReportedBy { get; set; } = null!;
    public TextbookListing? Listing { get; set; }
    public ApplicationUser? FlaggedUser { get; set; }
}
