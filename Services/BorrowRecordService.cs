using LibraryMVC.Models;
using LibraryMVC.Models.ViewModels;
using LibraryMVC.Repositories;

namespace LibraryMVC.Services;

public class BorrowRecordService : IBorrowRecordService
{
    private readonly IBorrowRecordRepository _borrowRecordRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IReaderRepository _readerRepository;

    public BorrowRecordService(
        IBorrowRecordRepository borrowRecordRepository,
        IBookRepository bookRepository,
        IReaderRepository readerRepository)
    {
        _borrowRecordRepository = borrowRecordRepository;
        _bookRepository = bookRepository;
        _readerRepository = readerRepository;
    }

    public DashboardViewModel GetDashboardData()
    {
        var books = _bookRepository.GetAll();
        var readers = _readerRepository.GetAll();
        var allRecords = _borrowRecordRepository.GetAll();

        var activeBorrowRecords = allRecords
            .Where(br => br.Status is BorrowStatus.Borrowing or BorrowStatus.Overdue)
            .OrderByDescending(br => br.Status == BorrowStatus.Overdue)
            .ThenBy(br => br.DueDate)
            .ThenBy(br => br.BorrowRecordId)
            .ToList();

        var topBooks = allRecords
            .Where(br => br.Status != BorrowStatus.Cancelled && br.Book != null)
            .GroupBy(br => br.BookId)
            .Select(g =>
            {
                var book = g.First().Book!;
                return new TopBorrowedBookItem
                {
                    BookId = book.BookId,
                    BookCode = book.BookCode,
                    Title = book.Title,
                    Author = book.Author,
                    Category = book.Category,
                    BorrowCount = g.Count(),
                    TotalBorrowedQuantity = g.Sum(x => x.Quantity),
                    TotalCopies = book.TotalCopies,
                    AvailableCopies = book.AvailableCopies
                };
            })
            .OrderByDescending(x => x.BorrowCount)
            .ThenByDescending(x => x.TotalBorrowedQuantity)
            .ThenBy(x => x.BookCode)
            .Take(5)
            .ToList();

        return new DashboardViewModel
        {
            TotalBooks = books.Count,
            TotalCopies = books.Sum(b => b.TotalCopies),
            TotalAvailableCopies = books.Sum(b => b.AvailableCopies),
            TotalReaders = readers.Count,
            ActiveReaders = readers.Count(r => r.IsActive),
            BorrowingCount = allRecords.Count(br => br.Status == BorrowStatus.Borrowing),
            OverdueCount = allRecords.Count(br => br.Status == BorrowStatus.Overdue),
            ReturnedCount = allRecords.Count(br => br.Status == BorrowStatus.Returned),
            ActiveBorrowRecords = activeBorrowRecords,
            TopBorrowedBooks = topBooks
        };
    }

    public BorrowListViewModel GetFilteredBorrowRecords(
        string? search = null,
        int? readerId = null,
        int? bookId = null,
        BorrowStatus? status = null)
    {
        return new BorrowListViewModel
        {
            SearchKeyword = search,
            FilterReaderId = readerId,
            FilterBookId = bookId,
            FilterStatus = status,
            BorrowRecords = _borrowRecordRepository.GetAll(search, readerId, bookId, status),
            Readers = _readerRepository.GetAll(),
            Books = _bookRepository.GetAll()
        };
    }

    public BorrowRecord? GetBorrowRecordById(int id)
    {
        return _borrowRecordRepository.GetById(id);
    }

    public ServiceResult CreateBorrowRecord(BorrowRecord borrowRecord)
    {
        var reader = _readerRepository.GetById(borrowRecord.ReaderId);
        if (reader == null)
        {
            return ServiceResult.Fail("Độc giả được chọn không tồn tại.");
        }

        if (!reader.IsActive)
        {
            return ServiceResult.Fail($"Thẻ độc giả '{reader.FullName}' đang bị khóa, không thể lập phiếu mượn.");
        }

        var book = _bookRepository.GetById(borrowRecord.BookId);
        if (book == null)
        {
            return ServiceResult.Fail("Sách được chọn không tồn tại.");
        }

        var borrowDate = borrowRecord.BorrowDate.Date;
        var dueDate = borrowRecord.DueDate.Date;
        if (dueDate < borrowDate)
        {
            return ServiceResult.Fail("Hạn trả phải lớn hơn hoặc bằng ngày mượn.");
        }

        if (borrowRecord.Quantity < 1 || borrowRecord.Quantity > 5)
        {
            return ServiceResult.Fail("Số cuốn mượn phải từ 1 đến 5 cuốn.");
        }

        if (book.AvailableCopies < borrowRecord.Quantity)
        {
            return ServiceResult.Fail(
                $"Sách '{book.Title}' chỉ còn {book.AvailableCopies} cuốn trong kho, không đủ số lượng yêu cầu ({borrowRecord.Quantity} cuốn).");
        }

        if (_borrowRecordRepository.HasActiveBorrowForBook(borrowRecord.ReaderId, borrowRecord.BookId))
        {
            return ServiceResult.Fail(
                $"Độc giả '{reader.FullName}' hiện đang mượn hoặc quá hạn cuốn '{book.Title}', chưa thể mượn thêm đầu sách này.");
        }

        var newEntity = new BorrowRecord
        {
            BorrowCode = _borrowRecordRepository.GetNextBorrowCode(),
            ReaderId = borrowRecord.ReaderId,
            BookId = borrowRecord.BookId,
            BorrowDate = borrowDate,
            DueDate = dueDate,
            ReturnDate = null,
            Quantity = borrowRecord.Quantity,
            Status = BorrowStatus.Borrowing,
            Note = string.IsNullOrWhiteSpace(borrowRecord.Note) ? null : borrowRecord.Note.Trim()
        };

        _borrowRecordRepository.AddWithStockUpdate(newEntity, -newEntity.Quantity);
        return ServiceResult.Ok(
            $"Đã lập phiếu mượn {newEntity.BorrowCode} cho độc giả '{reader.FullName}' ({newEntity.Quantity} cuốn '{book.Title}').");
    }

