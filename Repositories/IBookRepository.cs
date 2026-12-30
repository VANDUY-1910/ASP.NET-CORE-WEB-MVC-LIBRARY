using LibraryMVC.Models;

namespace LibraryMVC.Repositories;

public interface IBookRepository
{
    List<Book> GetAll(bool onlyAvailable = false);
    Book? GetById(int id);
    Book? GetByIdWithBorrowRecords(int id);
    Book? GetByCode(string bookCode);
    bool HasBorrowRecords(int bookId);
    int GetActiveBorrowedQuantity(int bookId);
    string GetNextBookCode();
    void Add(Book book);
    void Update(Book book);
    void Delete(int id);
}
