using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomaShare.Models;

public class WantedAd
{
    public int Id { get; set; }

    [Required, MaxLength(250)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Author { get; set; }

    [MaxLength(20)]
    public string? ISBN { get; set; }

    [MaxLength(50)]
    public string? CourseCode { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal? MaxBudget { get; set; }

    [MaxLength(100)]
    public string? Campus { get; set; }

    [MaxLength(800)]
    public string? Description { get; set; }

    public WantedAdStatus Status { get; set; } = WantedAdStatus.Open;

    [Required]
    public string BuyerId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ApplicationUser Buyer { get; set; } = null!;
}