    public ServiceResult UpdateBorrowRecord(BorrowRecord borrowRecord)
    {
        var existing = _borrowRecordRepository.GetById(borrowRecord.BorrowRecordId);
        if (existing == null)
        {
            return ServiceResult.Fail("Không tìm thấy phiếu mượn cần cập nhật.");
        }

        var reader = _readerRepository.GetById(borrowRecord.ReaderId);
        if (reader == null)
        {
            return ServiceResult.Fail("Độc giả được chọn không tồn tại.");
        }

        var book = _bookRepository.GetById(borrowRecord.BookId);
        if (book == null)
        {
            return ServiceResult.Fail("Sách được chọn không tồn tại.");
        }

        var borrowDate = borrowRecord.BorrowDate.Date;
        var dueDate = borrowRecord.DueDate.Date;
        if (dueDate < borrowDate)
        {
            return ServiceResult.Fail("Hạn trả phải lớn hơn hoặc bằng ngày mượn.");
        }

        if (borrowRecord.Quantity < 1 || borrowRecord.Quantity > 5)
        {
            return ServiceResult.Fail("Số cuốn mượn phải từ 1 đến 5 cuốn.");
        }

        var wasActive = existing.Status is BorrowStatus.Borrowing or BorrowStatus.Overdue;
        var willBeActive = borrowRecord.Status is BorrowStatus.Borrowing or BorrowStatus.Overdue;

        if (willBeActive && (!wasActive || borrowRecord.ReaderId != existing.ReaderId) && !reader.IsActive)
        {
            return ServiceResult.Fail($"Thẻ độc giả '{reader.FullName}' đang bị khóa, không thể giữ trạng thái đang mượn.");
        }

        if (willBeActive && _borrowRecordRepository.HasActiveBorrowForBook(borrowRecord.ReaderId, borrowRecord.BookId, existing.BorrowRecordId))
        {
            return ServiceResult.Fail(
                $"Độc giả '{reader.FullName}' đã có phiếu mượn khác chưa trả cho sách '{book.Title}'.");
        }

        DateTime? returnDate = null;
        if (borrowRecord.Status == BorrowStatus.Returned)
        {
            returnDate = (borrowRecord.ReturnDate ?? DateTime.Today).Date;
            if (returnDate < borrowDate)
            {
                return ServiceResult.Fail("Ngày trả thực tế không thể nhỏ hơn ngày mượn.");
            }
        }

        var stockDeltas = new Dictionary<int, int>();
        if (existing.BookId == borrowRecord.BookId)
        {
            var oldHeld = wasActive ? existing.Quantity : 0;
            var newHeld = willBeActive ? borrowRecord.Quantity : 0;
            var delta = oldHeld - newHeld;

            if (book.AvailableCopies + delta < 0)
            {
                return ServiceResult.Fail(
                    $"Sách '{book.Title}' chỉ còn {book.AvailableCopies} cuốn trong kho, không đủ để cập nhật số lượng mượn.");
            }

            if (delta != 0)
            {
                stockDeltas[book.BookId] = delta;
            }
        }
        else
        {
            if (wasActive)
            {
                stockDeltas[existing.BookId] = existing.Quantity;
            }

            if (willBeActive)
            {
                if (book.AvailableCopies < borrowRecord.Quantity)
                {
                    return ServiceResult.Fail(
                        $"Sách '{book.Title}' chỉ còn {book.AvailableCopies} cuốn trong kho, không đủ số lượng yêu cầu ({borrowRecord.Quantity} cuốn).");
                }

                stockDeltas[borrowRecord.BookId] = -borrowRecord.Quantity;
            }
        }

        var updatedEntity = new BorrowRecord
        {
            BorrowRecordId = existing.BorrowRecordId,
            BorrowCode = existing.BorrowCode,
            ReaderId = borrowRecord.ReaderId,
            BookId = borrowRecord.BookId,
            BorrowDate = borrowDate,
            DueDate = dueDate,
            ReturnDate = returnDate,
            Quantity = borrowRecord.Quantity,
            Status = borrowRecord.Status,
            Note = string.IsNullOrWhiteSpace(borrowRecord.Note) ? null : borrowRecord.Note.Trim()
        };

        _borrowRecordRepository.UpdateWithStockAdjustments(updatedEntity, stockDeltas);
        return ServiceResult.Ok($"Đã cập nhật phiếu mượn {existing.BorrowCode} thành công.");
    }

