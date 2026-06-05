using Microsoft.EntityFrameworkCore;
using SomaShare.Data;
using SomaShare.Models;

namespace SomaShare.Services;

public interface IOfferService
{
    Task<Offer> MakeOfferAsync(int listingId, string buyerId, decimal amount, string? message);
    Task AcceptOfferAsync(int offerId, string sellerId);
    Task RejectOfferAsync(int offerId, string sellerId);
    Task WithdrawOfferAsync(int offerId, string buyerId);
    Task<List<Offer>> GetOffersForListingAsync(int listingId);
    Task<List<Offer>> GetOffersByBuyerAsync(string buyerId);
}

public class OfferService : IOfferService
{
    private readonly ApplicationDbContext _db;

    public OfferService(ApplicationDbContext db) => _db = db;

    public async Task<Offer> MakeOfferAsync(int listingId, string buyerId, decimal amount, string? message)
    {
        var listing = await _db.TextbookListings.FindAsync(listingId)
            ?? throw new InvalidOperationException("Listing not found.");

        if (listing.Status != ListingStatus.Available)
            throw new InvalidOperationException("This listing is no longer available.");

        if (listing.SellerId == buyerId)
            throw new InvalidOperationException("You cannot make an offer on your own listing.");

        // Prevent duplicate pending offers from same buyer
        var existing = await _db.Offers.AnyAsync(o =>
            o.ListingId == listingId &&
            o.BuyerId == buyerId &&
            o.Status == OfferStatus.Pending);

        if (existing)
            throw new InvalidOperationException("You already have a pending offer on this listing.");

        var offer = new Offer
        {
            ListingId = listingId,
            BuyerId = buyerId,
            Amount = amount,
            Message = message,
            Status = OfferStatus.Pending
        };

        _db.Offers.Add(offer);
        await _db.SaveChangesAsync();
        return offer;
    }

    public async Task AcceptOfferAsync(int offerId, string sellerId)
    {
        var offer = await _db.Offers
            .Include(o => o.Listing)
            .FirstOrDefaultAsync(o => o.Id == offerId)
            ?? throw new InvalidOperationException("Offer not found.");

        if (offer.Listing.SellerId != sellerId)
            throw new UnauthorizedAccessException("Only the seller can accept offers.");

        if (offer.Status != OfferStatus.Pending)
            throw new InvalidOperationException("Only pending offers can be accepted.");

        // Business rule: cannot accept two offers for the same listing
        var alreadyAccepted = await _db.Offers.AnyAsync(o =>
            o.ListingId == offer.ListingId &&
            o.Status == OfferStatus.Accepted);

        if (alreadyAccepted)
            throw new InvalidOperationException("An offer for this listing has already been accepted.");

        offer.Status = OfferStatus.Accepted;
        offer.UpdatedAt = DateTime.UtcNow;

        // Auto-reject all other pending offers for this listing
        var otherOffers = await _db.Offers
            .Where(o => o.ListingId == offer.ListingId && o.Id != offerId && o.Status == OfferStatus.Pending)
            .ToListAsync();

        foreach (var o in otherOffers)
        {
            o.Status = OfferStatus.Rejected;
            o.UpdatedAt = DateTime.UtcNow;
        }

        // Create a transaction automatically
        var transaction = new Transaction
        {
            OfferId = offer.Id,
            BuyerId = offer.BuyerId,
            SellerId = sellerId,
            Amount = offer.Amount,
            PaymentMethod = PaymentMethod.CashOnMeetup,
            Status = TransactionStatus.Pending
        };

        _db.Transactions.Add(transaction);

        // Mark listing as sold
        offer.Listing.Status = ListingStatus.Sold;
        offer.Listing.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
    }

    public async Task RejectOfferAsync(int offerId, string sellerId)
    {
        var offer = await _db.Offers
            .Include(o => o.Listing)
            .FirstOrDefaultAsync(o => o.Id == offerId)
            ?? throw new InvalidOperationException("Offer not found.");

        if (offer.Listing.SellerId != sellerId)
            throw new UnauthorizedAccessException("Only the seller can reject offers.");

        offer.Status = OfferStatus.Rejected;
        offer.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task WithdrawOfferAsync(int offerId, string buyerId)
    {
        var offer = await _db.Offers.FindAsync(offerId)
            ?? throw new InvalidOperationException("Offer not found.");

        if (offer.BuyerId != buyerId)
            throw new UnauthorizedAccessException("Only the buyer can withdraw their offer.");

        if (offer.Status != OfferStatus.Pending)
            throw new InvalidOperationException("Only pending offers can be withdrawn.");

        offer.Status = OfferStatus.Withdrawn;
        offer.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task<List<Offer>> GetOffersForListingAsync(int listingId) =>
        await _db.Offers
            .Include(o => o.Buyer)
            .Where(o => o.ListingId == listingId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

    public async Task<List<Offer>> GetOffersByBuyerAsync(string buyerId) =>
        await _db.Offers
            .Include(o => o.Listing).ThenInclude(l => l.Seller)
            .Where(o => o.BuyerId == buyerId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
}
