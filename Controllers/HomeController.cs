using BookBridge.Data;
using BookBridge.Models.Entities;
using BookBridge.Models.ViewModels;
using BookBridge.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookBridge.Controllers;

public class HomeController : Controller
{
    private readonly IBookService _bookService;
    private readonly ApplicationDbContext _context;

    public HomeController(IBookService bookService, ApplicationDbContext context)
    {
        _bookService = bookService;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new HomeViewModel
        {
            FeaturedBooks = await _bookService.GetFeaturedBooksAsync(6),
            RecentBooks = await _bookService.GetRecentBooksAsync(8),
            TrendingBooks = await _bookService.GetTrendingBooksAsync(8),
            Categories = await _context.Categories.ToListAsync(),
            TotalBooks = await _context.Books.CountAsync(),
            TotalUsers = await _context.Users.CountAsync(),
            TotalTransactions = await _context.Transactions.CountAsync(),
            BooksAvailableForFree = await _context.Books.CountAsync(b =>
                (b.TransactionType == TransactionType.Donate || b.TransactionType == TransactionType.Borrow)
                && b.Status == BookStatus.Available)
        };
        return View(vm);
    }

    public IActionResult About() => View();
    public IActionResult Contact() => View();
    public IActionResult FAQ() => View();
    public IActionResult Privacy() => View();

    [HttpPost]
    public IActionResult Contact(string name, string email, string message)
    {
        TempData["Success"] = "Message sent successfully! We'll get back to you soon.";
        return RedirectToAction(nameof(Contact));
    }
}
