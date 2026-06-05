using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace SomaShare.Models;

public class ApplicationUser : IdentityUser
{
    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? StudentNumber { get; set; }

    [MaxLength(150)]
    public string? University { get; set; }

    [MaxLength(100)]
    public string? Campus { get; set; }

    [MaxLength(500)]
    public string? Bio { get; set; }

    public string? ProfileImageUrl { get; set; }

    /// <summary>
    /// Africanisation: Community Trust Score based on completed transactions and ratings.
    /// </summary>
    public decimal CommunityTrustScore { get; set; } = 0;

    public int CompletedTransactions { get; set; } = 0;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Stores user's preferred UI language (e.g. "en", "zu").</summary>
    [MaxLength(10)]
    public string PreferredLanguage { get; set; } = "en";

    public string FullName => $"{FirstName} {LastName}";

    // Navigation properties
    public ICollection<TextbookListing> Listings { get; set; } = new List<TextbookListing>();
    public ICollection<WantedAd> WantedAds { get; set; } = new List<WantedAd>();
    public ICollection<Offer> MadeOffers { get; set; } = new List<Offer>();
    public ICollection<Transaction> BuyerTransactions { get; set; } = new List<Transaction>();
    public ICollection<Transaction> SellerTransactions { get; set; } = new List<Transaction>();
    public ICollection<Review> GivenReviews { get; set; } = new List<Review>();
    public ICollection<Review> ReceivedReviews { get; set; } = new List<Review>();

    // Many-to-Many: Saved/Bookmarked listings
    public ICollection<UserSavedListing> SavedListings { get; set; } = new List<UserSavedListing>();

    // Endorsement badges
    public ICollection<UserEndorsementBadge> Badges { get; set; } = new List<UserEndorsementBadge>();
}
