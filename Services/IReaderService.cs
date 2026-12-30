using LibraryMVC.Models;
using LibraryMVC.Models.ViewModels;

namespace LibraryMVC.Services;

public interface IReaderService
{
    List<Reader> GetAllReaders(string? search = null, bool? isActive = null);
    Reader? GetReaderById(int id);
    ReaderDetailsViewModel? GetReaderDetails(int id);
    string GenerateNextReaderCode();
    ServiceResult CreateReader(Reader reader);
    ServiceResult UpdateReader(Reader reader);
    ServiceResult ToggleReaderStatus(int id);
    ServiceResult DeleteReader(int id);
}
