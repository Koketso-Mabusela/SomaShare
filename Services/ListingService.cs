using Microsoft.EntityFrameworkCore;
using SomaShare.Data;
using SomaShare.Models;

namespace SomaShare.Services;

// DTOs

public class ListingFilterDto
{
    public string? SearchTerm { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public BookCondition? Condition { get; set; }
    public string? Campus { get; set; }
    public string? SortBy { get; set; } = "newest";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

// Interface

public interface IListingService
{
    Task<PagedResult<TextbookListing>> GetListingsAsync(ListingFilterDto filter);
    Task<TextbookListing?> GetByIdAsync(int id);
    Task<TextbookListing> CreateAsync(TextbookListing listing);
    Task<TextbookListing> UpdateAsync(TextbookListing listing);
    Task DeleteAsync(int id, string userId);
    Task<List<TextbookListing>> GetBySellerAsync(string sellerId);
    Task ToggleSaveAsync(string userId, int listingId);
    Task<bool> IsSavedByUserAsync(string userId, int listingId);
    Task<List<TextbookListing>> GetSavedByUserAsync(string userId);
}

// Implementation

public class ListingService : IListingService
{
    private readonly ApplicationDbContext _db;

    public ListingService(ApplicationDbContext db) => _db = db;

    public async Task<PagedResult<TextbookListing>> GetListingsAsync(ListingFilterDto filter)
    {
        IQueryable<TextbookListing> query = _db.TextbookListings
            .Include(l => l.Seller)
            .Where(l => l.Status == ListingStatus.Available);

        // Search across title, author, ISBN, course code
        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.ToLower();
            query = query.Where(l =>
                l.Title.ToLower().Contains(term) ||
                l.Author.ToLower().Contains(term) ||
                (l.ISBN != null && l.ISBN.Contains(term)) ||
                (l.CourseCode != null && l.CourseCode.ToLower().Contains(term)));
        }

        if (filter.MinPrice.HasValue)
            query = query.Where(l => l.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(l => l.Price <= filter.MaxPrice.Value);

        if (filter.Condition.HasValue)
            query = query.Where(l => l.Condition == filter.Condition.Value);

        if (!string.IsNullOrWhiteSpace(filter.Campus))
            query = query.Where(l => l.Campus == filter.Campus);

        query = filter.SortBy switch
        {
            "price_asc"  => query.OrderBy(l => l.Price),
            "price_desc" => query.OrderByDescending(l => l.Price),
            _            => query.OrderByDescending(l => l.CreatedAt)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<TextbookListing>
        {
            Items = items,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<TextbookListing?> GetByIdAsync(int id) =>
        await _db.TextbookListings
            .Include(l => l.Seller).ThenInclude(s => s.Badges)
            .Include(l => l.Offers).ThenInclude(o => o.Buyer)
            .FirstOrDefaultAsync(l => l.Id == id);

    public async Task<TextbookListing> CreateAsync(TextbookListing listing)
    {
        listing.CreatedAt = DateTime.UtcNow;
        listing.UpdatedAt = DateTime.UtcNow;
        _db.TextbookListings.Add(listing);
        await _db.SaveChangesAsync();
        return listing;
    }

    public async Task<TextbookListing> UpdateAsync(TextbookListing listing)
    {
        listing.UpdatedAt = DateTime.UtcNow;
        _db.TextbookListings.Update(listing);
        await _db.SaveChangesAsync();
        return listing;
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var listing = await _db.TextbookListings.FindAsync(id)
            ?? throw new InvalidOperationException("Listing not found.");

        if (listing.SellerId != userId)
            throw new UnauthorizedAccessException("You can only delete your own listings.");

        listing.Status = ListingStatus.Withdrawn;
        listing.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task<List<TextbookListing>> GetBySellerAsync(string sellerId) =>
        await _db.TextbookListings
            .Where(l => l.SellerId == sellerId)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();

    public async Task ToggleSaveAsync(string userId, int listingId)
    {
        var existing = await _db.UserSavedListings
            .FindAsync(userId, listingId);

        if (existing != null)
            _db.UserSavedListings.Remove(existing);
        else
            _db.UserSavedListings.Add(new UserSavedListing
            {
                UserId = userId,
                ListingId = listingId
            });

        await _db.SaveChangesAsync();
    }

    public async Task<bool> IsSavedByUserAsync(string userId, int listingId) =>
        await _db.UserSavedListings.AnyAsync(s => s.UserId == userId && s.ListingId == listingId);

    public async Task<List<TextbookListing>> GetSavedByUserAsync(string userId) =>
        await _db.UserSavedListings
            .Where(s => s.UserId == userId)
            .Include(s => s.Listing).ThenInclude(l => l.Seller)
            .Select(s => s.Listing)
            .ToListAsync();
}
