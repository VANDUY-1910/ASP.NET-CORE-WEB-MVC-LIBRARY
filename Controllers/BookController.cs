using LibraryMVC.Models;
using LibraryMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMVC.Controllers;

public class BookController : Controller
{
    private readonly IBookService _bookService;

    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }

    public IActionResult Index(string? search, string? category, bool onlyAvailable = false)
    {
        var books = _bookService.GetAllBooks(search, category, onlyAvailable);
        ViewBag.Search = search;
        ViewBag.Category = category;
        ViewBag.OnlyAvailable = onlyAvailable;
        ViewBag.Categories = _bookService.GetAllCategories();
        return View(books);
    }

    public IActionResult Details(int id)
    {
        var model = _bookService.GetBookDetails(id);
        if (model == null)
        {
            return NotFound();
        }

        return View(model);
    }

    public IActionResult Create()
    {
        var book = new Book
        {
            BookCode = _bookService.GenerateNextBookCode(),
            PublishedYear = 2024,
            TotalCopies = 5,
            AvailableCopies = 5
        };
        ViewBag.Categories = _bookService.GetAllCategories();
        return View("Form", book);
    }

    public IActionResult Edit(int id)
    {
        var book = _bookService.GetBookById(id);
        if (book == null)
        {
            return NotFound();
        }

        ViewBag.Categories = _bookService.GetAllCategories();
        ViewBag.BorrowedCopies = _bookService.GetActiveBorrowedQuantity(id);
        return View("Form", book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SaveBook(Book book)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = _bookService.GetAllCategories();
            if (book.BookId > 0)
            {
                ViewBag.BorrowedCopies = _bookService.GetActiveBorrowedQuantity(book.BookId);
            }
            return View("Form", book);
        }

        var result = book.BookId == 0
            ? _bookService.CreateBook(book)
            : _bookService.UpdateBook(book);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Không thể lưu thông tin sách.");
            ViewBag.Categories = _bookService.GetAllCategories();
            if (book.BookId > 0)
            {
                ViewBag.BorrowedCopies = _bookService.GetActiveBorrowedQuantity(book.BookId);
            }
            return View("Form", book);
        }

        TempData["SuccessMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var result = _bookService.DeleteBook(id);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
