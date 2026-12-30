using LibraryMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryMVC.Repositories;

public class BorrowRecordRepository : IBorrowRecordRepository
{
    private readonly AppDbContext _context;

    public BorrowRecordRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<BorrowRecord> GetAll(
        string? searchKeyword = null,
        int? readerId = null,
        int? bookId = null,
        BorrowStatus? status = null)
    {
        var query = _context.BorrowRecords
            .AsNoTracking()
            .Include(br => br.Reader)
            .Include(br => br.Book)
            .AsQueryable();

        if (readerId.HasValue)
        {
            query = query.Where(br => br.ReaderId == readerId.Value);
        }

        if (bookId.HasValue)
        {
            query = query.Where(br => br.BookId == bookId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(br => br.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchKeyword))
        {
            var keyword = searchKeyword.Trim().ToLower();
            query = query.Where(br =>
                br.BorrowCode.ToLower().Contains(keyword) ||
                (br.Reader != null && (br.Reader.FullName.ToLower().Contains(keyword) || br.Reader.ReaderCode.ToLower().Contains(keyword))) ||
                (br.Book != null && (br.Book.Title.ToLower().Contains(keyword) || br.Book.BookCode.ToLower().Contains(keyword))));
        }

        return query
            .OrderByDescending(br => br.BorrowDate)
            .ThenByDescending(br => br.BorrowRecordId)
            .ToList();
    }

    public BorrowRecord? GetById(int id)
    {
        return _context.BorrowRecords
            .AsNoTracking()
            .Include(br => br.Reader)
            .Include(br => br.Book)
            .FirstOrDefault(br => br.BorrowRecordId == id);
    }

    public bool HasActiveBorrowForBook(int readerId, int bookId, int? excludeBorrowRecordId = null)
    {
        return _context.BorrowRecords.Any(br =>
            br.ReaderId == readerId &&
            br.BookId == bookId &&
            (br.Status == BorrowStatus.Borrowing || br.Status == BorrowStatus.Overdue) &&
            (!excludeBorrowRecordId.HasValue || br.BorrowRecordId != excludeBorrowRecordId.Value));
    }

    public string GetNextBorrowCode()
    {
        var maxId = _context.BorrowRecords.Select(br => (int?)br.BorrowRecordId).Max() ?? 0;
        var nextNumber = maxId + 1;
        string candidate;
        do
        {
            candidate = $"PM{nextNumber:D4}";
            nextNumber++;
        } while (_context.BorrowRecords.Any(br => br.BorrowCode == candidate));

        return candidate;
    }

    public void AddWithStockUpdate(BorrowRecord record, int stockDelta)
    {
        using var transaction = _context.Database.BeginTransaction();

        _context.BorrowRecords.Add(record);

        if (stockDelta != 0)
        {
            var book = _context.Books.Find(record.BookId);
            if (book != null)
            {
                book.AvailableCopies = Math.Clamp(book.AvailableCopies + stockDelta, 0, book.TotalCopies);
            }
        }

        _context.SaveChanges();
        transaction.Commit();
    }

    public void UpdateWithStockAdjustments(BorrowRecord updatedRecord, Dictionary<int, int> bookStockDeltas)
    {
        using var transaction = _context.Database.BeginTransaction();

        var existing = _context.BorrowRecords.Find(updatedRecord.BorrowRecordId);
        if (existing == null)
        {
            return;
        }

        existing.ReaderId = updatedRecord.ReaderId;
        existing.BookId = updatedRecord.BookId;
        existing.BorrowDate = updatedRecord.BorrowDate;
        existing.DueDate = updatedRecord.DueDate;
        existing.ReturnDate = updatedRecord.ReturnDate;
        existing.Quantity = updatedRecord.Quantity;
        existing.Status = updatedRecord.Status;
        existing.Note = updatedRecord.Note;

        foreach (var (bookId, delta) in bookStockDeltas)
        {
            if (delta == 0)
            {
                continue;
            }

            var book = _context.Books.Find(bookId);
            if (book != null)
            {
                book.AvailableCopies = Math.Clamp(book.AvailableCopies + delta, 0, book.TotalCopies);
            }
        }

        _context.SaveChanges();
        transaction.Commit();
    }

    public void DeleteWithStockRestore(int id, int restoreQuantity)
    {
        using var transaction = _context.Database.BeginTransaction();

        var record = _context.BorrowRecords.Find(id);
        if (record == null)
        {
            return;
        }

        if (restoreQuantity > 0)
        {
            var book = _context.Books.Find(record.BookId);
            if (book != null)
            {
                book.AvailableCopies = Math.Min(book.TotalCopies, book.AvailableCopies + restoreQuantity);
            }
        }

        _context.BorrowRecords.Remove(record);
        _context.SaveChanges();
        transaction.Commit();
    }
}
