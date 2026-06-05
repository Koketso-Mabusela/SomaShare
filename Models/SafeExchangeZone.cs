using System.ComponentModel.DataAnnotations;

namespace SomaShare.Models;

/// <summary>
/// Africanisation: Admin-curated safe campus exchange zones
/// (e.g. library reception, security office, student centre).
/// Only these locations appear as meetup options during transaction flow.
/// </summary>
public class SafeExchangeZone
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Campus { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    [MaxLength(300)]
    public string? Address { get; set; }

    /// <summary>Emergency contact number for campus security at this location.</summary>
    [MaxLength(20)]
    public string? SecurityContactNumber { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
