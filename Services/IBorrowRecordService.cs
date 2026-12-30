using LibraryMVC.Models;
using LibraryMVC.Models.ViewModels;

namespace LibraryMVC.Services;

public interface IBorrowRecordService
{
    DashboardViewModel GetDashboardData();
    BorrowListViewModel GetFilteredBorrowRecords(
        string? search = null,
        int? readerId = null,
        int? bookId = null,
        BorrowStatus? status = null);
    BorrowRecord? GetBorrowRecordById(int id);
    ServiceResult CreateBorrowRecord(BorrowRecord borrowRecord);
    ServiceResult UpdateBorrowRecord(BorrowRecord borrowRecord);
    ServiceResult ReturnBook(int id);
    ServiceResult CancelBorrowRecord(int id);
    ServiceResult MarkOverdue(int id);
    ServiceResult DeleteBorrowRecord(int id);
}
