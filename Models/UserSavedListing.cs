namespace SomaShare.Models;

/// <summary>
/// Join table for Many-to-Many: Users can save/bookmark multiple listings.
/// </summary>
public class UserSavedListing
{
    public string UserId { get; set; } = string.Empty;
    public int ListingId { get; set; }
    public DateTime SavedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ApplicationUser User { get; set; } = null!;
    public TextbookListing Listing { get; set; } = null!;
}
