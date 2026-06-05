using Microsoft.EntityFrameworkCore;
using SomaShare.Data;
using SomaShare.Models;

namespace SomaShare.Services;

// Transaction

public interface ITransactionService
{
    Task<List<Transaction>> GetByUserAsync(string userId);
    Task<Transaction?> GetByIdAsync(int id);
    Task CompleteTransactionAsync(int transactionId, string userId, string? meetupLocation);
    Task CancelTransactionAsync(int transactionId, string userId);
}

public class TransactionService : ITransactionService
{
    private readonly ApplicationDbContext _db;

    public TransactionService(ApplicationDbContext db) => _db = db;

    public async Task<List<Transaction>> GetByUserAsync(string userId) =>
        await _db.Transactions
            .Include(t => t.Offer).ThenInclude(o => o.Listing)
            .Include(t => t.Buyer)
            .Include(t => t.Seller)
            .Include(t => t.Review)
            .Where(t => t.BuyerId == userId || t.SellerId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

    public async Task<Transaction?> GetByIdAsync(int id) =>
        await _db.Transactions
            .Include(t => t.Offer).ThenInclude(o => o.Listing)
            .Include(t => t.Buyer)
            .Include(t => t.Seller)
            .Include(t => t.Review)
            .FirstOrDefaultAsync(t => t.Id == id);

    public async Task CompleteTransactionAsync(int transactionId, string userId, string? meetupLocation)
    {
        var tx = await _db.Transactions
            .Include(t => t.Buyer)
            .Include(t => t.Seller)
            .FirstOrDefaultAsync(t => t.Id == transactionId)
            ?? throw new InvalidOperationException("Transaction not found.");

        if (tx.BuyerId != userId && tx.SellerId != userId)
            throw new UnauthorizedAccessException("Not your transaction.");

        if (tx.Status != TransactionStatus.Pending)
            throw new InvalidOperationException("Transaction is not in pending state.");

        tx.Status = TransactionStatus.Completed;
        tx.CompletedAt = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(meetupLocation))
            tx.MeetupLocation = meetupLocation;

        // Update community trust scores for both parties
        await UpdateTrustScoreAsync(tx.BuyerId);
        await UpdateTrustScoreAsync(tx.SellerId);

        await _db.SaveChangesAsync();
    }

    public async Task CancelTransactionAsync(int transactionId, string userId)
    {
        var tx = await _db.Transactions
            .Include(t => t.Offer).ThenInclude(o => o.Listing)
            .FirstOrDefaultAsync(t => t.Id == transactionId)
            ?? throw new InvalidOperationException("Transaction not found.");

        if (tx.BuyerId != userId && tx.SellerId != userId)
            throw new UnauthorizedAccessException("Not your transaction.");

        tx.Status = TransactionStatus.Cancelled;

        // Re-open the listing
        tx.Offer.Listing.Status = ListingStatus.Available;
        tx.Offer.Listing.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
    }

    private async Task UpdateTrustScoreAsync(string userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return;

        user.CompletedTransactions++;

        var avgRating = await _db.Reviews
            .Where(r => r.RevieweeId == userId)
            .AverageAsync(r => (double?)r.Rating) ?? 0;

        // Trust score = weighted average of rating (70%) + transaction count capped at 30%
        var txScore = Math.Min(user.CompletedTransactions / 10.0, 1.0) * 1.5;
        user.CommunityTrustScore = (decimal)Math.Round(avgRating * 0.7 + txScore, 2);
    }
}

// Review

public interface IReviewService
{
    Task<Review> CreateAsync(int transactionId, string reviewerId, int rating, string? comment);
    Task<List<Review>> GetForUserAsync(string userId);
    Task<double> GetAverageRatingAsync(string userId);
}

public class ReviewService : IReviewService
{
    private readonly ApplicationDbContext _db;

    public ReviewService(ApplicationDbContext db) => _db = db;

    public async Task<Review> CreateAsync(int transactionId, string reviewerId, int rating, string? comment)
    {
        var tx = await _db.Transactions
            .Include(t => t.Review)
            .FirstOrDefaultAsync(t => t.Id == transactionId)
            ?? throw new InvalidOperationException("Transaction not found.");

        if (tx.Status != TransactionStatus.Completed)
            throw new InvalidOperationException("You can only review completed transactions.");

        if (tx.BuyerId != reviewerId && tx.SellerId != reviewerId)
            throw new UnauthorizedAccessException("Not your transaction.");

        if (tx.Review != null)
            throw new InvalidOperationException("This transaction has already been reviewed.");

        var revieweeId = tx.BuyerId == reviewerId ? tx.SellerId : tx.BuyerId;

        var review = new Review
        {
            TransactionId = transactionId,
            ReviewerId = reviewerId,
            RevieweeId = revieweeId,
            Rating = rating,
            Comment = comment
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();
        return review;
    }

    public async Task<List<Review>> GetForUserAsync(string userId) =>
        await _db.Reviews
            .Include(r => r.Reviewer)
            .Include(r => r.Transaction).ThenInclude(t => t.Offer).ThenInclude(o => o.Listing)
            .Where(r => r.RevieweeId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public async Task<double> GetAverageRatingAsync(string userId) =>
        await _db.Reviews
            .Where(r => r.RevieweeId == userId)
            .AverageAsync(r => (double?)r.Rating) ?? 0;
}

// Dashboard

public class DashboardSummary
{
    public List<TextbookListing> MyListings { get; set; } = new();
    public List<Offer> MyOffers { get; set; } = new();
    public List<Transaction> MyTransactions { get; set; } = new();
    public List<Review> MyReviews { get; set; } = new();
    public List<TextbookListing> SavedListings { get; set; } = new();
    public int ActiveListings { get; set; }
    public int PendingOffers { get; set; }
    public int PendingTransactions { get; set; }
    public double AverageRating { get; set; }
}

public interface IDashboardService
{
    Task<DashboardSummary> GetSummaryAsync(string userId);
}

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _db;

    public DashboardService(ApplicationDbContext db) => _db = db;

    public async Task<DashboardSummary> GetSummaryAsync(string userId)
    {
        var listings = await _db.TextbookListings
            .Include(l => l.Offers)
            .Where(l => l.SellerId == userId)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();

        var offers = await _db.Offers
            .Include(o => o.Listing)
            .Where(o => o.BuyerId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var transactions = await _db.Transactions
            .Include(t => t.Offer).ThenInclude(o => o.Listing)
            .Include(t => t.Buyer)
            .Include(t => t.Seller)
            .Include(t => t.Review)
            .Where(t => t.BuyerId == userId || t.SellerId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        var reviews = await _db.Reviews
            .Include(r => r.Reviewer)
            .Where(r => r.RevieweeId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var saved = await _db.UserSavedListings
            .Include(s => s.Listing).ThenInclude(l => l.Seller)
            .Where(s => s.UserId == userId)
            .Select(s => s.Listing)
            .ToListAsync();

        var avgRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;

        return new DashboardSummary
        {
            MyListings = listings,
            MyOffers = offers,
            MyTransactions = transactions,
            MyReviews = reviews,
            SavedListings = saved,
            ActiveListings = listings.Count(l => l.Status == ListingStatus.Available),
            PendingOffers = offers.Count(o => o.Status == OfferStatus.Pending),
            PendingTransactions = transactions.Count(t => t.Status == TransactionStatus.Pending),
            AverageRating = Math.Round(avgRating, 1)
        };
    }
}
