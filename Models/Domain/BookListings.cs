using System.ComponentModel.DataAnnotations.Schema;
using BookBridge.Models.Entities;

namespace BookBridge.Models.Domain;

/// <summary>
/// ABSTRACTION: Base abstract class representing a book listing rule/behavior.
/// Marked [NotMapped] so Entity Framework Core does NOT create a table for it.
/// Subclasses override the abstract methods to provide type-specific behavior (POLYMORPHISM).
/// </summary>
[NotMapped]
public abstract class BookListing
{
    public decimal? Price { get; set; }
    public decimal? DepositAmount { get; set; }
    public int? BorrowDurationDays { get; set; }

    // Parameterless constructor
    protected BookListing() { }

    // Parameterized constructor used when creating a listing from a Book or ViewModel
    protected BookListing(decimal? price, decimal? depositAmount, int? borrowDurationDays)
    {
        Price = price;
        DepositAmount = depositAmount;
        BorrowDurationDays = borrowDurationDays;
    }

    /// <summary>
    /// Validates fields for this listing type.
    /// Returns a list of error messages (empty list means valid).
    /// Also normalizes irrelevant fields (e.g. clears Price for Donation/Exchange).
    /// </summary>
    public abstract List<string> Validate();

    /// <summary>
    /// Returns the display label describing the price/terms of this listing.
    /// </summary>
    public abstract string GetPriceLabel();

    /// <summary>
    /// Returns the primary action button text for this listing on the Details page.
    /// </summary>
    public abstract string GetActionText();

    /// <summary>
    /// Returns the badge label shown at the top of the Details page.
    /// Virtual so subclasses can customize it while sharing a sensible default.
    /// </summary>
    public virtual string GetBadgeText() => "Available";
}

/// <summary>
/// INHERITANCE & POLYMORPHISM: Listing for books offered for sale.
/// Requires a price greater than 0.
/// </summary>
[NotMapped]
public class SaleListing : BookListing
{
    public SaleListing() { }

    public SaleListing(decimal? price, decimal? depositAmount = null, int? borrowDurationDays = null)
        : base(price, depositAmount, borrowDurationDays) { }

    public override List<string> Validate()
    {
        var errors = new List<string>();
        if (!Price.HasValue || Price.Value <= 0)
            errors.Add("Sale listings must have a price greater than 0.");
        return errors;
    }

    public override string GetPriceLabel() =>
        Price.HasValue ? $"Rs. {Price.Value:N0}" : "Price not set";

    public override string GetActionText() => "Chat to Buy";

    public override string GetBadgeText() => "For Sale";
}

/// <summary>
/// INHERITANCE & POLYMORPHISM: Listing for books available to borrow.
/// Requires a borrow duration greater than 0 days.
/// </summary>
[NotMapped]
public class BorrowListing : BookListing
{
    public BorrowListing() { }

    public BorrowListing(decimal? price, decimal? depositAmount, int? borrowDurationDays)
        : base(price, depositAmount, borrowDurationDays) { }

    public override List<string> Validate()
    {
        var errors = new List<string>();
        if (!BorrowDurationDays.HasValue || BorrowDurationDays.Value <= 0)
            errors.Add("Borrow listings must have a borrow duration greater than 0 days.");
        if (DepositAmount.HasValue && DepositAmount.Value < 0)
            errors.Add("Security deposit cannot be negative.");
        return errors;
    }

    public override string GetPriceLabel() =>
        BorrowDurationDays.HasValue ? $"{BorrowDurationDays.Value} Days" : "Duration not set";

    public override string GetActionText() => "Request to Borrow";

    public override string GetBadgeText() => "Available to Borrow";
}

/// <summary>
/// INHERITANCE & POLYMORPHISM: Listing for books donated for free.
/// Needs no price; if a price is submitted, it is cleared (set to null) instead of showing an error.
/// </summary>
[NotMapped]
public class DonationListing : BookListing
{
    public DonationListing() { }

    public DonationListing(decimal? price = null, decimal? depositAmount = null, int? borrowDurationDays = null)
        : base(null, depositAmount, borrowDurationDays) { }

    public override List<string> Validate()
    {
        // Donation listings are free: clear any submitted price and save normally.
        Price = null;
        return new List<string>();
    }

    public override string GetPriceLabel() => "Absolutely Free";

    public override string GetActionText() => "Request This Book";

    public override string GetBadgeText() => "Free Donation";
}

/// <summary>
/// INHERITANCE & POLYMORPHISM: Listing for books offered for exchange/swap.
/// Needs no price; if a price is submitted, it is cleared (set to null) instead of showing an error.
/// </summary>
[NotMapped]
public class ExchangeListing : BookListing
{
    public ExchangeListing() { }

    public ExchangeListing(decimal? price = null, decimal? depositAmount = null, int? borrowDurationDays = null)
        : base(null, depositAmount, borrowDurationDays) { }

    public override List<string> Validate()
    {
        // Exchange listings are book swaps: clear any submitted price and save normally.
        Price = null;
        return new List<string>();
    }

    public override string GetPriceLabel() => "Book Exchange";

    public override string GetActionText() => "Chat to Exchange";

    public override string GetBadgeText() => "Exchange";
}

/// <summary>
/// FACTORY PATTERN: Creates the right BookListing subclass based on TransactionType.
/// </summary>
public static class BookListingFactory
{
    public static BookListing Create(
        TransactionType transactionType,
        decimal? price = null,
        decimal? depositAmount = null,
        int? borrowDurationDays = null)
    {
        return transactionType switch
        {
            TransactionType.Sell => new SaleListing(price, depositAmount, borrowDurationDays),
            TransactionType.Borrow => new BorrowListing(price, depositAmount, borrowDurationDays),
            TransactionType.Donate => new DonationListing(price, depositAmount, borrowDurationDays),
            TransactionType.Exchange => new ExchangeListing(price, depositAmount, borrowDurationDays),
            _ => throw new ArgumentOutOfRangeException(nameof(transactionType), $"Unsupported transaction type: {transactionType}")
        };
    }

    public static BookListing Create(Book book) =>
        Create(book.TransactionType, book.Price, book.DepositAmount, book.BorrowDurationDays);
}
