using LibraryMVC.Models;

namespace LibraryMVC.Repositories;

public interface IReaderRepository
{
    List<Reader> GetAll(bool onlyActive = false);
    Reader? GetById(int id);
    Reader? GetByIdWithBorrowRecords(int id);
    Reader? GetByCode(string readerCode);
    bool HasBorrowRecords(int readerId);
    string GetNextReaderCode();
    void Add(Reader reader);
    void Update(Reader reader);
    void Delete(int id);
}
