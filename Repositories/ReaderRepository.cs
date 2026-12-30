using LibraryMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryMVC.Repositories;

public class ReaderRepository : IReaderRepository
{
    private readonly AppDbContext _context;

    public ReaderRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Reader> GetAll(bool onlyActive = false)
    {
        var query = _context.Readers.AsNoTracking().AsQueryable();
        if (onlyActive)
        {
            query = query.Where(r => r.IsActive);
        }

        return query.OrderBy(r => r.ReaderCode).ToList();
    }

    public Reader? GetById(int id)
    {
        return _context.Readers.AsNoTracking().FirstOrDefault(r => r.ReaderId == id);
    }

    public Reader? GetByIdWithBorrowRecords(int id)
    {
        return _context.Readers
            .AsNoTracking()
            .Include(r => r.BorrowRecords)
                .ThenInclude(br => br.Book)
            .FirstOrDefault(r => r.ReaderId == id);
    }

    public Reader? GetByCode(string readerCode)
    {
        var normalized = readerCode.Trim().ToUpper();
        return _context.Readers.AsNoTracking()
            .FirstOrDefault(r => r.ReaderCode.ToUpper() == normalized);
    }

    public bool HasBorrowRecords(int readerId)
    {
        return _context.BorrowRecords.Any(br => br.ReaderId == readerId);
    }

    public string GetNextReaderCode()
    {
        var maxId = _context.Readers.Select(r => (int?)r.ReaderId).Max() ?? 0;
        var nextNumber = maxId + 1;
        string candidate;
        do
        {
            candidate = $"DG{nextNumber:D3}";
            nextNumber++;
        } while (_context.Readers.Any(r => r.ReaderCode == candidate));

        return candidate;
    }

    public void Add(Reader reader)
    {
        _context.Readers.Add(reader);
        _context.SaveChanges();
    }

    public void Update(Reader reader)
    {
        _context.Readers.Update(reader);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var reader = _context.Readers.Find(id);
        if (reader == null)
        {
            return;
        }

        _context.Readers.Remove(reader);
        _context.SaveChanges();
    }
}
