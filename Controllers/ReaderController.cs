using LibraryMVC.Models;
using LibraryMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMVC.Controllers;

public class ReaderController : Controller
{
    private readonly IReaderService _readerService;

    public ReaderController(IReaderService readerService)
    {
        _readerService = readerService;
    }

    public IActionResult Index(string? search, bool? isActive)
    {
        var readers = _readerService.GetAllReaders(search, isActive);
        ViewBag.Search = search;
        ViewBag.IsActive = isActive;
        return View(readers);
    }

    public IActionResult Details(int id)
    {
        var model = _readerService.GetReaderDetails(id);
        if (model == null)
        {
            return NotFound();
        }

        return View(model);
    }

    public IActionResult Create()
    {
        var reader = new Reader
        {
            ReaderCode = _readerService.GenerateNextReaderCode(),
            JoinDate = DateTime.Today,
            IsActive = true
        };
        return View("Form", reader);
    }

    public IActionResult Edit(int id)
    {
        var reader = _readerService.GetReaderById(id);
        if (reader == null)
        {
            return NotFound();
        }

        return View("Form", reader);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SaveReader(Reader reader)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", reader);
        }

        var result = reader.ReaderId == 0
            ? _readerService.CreateReader(reader)
            : _readerService.UpdateReader(reader);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Không thể lưu hồ sơ độc giả.");
            return View("Form", reader);
        }

        TempData["SuccessMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleStatus(int id, string? returnUrl)
    {
        var result = _readerService.ToggleReaderStatus(id);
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
        var result = _readerService.DeleteReader(id);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
