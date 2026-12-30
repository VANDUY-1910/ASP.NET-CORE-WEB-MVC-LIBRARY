using LibraryMVC.Models;

namespace LibraryMVC.Repositories;

public interface IBorrowRecordRepository
{
    List<BorrowRecord> GetAll(
        string? searchKeyword = null,
        int? readerId = null,
        int? bookId = null,
        BorrowStatus? status = null);
    BorrowRecord? GetById(int id);
    bool HasActiveBorrowForBook(int readerId, int bookId, int? excludeBorrowRecordId = null);
    string GetNextBorrowCode();
    void AddWithStockUpdate(BorrowRecord record, int stockDelta);
    void UpdateWithStockAdjustments(BorrowRecord updatedRecord, Dictionary<int, int> bookStockDeltas);
    void DeleteWithStockRestore(int id, int restoreQuantity);
}
