namespace SomaShare.Models;

public enum BookCondition
{
    New,
    LikeNew,
    Good,
    Fair,
    Poor
}

public enum ListingStatus
{
    Available,
    Sold,
    Withdrawn
}

public enum WantedAdStatus
{
    Open,
    Fulfilled,
    Closed
}

public enum OfferStatus
{
    Pending,
    Accepted,
    Rejected,
    Withdrawn,
    Countered
}

public enum TransactionStatus
{
    Pending,
    Completed,
    Cancelled,
    Disputed
}

public enum PaymentMethod
{
    CashOnMeetup,
    BankTransfer,
    EFT
}

public enum UserRole
{
    Buyer,
    Seller,
    Admin
}

public enum FlagType
{
    Listing,
    User
}

public enum FlagStatus
{
    Pending,
    Reviewed,
    Dismissed,
    ActionTaken
}

public enum EndorsementBadge
{
    TrustedSeller,
    CommunityContributor,
    FoundingMember,
    TopRated
}
