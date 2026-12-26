namespace BookBridge.Models.Exceptions;

/// <summary>
/// Custom exception thrown when a requested book cannot be found in the database.
/// Caught in BooksController to return an HTTP 404 (Not Found) response.
/// </summary>
public class BookNotFoundException : Exception
{
    public int BookId { get; }

    public BookNotFoundException(int bookId)
        : base($"Book with ID {bookId} was not found.")
    {
        BookId = bookId;
    }

    public BookNotFoundException(string message) : base(message)
    {
    }
}
