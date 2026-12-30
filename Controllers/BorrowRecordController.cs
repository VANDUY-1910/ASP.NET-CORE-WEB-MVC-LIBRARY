using LibraryMVC.Models;
using LibraryMVC.Models.ViewModels;
using LibraryMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMVC.Controllers;

public class BorrowRecordController : Controller
{
    private readonly IBorrowRecordService _borrowRecordService;
    private readonly IBookService _bookService;
    private readonly IReaderService _readerService;

    public BorrowRecordController(
        IBorrowRecordService borrowRecordService,
        IBookService bookService,
        IReaderService readerService)
    {
        _borrowRecordService = borrowRecordService;
        _bookService = bookService;
        _readerService = readerService;
    }

    public IActionResult Index(string? search, int? readerId, int? bookId, BorrowStatus? status)
    {
        var model = _borrowRecordService.GetFilteredBorrowRecords(search, readerId, bookId, status);
        return View(model);
    }

    public IActionResult Details(int id)
    {
        var record = _borrowRecordService.GetBorrowRecordById(id);
        if (record == null)
        {
            return NotFound();
        }

        return View(record);
    }

    public IActionResult Create(int? readerId, int? bookId)
    {
        var record = new BorrowRecord
        {
            ReaderId = readerId ?? 0,
            BookId = bookId ?? 0,
            BorrowDate = DateTime.Today,
            DueDate = DateTime.Today.AddDays(14),
            Quantity = 1,
            Status = BorrowStatus.Borrowing
        };

        var formModel = BuildFormViewModel(record, includeLockedReaderId: null);
        return View("Form", formModel);
    }

    public IActionResult Edit(int id)
    {
        var record = _borrowRecordService.GetBorrowRecordById(id);
        if (record == null)
        {
            return NotFound();
        }

        var formModel = BuildFormViewModel(record, includeLockedReaderId: record.ReaderId);
        return View("Form", formModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SaveBorrowRecord([Bind(Prefix = "BorrowRecord")] BorrowRecord borrowRecord)
    {
        if (!ModelState.IsValid)
        {
            var invalidModel = BuildFormViewModel(
                borrowRecord,
                includeLockedReaderId: borrowRecord.BorrowRecordId > 0 ? borrowRecord.ReaderId : null);
            return View("Form", invalidModel);
        }

        var result = borrowRecord.BorrowRecordId == 0
            ? _borrowRecordService.CreateBorrowRecord(borrowRecord)
            : _borrowRecordService.UpdateBorrowRecord(borrowRecord);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Không thể lưu phiếu mượn.");
            var failedModel = BuildFormViewModel(
                borrowRecord,
                includeLockedReaderId: borrowRecord.BorrowRecordId > 0 ? borrowRecord.ReaderId : null);
            return View("Form", failedModel);
        }

        TempData["SuccessMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ReturnBook(int id, string? returnUrl)
    {
        var result = _borrowRecordService.ReturnBook(id);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cancel(int id, string? returnUrl)
    {
        var result = _borrowRecordService.CancelBorrowRecord(id);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult MarkOverdue(int id, string? returnUrl)
    {
        var result = _borrowRecordService.MarkOverdue(id);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var result = _borrowRecordService.DeleteBorrowRecord(id);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    private BorrowFormViewModel BuildFormViewModel(BorrowRecord borrowRecord, int? includeLockedReaderId)
    {
        var readers = _readerService.GetAllReaders(isActive: true);
        if (includeLockedReaderId.HasValue && readers.All(r => r.ReaderId != includeLockedReaderId.Value))
        {
            var currentReader = _readerService.GetReaderById(includeLockedReaderId.Value);
            if (currentReader != null)
            {
                readers.Add(currentReader);
            }
        }

        var books = _bookService.GetAllBooks();

        return new BorrowFormViewModel
        {
            BorrowRecord = borrowRecord,
            Readers = readers,
            Books = books
        };
    }
}
