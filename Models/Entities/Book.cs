namespace BookBridge.Models.Entities;

public enum BookCondition { New, LikeNew, Good, Fair, Poor }
public enum TransactionType { Sell, Donate, Borrow, Exchange }
public enum BookStatus { Available, Borrowed, Sold, Donated, Exchanged, Pending }

public class Book
{
    // ENCAPSULATION: Private backing fields protect Price and DepositAmount from invalid negative values.
    private decimal? _price;
    private decimal? _depositAmount;

    // Parameterless constructor required by Entity Framework Core and object-initializer syntax.
    public Book() { }

    // Parameterized constructor for creating a Book with its essential fields.
    public Book(string title, string author, BookCondition condition,
        TransactionType transactionType, int categoryId, string ownerId,
        decimal? price = null, decimal? depositAmount = null, int? borrowDurationDays = null)
    {
        Title = title;
        Author = author;
        Condition = condition;
        TransactionType = transactionType;
        CategoryId = categoryId;
        OwnerId = ownerId;
        Price = price;
        DepositAmount = depositAmount;
        BorrowDurationDays = borrowDurationDays;
    }

    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? ISBN { get; set; }
    public string? Description { get; set; }
    public string? Publisher { get; set; }
    public int? PublishedYear { get; set; }
    public string Language { get; set; } = "English";
    public int? Pages { get; set; }
    public BookCondition Condition { get; set; }
    public TransactionType TransactionType { get; set; }
    public BookStatus Status { get; set; } = BookStatus.Available;

    // Validated property: price cannot be negative.
    public decimal? Price
    {
        get => _price;
        set
        {
            if (value.HasValue && value.Value < 0)
                throw new ArgumentOutOfRangeException(nameof(Price), "Price cannot be negative.");
            _price = value;
        }
    }

    // Validated property: deposit amount cannot be negative.
    public decimal? DepositAmount
    {
        get => _depositAmount;
        set
        {
            if (value.HasValue && value.Value < 0)
                throw new ArgumentOutOfRangeException(nameof(DepositAmount), "Deposit amount cannot be negative.");
            _depositAmount = value;
        }
    }

    public int? BorrowDurationDays { get; set; }
    public string? Location { get; set; }
    public string? City { get; set; }
    public bool IsFeatured { get; set; } = false;
    public int ViewCount { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // FK
    public string OwnerId { get; set; } = string.Empty;
    public int CategoryId { get; set; }

    // Navigation
    public ApplicationUser Owner { get; set; } = null!;
    public Category Category { get; set; } = null!;

    // COMPOSITION: Book owns its BookImages collection (cascade delete).
    // A BookImage cannot meaningfully exist without its parent Book; deleting the Book removes its images.
    public ICollection<BookImage> Images { get; set; } = new List<BookImage>();

    public ICollection<BorrowRequest> BorrowRequests { get; set; } = new List<BorrowRequest>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

public class BookImage
{
    public int Id { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public bool IsPrimary { get; set; } = false;
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public int BookCount { get; set; } = 0;
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
