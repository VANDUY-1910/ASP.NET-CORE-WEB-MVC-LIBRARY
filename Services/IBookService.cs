using LibraryMVC.Models;
using LibraryMVC.Models.ViewModels;

namespace LibraryMVC.Services;

public interface IBookService
{
    List<Book> GetAllBooks(string? search = null, string? category = null, bool onlyAvailable = false);
    List<string> GetAllCategories();
    Book? GetBookById(int id);
    BookDetailsViewModel? GetBookDetails(int id);
    int GetActiveBorrowedQuantity(int bookId);
    string GenerateNextBookCode();
    ServiceResult CreateBook(Book book);
    ServiceResult UpdateBook(Book book);
    ServiceResult DeleteBook(int id);
}
