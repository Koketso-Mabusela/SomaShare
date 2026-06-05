using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SomaShare.Data;
using SomaShare.Models;

namespace SomaShare.Services;

// Admin Summary

public class AdminSummary
{
    public int TotalUsers { get; set; }
    public int TotalListings { get; set; }
    public int PendingFlags { get; set; }
    public int CompletedTransactions { get; set; }
    public List<ApplicationUser> RecentUsers { get; set; } = new();
    public List<TextbookListing> FlaggedListings { get; set; } = new();
    public List<FlaggedContent> PendingFlagQueue { get; set; } = new();
}

// Admin Service

public interface IAdminService
{
    Task<AdminSummary> GetSummaryAsync();
    Task<List<ApplicationUser>> GetAllUsersAsync();
    Task DeactivateUserAsync(string userId);
    Task ReactivateUserAsync(string userId);
    Task DeleteListingAsync(int listingId, string reason);
    Task<List<FlaggedContent>> GetPendingFlagsAsync();
    Task ResolveFlagAsync(int flagId, FlagStatus resolution, string adminNotes);
    Task AwardBadgeAsync(string userId, EndorsementBadge badge, string reason);
    Task<List<TextbookListing>> GetAllListingsAsync();
}

public class AdminService : IAdminService
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminService(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<AdminSummary> GetSummaryAsync()
    {
        var pendingFlags = await _db.FlaggedContents
            .Include(f => f.ReportedBy)
            .Include(f => f.Listing)
            .Include(f => f.FlaggedUser)
            .Where(f => f.Status == FlagStatus.Pending)
            .OrderBy(f => f.CreatedAt)
            .ToListAsync();

        var recentUsers = await _db.Users
            .OrderByDescending(u => u.CreatedAt)
            .Take(10)
            .ToListAsync();

        return new AdminSummary
        {
            TotalUsers = await _db.Users.CountAsync(),
            TotalListings = await _db.TextbookListings.CountAsync(l => l.Status == ListingStatus.Available),
            PendingFlags = pendingFlags.Count,
            CompletedTransactions = await _db.Transactions.CountAsync(t => t.Status == TransactionStatus.Completed),
            RecentUsers = recentUsers,
            PendingFlagQueue = pendingFlags
        };
    }

    public async Task<List<ApplicationUser>> GetAllUsersAsync() =>
        await _db.Users
            .Include(u => u.Badges)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();

    public async Task DeactivateUserAsync(string userId)
    {
        var user = await _db.Users.FindAsync(userId)
            ?? throw new InvalidOperationException("User not found.");
        user.IsActive = false;
        await _userManager.SetLockoutEnabledAsync(user, true);
        await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
        await _db.SaveChangesAsync();
    }

    public async Task ReactivateUserAsync(string userId)
    {
        var user = await _db.Users.FindAsync(userId)
            ?? throw new InvalidOperationException("User not found.");
        user.IsActive = true;
        await _userManager.SetLockoutEndDateAsync(user, null);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteListingAsync(int listingId, string reason)
    {
        var listing = await _db.TextbookListings.FindAsync(listingId)
            ?? throw new InvalidOperationException("Listing not found.");
        listing.Status = ListingStatus.Withdrawn;
        listing.Description = $"[Removed by Admin: {reason}] " + listing.Description;
        listing.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task<List<FlaggedContent>> GetPendingFlagsAsync() =>
        await _db.FlaggedContents
            .Include(f => f.ReportedBy)
            .Include(f => f.Listing)
            .Include(f => f.FlaggedUser)
            .Where(f => f.Status == FlagStatus.Pending)
            .OrderBy(f => f.CreatedAt)
            .ToListAsync();

    public async Task ResolveFlagAsync(int flagId, FlagStatus resolution, string adminNotes)
    {
        var flag = await _db.FlaggedContents.FindAsync(flagId)
            ?? throw new InvalidOperationException("Flag not found.");
        flag.Status = resolution;
        flag.AdminNotes = adminNotes;
        flag.ReviewedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task AwardBadgeAsync(string userId, EndorsementBadge badge, string reason)
    {
        var already = await _db.UserEndorsementBadges
            .AnyAsync(b => b.UserId == userId && b.Badge == badge);
        if (already) return;

        _db.UserEndorsementBadges.Add(new UserEndorsementBadge
        {
            UserId = userId,
            Badge = badge,
            AwardReason = reason
        });
        await _db.SaveChangesAsync();
    }

    public async Task<List<TextbookListing>> GetAllListingsAsync() =>
        await _db.TextbookListings
            .Include(l => l.Seller)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();
}

// FlagService

public interface IFlagService
{
    Task FlagListingAsync(int listingId, string reportedByUserId, string reason);
    Task FlagUserAsync(string flaggedUserId, string reportedByUserId, string reason);
}

public class FlagService : IFlagService
{
    private readonly ApplicationDbContext _db;

    public FlagService(ApplicationDbContext db) => _db = db;

    public async Task FlagListingAsync(int listingId, string reportedByUserId, string reason)
    {
        // Prevent duplicate open flags from the same user
        var duplicate = await _db.FlaggedContents.AnyAsync(f =>
            f.ListingId == listingId &&
            f.ReportedByUserId == reportedByUserId &&
            f.Status == FlagStatus.Pending);

        if (duplicate) throw new InvalidOperationException("You have already flagged this listing.");

        _db.FlaggedContents.Add(new FlaggedContent
        {
            FlagType = FlagType.Listing,
            ListingId = listingId,
            ReportedByUserId = reportedByUserId,
            Reason = reason
        });
        await _db.SaveChangesAsync();
    }

    public async Task FlagUserAsync(string flaggedUserId, string reportedByUserId, string reason)
    {
        if (flaggedUserId == reportedByUserId)
            throw new InvalidOperationException("You cannot flag yourself.");

        var duplicate = await _db.FlaggedContents.AnyAsync(f =>
            f.FlaggedUserId == flaggedUserId &&
            f.ReportedByUserId == reportedByUserId &&
            f.Status == FlagStatus.Pending);

        if (duplicate) throw new InvalidOperationException("You have already reported this user.");

        _db.FlaggedContents.Add(new FlaggedContent
        {
            FlagType = FlagType.User,
            FlaggedUserId = flaggedUserId,
            ReportedByUserId = reportedByUserId,
            Reason = reason
        });
        await _db.SaveChangesAsync();
    }
}

// BadgeService (auto-award logic)

public interface IBadgeService
{
    Task EvaluateAndAwardAsync(string userId);
}

public class BadgeService : IBadgeService
{
    private readonly ApplicationDbContext _db;

    public BadgeService(ApplicationDbContext db) => _db = db;

    public async Task EvaluateAndAwardAsync(string userId)
    {
        var user = await _db.Users
            .Include(u => u.Badges)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null) return;

        var existingBadges = user.Badges.Select(b => b.Badge).ToHashSet();

        // Trusted Seller: 5+ completed transactions + avg rating >= 4
        if (!existingBadges.Contains(EndorsementBadge.TrustedSeller))
        {
            var txCount = await _db.Transactions.CountAsync(t =>
                t.SellerId == userId && t.Status == TransactionStatus.Completed);
            var avgRating = await _db.Reviews
                .Where(r => r.RevieweeId == userId)
                .AverageAsync(r => (double?)r.Rating) ?? 0;

            if (txCount >= 5 && avgRating >= 4.0)
            {
                _db.UserEndorsementBadges.Add(new UserEndorsementBadge
                {
                    UserId = userId,
                    Badge = EndorsementBadge.TrustedSeller,
                    AwardReason = "Completed 5+ transactions with ≥4★ average rating"
                });
            }
        }

        // Community Contributor: 10+ completed transactions
        if (!existingBadges.Contains(EndorsementBadge.CommunityContributor) &&
            user.CompletedTransactions >= 10)
        {
            _db.UserEndorsementBadges.Add(new UserEndorsementBadge
            {
                UserId = userId,
                Badge = EndorsementBadge.CommunityContributor,
                AwardReason = "10+ completed exchanges on Soma Afrika"
            });
        }

        // Top Rated: avg rating == 5 with at least 3 reviews
        if (!existingBadges.Contains(EndorsementBadge.TopRated))
        {
            var reviewCount = await _db.Reviews.CountAsync(r => r.RevieweeId == userId);
            var avgRating = await _db.Reviews
                .Where(r => r.RevieweeId == userId)
                .AverageAsync(r => (double?)r.Rating) ?? 0;

            if (reviewCount >= 3 && avgRating == 5.0)
            {
                _db.UserEndorsementBadges.Add(new UserEndorsementBadge
                {
                    UserId = userId,
                    Badge = EndorsementBadge.TopRated,
                    AwardReason = "Perfect 5★ rating across all reviews"
                });
            }
        }

        await _db.SaveChangesAsync();
    }
}
