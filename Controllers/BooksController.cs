using BookBridge.Data;
using BookBridge.Models.Domain;
using BookBridge.Models.Entities;
using BookBridge.Models.Exceptions;
using BookBridge.Models.ViewModels;
using BookBridge.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookBridge.Controllers;

public class BooksController : Controller
{
    private readonly IBookService _bookService;
    private readonly IBorrowService _borrowService;
    private readonly IReviewService _reviewService;
    private readonly IChatService _chatService;
    private readonly INotificationService _notificationService;
    private readonly IImageService _imageService;
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public BooksController(IBookService bookService, IBorrowService borrowService,
        IReviewService reviewService, IChatService chatService,
        INotificationService notificationService, IImageService imageService,
        ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _bookService = bookService;
        _borrowService = borrowService;
        _reviewService = reviewService;
        _chatService = chatService;
        _notificationService = notificationService;
        _imageService = imageService;
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index(BookListViewModel filters)
    {
        var vm = await _bookService.GetBooksAsync(filters);
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var currentUserId = _userManager.GetUserId(User);
            var vm = await _bookService.GetBookDetailsAsync(id, currentUserId);
            await _bookService.IncrementViewCountAsync(id);
            return View(vm);
        }
        catch (BookNotFoundException)
        {
            // Return HTTP 404 when the requested book does not exist.
            return NotFound();
        }
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var vm = new BookCreateViewModel
        {
            Categories = await _context.Categories.ToListAsync()
        };
        return View(vm);
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookCreateViewModel model)
    {
        // Polymorphic validation based on TransactionType.
        // Donation and Exchange listings clear Price to null instead of returning an error.
        var listing = BookListingFactory.Create(
            model.TransactionType, model.Price, model.DepositAmount, model.BorrowDurationDays);
        foreach (var error in listing.Validate())
            ModelState.AddModelError("", error);
        model.Price = listing.Price;

        // Validate all uploaded photos before saving the book.
        if (model.Images != null && model.Images.Any())
        {
            foreach (var img in model.Images)
            {
                if (!await _imageService.IsValidImageAsync(img))
                {
                    ModelState.AddModelError("", "Only valid image files (.jpg, .jpeg, .png, .gif, .webp) are allowed.");
                    break;
                }
            }
        }

        if (!ModelState.IsValid)
        {
            model.Categories = await _context.Categories.ToListAsync();
            return View(model);
        }

        var userId = _userManager.GetUserId(User)!;
        try
        {
            var book = await _bookService.CreateBookAsync(model, userId);
            TempData["Success"] = "Book listed successfully!";
            return RedirectToAction(nameof(Details), new { id = book.Id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            model.Categories = await _context.Categories.ToListAsync();
            return View(model);
        }
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var book = await _bookService.GetBookByIdAsync(id);
        if (book == null || book.OwnerId != userId) return Forbid();

        var vm = new BookCreateViewModel
        {
            Title = book.Title, Author = book.Author, ISBN = book.ISBN,
            Description = book.Description, Publisher = book.Publisher,
            PublishedYear = book.PublishedYear, Language = book.Language,
            Pages = book.Pages, Condition = book.Condition,
            TransactionType = book.TransactionType, Price = book.Price,
            DepositAmount = book.DepositAmount, BorrowDurationDays = book.BorrowDurationDays,
            City = book.City, CategoryId = book.CategoryId,
            Categories = await _context.Categories.ToListAsync()
        };
        ViewBag.BookId = id;
        return View(vm);
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BookCreateViewModel model)
    {
        // Polymorphic validation based on TransactionType.
        // Donation and Exchange listings clear Price to null instead of returning an error.
        var listing = BookListingFactory.Create(
            model.TransactionType, model.Price, model.DepositAmount, model.BorrowDurationDays);
        foreach (var error in listing.Validate())
            ModelState.AddModelError("", error);
        model.Price = listing.Price;

        // Validate all uploaded photos before updating the book or deleting old images.
        if (model.Images != null && model.Images.Any())
        {
            foreach (var img in model.Images)
            {
                if (!await _imageService.IsValidImageAsync(img))
                {
                    ModelState.AddModelError("", "Only valid image files (.jpg, .jpeg, .png, .gif, .webp) are allowed.");
                    break;
                }
            }
        }

        if (!ModelState.IsValid)
        {
            model.Categories = await _context.Categories.ToListAsync();
            ViewBag.BookId = id;
            return View(model);
        }

        var userId = _userManager.GetUserId(User)!;
        try
        {
            var success = await _bookService.UpdateBookAsync(id, model, userId);
            if (!success) return Forbid();

            TempData["Success"] = "Book updated successfully!";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            model.Categories = await _context.Categories.ToListAsync();
            ViewBag.BookId = id;
            return View(model);
        }
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        await _bookService.DeleteBookAsync(id, userId);
        TempData["Success"] = "Book removed successfully.";
        return RedirectToAction("MyBooks", "Dashboard");
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> BorrowRequest(BorrowRequestViewModel model)
    {
        var userId = _userManager.GetUserId(User)!;
        var success = await _borrowService.CreateBorrowRequestAsync(model, userId);
        if (success)
            TempData["Success"] = "Borrow request sent! Waiting for owner approval.";
        else
            TempData["Error"] = "Could not send borrow request. Book may be unavailable.";
        return RedirectToAction(nameof(Details), new { id = model.BookId });
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveBorrow(int requestId)
    {
        var userId = _userManager.GetUserId(User)!;
        var success = await _borrowService.ApproveBorrowRequestAsync(requestId, userId);
        if (success)
            TempData["Success"] = "Borrow request approved!";
        else
            TempData["Error"] = "Could not approve request. It must be Pending and the book must be Available.";
        return RedirectToAction("Requests", "Dashboard");
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectBorrow(int requestId, string reason)
    {
        var userId = _userManager.GetUserId(User)!;
        var success = await _borrowService.RejectBorrowRequestAsync(requestId, userId, reason);
        if (success)
            TempData["Success"] = "Request rejected.";
        else
            TempData["Error"] = "Could not reject request. Only Pending requests can be rejected.";
        return RedirectToAction("Requests", "Dashboard");
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ReturnBook(int requestId)
    {
        var userId = _userManager.GetUserId(User)!;
        await _borrowService.ReturnBookAsync(requestId, userId);
        TempData["Success"] = "Book marked as returned!";
        return RedirectToAction("BorrowedBooks", "Dashboard");
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitReview(CreateReviewViewModel model)
    {
        // Guard against missing/invalid star rating so the Review constructor never throws.
        if (!ModelState.IsValid || model.Rating < 1 || model.Rating > 5)
        {
            TempData["Error"] = "Please select a star rating between 1 and 5.";
            return model.BookId.HasValue
                ? RedirectToAction(nameof(Details), new { id = model.BookId.Value })
                : RedirectToAction(nameof(Index));
        }

        var userId = _userManager.GetUserId(User)!;
        await _reviewService.CreateReviewAsync(model, userId);
        TempData["Success"] = "Review submitted successfully!";
        return RedirectToAction(nameof(Details), new { id = model.BookId });
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> StartChat(string sellerId, int bookId)
    {
        var userId = _userManager.GetUserId(User)!;
        if (userId == sellerId) return BadRequest();
        var conv = await _chatService.GetOrCreateConversationAsync(userId, sellerId, bookId);
        return RedirectToAction("Index", "Chat", new { conversationId = conv.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Search(string q)
    {
        var filters = new BookListViewModel { SearchQuery = q };
        var vm = await _bookService.GetBooksAsync(filters);
        return View("Index", vm);
    }
}
