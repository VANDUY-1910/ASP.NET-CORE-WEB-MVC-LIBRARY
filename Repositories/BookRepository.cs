using LibraryMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryMVC.Repositories;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _context;

    public BookRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Book> GetAll(bool onlyAvailable = false)
    {
        var query = _context.Books.AsNoTracking().AsQueryable();
        if (onlyAvailable)
        {
            query = query.Where(b => b.AvailableCopies > 0);
        }

        return query.OrderBy(b => b.BookCode).ToList();
    }

    public Book? GetById(int id)
    {
        return _context.Books.AsNoTracking().FirstOrDefault(b => b.BookId == id);
    }

    public Book? GetByIdWithBorrowRecords(int id)
    {
        return _context.Books
            .AsNoTracking()
            .Include(b => b.BorrowRecords)
                .ThenInclude(br => br.Reader)
            .FirstOrDefault(b => b.BookId == id);
    }

    public Book? GetByCode(string bookCode)
    {
        var normalized = bookCode.Trim().ToUpper();
        return _context.Books.AsNoTracking()
            .FirstOrDefault(b => b.BookCode.ToUpper() == normalized);
    }

    public bool HasBorrowRecords(int bookId)
    {
        return _context.BorrowRecords.Any(br => br.BookId == bookId);
    }

    public int GetActiveBorrowedQuantity(int bookId)
    {
        return _context.BorrowRecords
            .Where(br => br.BookId == bookId &&
                         (br.Status == BorrowStatus.Borrowing || br.Status == BorrowStatus.Overdue))
            .Sum(br => (int?)br.Quantity) ?? 0;
    }

    public string GetNextBookCode()
    {
        var maxId = _context.Books.Select(b => (int?)b.BookId).Max() ?? 0;
        var nextNumber = maxId + 1;
        string candidate;
        do
        {
            candidate = $"S{nextNumber:D3}";
            nextNumber++;
        } while (_context.Books.Any(b => b.BookCode == candidate));

        return candidate;
    }

    public void Add(Book book)
    {
        _context.Books.Add(book);
        _context.SaveChanges();
    }

    public void Update(Book book)
    {
        _context.Books.Update(book);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var book = _context.Books.Find(id);
        if (book == null)
        {
            return;
        }

        _context.Books.Remove(book);
        _context.SaveChanges();
    }
}
