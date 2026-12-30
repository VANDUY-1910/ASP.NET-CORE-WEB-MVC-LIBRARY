using System.Diagnostics;
using LibraryMVC.Models;
using LibraryMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMVC.Controllers;

public class HomeController : Controller
{
    private readonly IBorrowRecordService _borrowRecordService;

    public HomeController(IBorrowRecordService borrowRecordService)
    {
        _borrowRecordService = borrowRecordService;
    }

    public IActionResult Index()
    {
        var dashboard = _borrowRecordService.GetDashboardData();
        return View(dashboard);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
