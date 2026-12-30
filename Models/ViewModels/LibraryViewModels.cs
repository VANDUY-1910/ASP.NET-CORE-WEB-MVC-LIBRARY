namespace LibraryMVC.Models.ViewModels;

public record ServiceResult(bool Success, string? Message = null)
{
    public static ServiceResult Ok(string? message = null) => new(true, message);
    public static ServiceResult Fail(string message) => new(false, message);
}

public class TopBorrowedBookItem
{
    public int BookId { get; set; }
    public string BookCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int BorrowCount { get; set; }
    public int TotalBorrowedQuantity { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
}

public class DashboardViewModel
{
    public int TotalBooks { get; set; }
    public int TotalCopies { get; set; }
    public int TotalAvailableCopies { get; set; }
    public int TotalReaders { get; set; }
    public int ActiveReaders { get; set; }
    public int BorrowingCount { get; set; }
    public int OverdueCount { get; set; }
    public int ReturnedCount { get; set; }
    public List<BorrowRecord> ActiveBorrowRecords { get; set; } = new();
    public List<TopBorrowedBookItem> TopBorrowedBooks { get; set; } = new();
}

public class BorrowListViewModel
{
    public string? SearchKeyword { get; set; }
    public int? FilterReaderId { get; set; }
    public int? FilterBookId { get; set; }
    public BorrowStatus? FilterStatus { get; set; }
    public List<BorrowRecord> BorrowRecords { get; set; } = new();
    public List<Reader> Readers { get; set; } = new();
    public List<Book> Books { get; set; } = new();
}

public class BorrowFormViewModel
{
    public BorrowRecord BorrowRecord { get; set; } = new();
    public List<Reader> Readers { get; set; } = new();
    public List<Book> Books { get; set; } = new();
}

public class BookDetailsViewModel
{
    public Book Book { get; set; } = new();
    public int CurrentlyBorrowedCopies { get; set; }
    public List<BorrowRecord> BorrowRecords { get; set; } = new();
}

public class ReaderDetailsViewModel
{
    public Reader Reader { get; set; } = new();
    public int ActiveBorrowCount { get; set; }
    public int OverdueBorrowCount { get; set; }
    public int ReturnedBorrowCount { get; set; }
    public List<BorrowRecord> BorrowRecords { get; set; } = new();
}
