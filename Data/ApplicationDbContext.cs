using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SomaShare.Models;

namespace SomaShare.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<TextbookListing> TextbookListings => Set<TextbookListing>();
    public DbSet<WantedAd> WantedAds => Set<WantedAd>();
    public DbSet<Offer> Offers => Set<Offer>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<UserSavedListing> UserSavedListings => Set<UserSavedListing>();
    public DbSet<FlaggedContent> FlaggedContents => Set<FlaggedContent>();
    public DbSet<SafeExchangeZone> SafeExchangeZones => Set<SafeExchangeZone>();
    public DbSet<UserEndorsementBadge> UserEndorsementBadges => Set<UserEndorsementBadge>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // TextbookListing 
        builder.Entity<TextbookListing>(e =>
        {
            e.HasIndex(x => x.Title);
            e.HasIndex(x => x.ISBN);
            e.HasIndex(x => x.CourseCode);
            e.HasIndex(x => x.Campus);
            e.HasIndex(x => x.Status);

            e.HasOne(x => x.Seller)
             .WithMany(u => u.Listings)
             .HasForeignKey(x => x.SellerId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // WantedAd 
        builder.Entity<WantedAd>(e =>
        {
            e.HasIndex(x => x.CourseCode);
            e.HasIndex(x => x.Status);

            e.HasOne(x => x.Buyer)
             .WithMany(u => u.WantedAds)
             .HasForeignKey(x => x.BuyerId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Offer 
        builder.Entity<Offer>(e =>
        {
            e.HasIndex(x => x.Status);

            e.HasOne(x => x.Listing)
             .WithMany(l => l.Offers)
             .HasForeignKey(x => x.ListingId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Buyer)
             .WithMany(u => u.MadeOffers)
             .HasForeignKey(x => x.BuyerId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Transaction 
        builder.Entity<Transaction>(e =>
        {
            e.HasIndex(x => x.Status);

            // One-to-One with Offer
            e.HasOne(x => x.Offer)
             .WithOne(o => o.Transaction)
             .HasForeignKey<Transaction>(x => x.OfferId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Buyer)
             .WithMany(u => u.BuyerTransactions)
             .HasForeignKey(x => x.BuyerId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Seller)
             .WithMany(u => u.SellerTransactions)
             .HasForeignKey(x => x.SellerId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Review 
        builder.Entity<Review>(e =>
        {
            // One-to-One with Transaction
            e.HasOne(x => x.Transaction)
             .WithOne(t => t.Review)
             .HasForeignKey<Review>(x => x.TransactionId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Reviewer)
             .WithMany(u => u.GivenReviews)
             .HasForeignKey(x => x.ReviewerId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Reviewee)
             .WithMany(u => u.ReceivedReviews)
             .HasForeignKey(x => x.RevieweeId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // UserSavedListing (many-to-many junction)
        builder.Entity<UserSavedListing>(e =>
        {
            e.HasKey(x => new { x.UserId, x.ListingId });

            e.HasOne(x => x.User)
             .WithMany(u => u.SavedListings)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Listing)
             .WithMany(l => l.SavedByUsers)
             .HasForeignKey(x => x.ListingId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // FlaggedContent 
        builder.Entity<FlaggedContent>(e =>
        {
            e.HasIndex(x => x.Status);

            e.HasOne(x => x.ReportedBy)
             .WithMany()
             .HasForeignKey(x => x.ReportedByUserId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Listing)
             .WithMany()
             .HasForeignKey(x => x.ListingId)
             .IsRequired(false)
             .OnDelete(DeleteBehavior.SetNull);

            e.HasOne(x => x.FlaggedUser)
             .WithMany()
             .HasForeignKey(x => x.FlaggedUserId)
             .IsRequired(false)
             .OnDelete(DeleteBehavior.SetNull);
        });

        // Transaction: SafeExchangeZone FK
        builder.Entity<Transaction>(e =>
        {
            e.HasOne(x => x.SafeExchangeZone)
             .WithMany()
             .HasForeignKey(x => x.SafeExchangeZoneId)
             .IsRequired(false)
             .OnDelete(DeleteBehavior.SetNull);
        });

        // UserEndorsementBadge
        builder.Entity<UserEndorsementBadge>(e =>
        {
            e.HasOne(x => x.User)
             .WithMany(u => u.Badges)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
