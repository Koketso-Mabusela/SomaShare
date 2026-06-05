using System.ComponentModel.DataAnnotations;

namespace SomaShare.Models;

/// <summary>
/// Endorsement badges earned by students through consistent positive behaviour.
/// E.g. 'Trusted Seller', 'Community Contributor', 'Founding Member'.
/// </summary>
public class UserEndorsementBadge
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public EndorsementBadge Badge { get; set; }

    [MaxLength(200)]
    public string? AwardReason { get; set; }

    public DateTime AwardedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ApplicationUser User { get; set; } = null!;
}
