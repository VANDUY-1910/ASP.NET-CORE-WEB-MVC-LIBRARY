using LibraryMVC.Models;
using LibraryMVC.Models.ViewModels;
using LibraryMVC.Repositories;

namespace LibraryMVC.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public List<Book> GetAllBooks(string? search = null, string? category = null, bool onlyAvailable = false)
    {
        var books = _bookRepository.GetAll(onlyAvailable);

        if (!string.IsNullOrWhiteSpace(category))
        {
            var cat = category.Trim();
            books = books.Where(b => b.Category.Equals(cat, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            books = books.Where(b =>
                b.BookCode.ToLower().Contains(keyword) ||
                b.Title.ToLower().Contains(keyword) ||
                b.Author.ToLower().Contains(keyword)).ToList();
        }

        return books;
    }

    public List<string> GetAllCategories()
    {
        return _bookRepository.GetAll()
            .Select(b => b.Category)
            .Concat(LibraryConstants.Categories)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToList();
    }

    public Book? GetBookById(int id)
    {
        return _bookRepository.GetById(id);
    }

    public BookDetailsViewModel? GetBookDetails(int id)
    {
        var book = _bookRepository.GetByIdWithBorrowRecords(id);
        if (book == null)
        {
            return null;
        }

        var records = book.BorrowRecords
            .OrderByDescending(br => br.BorrowDate)
            .ThenByDescending(br => br.BorrowRecordId)
            .ToList();

        var borrowedCopies = records
            .Where(br => br.Status is BorrowStatus.Borrowing or BorrowStatus.Overdue)
            .Sum(br => br.Quantity);

        return new BookDetailsViewModel
        {
            Book = book,
            CurrentlyBorrowedCopies = borrowedCopies,
            BorrowRecords = records
        };
    }

    public int GetActiveBorrowedQuantity(int bookId)
    {
        return _bookRepository.GetActiveBorrowedQuantity(bookId);
    }

    public string GenerateNextBookCode()
    {
        return _bookRepository.GetNextBookCode();
    }

    public ServiceResult CreateBook(Book book)
    {
        NormalizeBook(book);

        if (book.AvailableCopies > book.TotalCopies)
        {
            return ServiceResult.Fail("Số cuốn hiện còn trong kho không được lớn hơn tổng số cuốn.");
        }

        if (_bookRepository.GetByCode(book.BookCode) != null)
        {
            return ServiceResult.Fail($"Mã sách '{book.BookCode}' đã tồn tại trong hệ thống.");
        }

        _bookRepository.Add(book);
        return ServiceResult.Ok($"Đã thêm sách '{book.Title}' ({book.BookCode}) thành công.");
    }

    public ServiceResult UpdateBook(Book book)
    {
        var existing = _bookRepository.GetById(book.BookId);
        if (existing == null)
        {
            return ServiceResult.Fail("Không tìm thấy sách cần cập nhật.");
        }

        NormalizeBook(book);

        var sameCode = _bookRepository.GetByCode(book.BookCode);
        if (sameCode != null && sameCode.BookId != book.BookId)
        {
            return ServiceResult.Fail($"Mã sách '{book.BookCode}' đã thuộc về một đầu sách khác.");
        }

        var activeBorrowed = _bookRepository.GetActiveBorrowedQuantity(book.BookId);
        if (book.TotalCopies < activeBorrowed)
        {
            return ServiceResult.Fail(
                $"Tổng số cuốn ({book.TotalCopies}) không được nhỏ hơn số lượng đang cho mượn ({activeBorrowed} cuốn).");
        }

        // Đồng bộ lại số cuốn còn trong kho dựa trên tổng số cuốn mới và số lượng đang được mượn
        book.AvailableCopies = book.TotalCopies - activeBorrowed;

        _bookRepository.Update(book);
        return ServiceResult.Ok($"Đã cập nhật thông tin sách '{book.Title}' thành công.");
    }

    public ServiceResult DeleteBook(int id)
    {
        var book = _bookRepository.GetById(id);
        if (book == null)
        {
            return ServiceResult.Fail("Không tìm thấy sách.");
        }

        if (_bookRepository.HasBorrowRecords(id))
        {
            return ServiceResult.Fail($"Không thể xóa sách '{book.Title}' vì đã có phiếu mượn liên kết.");
        }

        _bookRepository.Delete(id);
        return ServiceResult.Ok($"Đã xóa sách '{book.Title}' ({book.BookCode}).");
    }

    private static void NormalizeBook(Book book)
    {
        book.BookCode = book.BookCode.Trim().ToUpper();
        book.Title = book.Title.Trim();
        book.Author = book.Author.Trim();
        book.Category = book.Category.Trim();
    }
}