    public ServiceResult ReturnBook(int id)
    {
        var existing = _borrowRecordRepository.GetById(id);
        if (existing == null)
        {
            return ServiceResult.Fail("Không tìm thấy phiếu mượn.");
        }

        if (existing.Status is not (BorrowStatus.Borrowing or BorrowStatus.Overdue))
        {
            return ServiceResult.Fail(
                $"Phiếu mượn {existing.BorrowCode} đang ở trạng thái '{LibraryConstants.GetStatusDisplayName(existing.Status)}', không thể trả sách.");
        }

        var updatedEntity = new BorrowRecord
        {
            BorrowRecordId = existing.BorrowRecordId,
            BorrowCode = existing.BorrowCode,
            ReaderId = existing.ReaderId,
            BookId = existing.BookId,
            BorrowDate = existing.BorrowDate,
            DueDate = existing.DueDate,
            ReturnDate = DateTime.Today,
            Quantity = existing.Quantity,
            Status = BorrowStatus.Returned,
            Note = existing.Note
        };

        var stockDeltas = new Dictionary<int, int>
        {
            [existing.BookId] = existing.Quantity
        };

        _borrowRecordRepository.UpdateWithStockAdjustments(updatedEntity, stockDeltas);
        return ServiceResult.Ok(
            $"Đã xác nhận trả {existing.Quantity} cuốn sách '{existing.Book?.Title}' cho phiếu {existing.BorrowCode}.");
    }

    public ServiceResult CancelBorrowRecord(int id)
    {
        var existing = _borrowRecordRepository.GetById(id);
        if (existing == null)
        {
            return ServiceResult.Fail("Không tìm thấy phiếu mượn.");
        }

        if (existing.Status is not (BorrowStatus.Borrowing or BorrowStatus.Overdue))
        {
            return ServiceResult.Fail(
                $"Phiếu mượn {existing.BorrowCode} đang ở trạng thái '{LibraryConstants.GetStatusDisplayName(existing.Status)}', không thể hủy.");
        }

        var updatedEntity = new BorrowRecord
        {
            BorrowRecordId = existing.BorrowRecordId,
            BorrowCode = existing.BorrowCode,
            ReaderId = existing.ReaderId,
            BookId = existing.BookId,
            BorrowDate = existing.BorrowDate,
            DueDate = existing.DueDate,
            ReturnDate = null,
            Quantity = existing.Quantity,
            Status = BorrowStatus.Cancelled,
            Note = existing.Note
        };

        var stockDeltas = new Dictionary<int, int>
        {
            [existing.BookId] = existing.Quantity
        };

        _borrowRecordRepository.UpdateWithStockAdjustments(updatedEntity, stockDeltas);
        return ServiceResult.Ok($"Đã hủy phiếu mượn {existing.BorrowCode} và hoàn trả {existing.Quantity} cuốn về kho.");
    }

    public ServiceResult MarkOverdue(int id)
    {
        var existing = _borrowRecordRepository.GetById(id);
        if (existing == null)
        {
            return ServiceResult.Fail("Không tìm thấy phiếu mượn.");
        }

        if (existing.Status != BorrowStatus.Borrowing)
        {
            return ServiceResult.Fail("Chỉ có thể đánh dấu quá hạn cho phiếu đang ở trạng thái 'Đang mượn'.");
        }

        var updatedEntity = new BorrowRecord
        {
            BorrowRecordId = existing.BorrowRecordId,
            BorrowCode = existing.BorrowCode,
            ReaderId = existing.ReaderId,
            BookId = existing.BookId,
            BorrowDate = existing.BorrowDate,
            DueDate = existing.DueDate,
            ReturnDate = null,
            Quantity = existing.Quantity,
            Status = BorrowStatus.Overdue,
            Note = existing.Note
        };

        _borrowRecordRepository.UpdateWithStockAdjustments(updatedEntity, new Dictionary<int, int>());
        return ServiceResult.Ok($"Đã chuyển phiếu mượn {existing.BorrowCode} sang trạng thái 'Quá hạn'.");
    }

    public ServiceResult DeleteBorrowRecord(int id)
    {
        var existing = _borrowRecordRepository.GetById(id);
        if (existing == null)
        {
            return ServiceResult.Fail("Không tìm thấy phiếu mượn.");
        }

        var restoreQty = existing.Status is BorrowStatus.Borrowing or BorrowStatus.Overdue
            ? existing.Quantity
            : 0;

        _borrowRecordRepository.DeleteWithStockRestore(id, restoreQty);

        var extraNote = restoreQty > 0 ? $" và hoàn trả {restoreQty} cuốn về kho" : string.Empty;
        return ServiceResult.Ok($"Đã xóa phiếu mượn {existing.BorrowCode}{extraNote}.");
    }
}
