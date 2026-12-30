using LibraryMVC.Models;
using LibraryMVC.Models.ViewModels;
using LibraryMVC.Repositories;

namespace LibraryMVC.Services;

public class ReaderService : IReaderService
{
    private readonly IReaderRepository _readerRepository;

    public ReaderService(IReaderRepository readerRepository)
    {
        _readerRepository = readerRepository;
    }

    public List<Reader> GetAllReaders(string? search = null, bool? isActive = null)
    {
        var readers = _readerRepository.GetAll();

        if (isActive.HasValue)
        {
            readers = readers.Where(r => r.IsActive == isActive.Value).ToList();
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            readers = readers.Where(r =>
                r.ReaderCode.ToLower().Contains(keyword) ||
                r.FullName.ToLower().Contains(keyword) ||
                r.Phone.Contains(keyword) ||
                (!string.IsNullOrEmpty(r.Email) && r.Email.ToLower().Contains(keyword))).ToList();
        }

        return readers;
    }

    public Reader? GetReaderById(int id)
    {
        return _readerRepository.GetById(id);
    }

    public ReaderDetailsViewModel? GetReaderDetails(int id)
    {
        var reader = _readerRepository.GetByIdWithBorrowRecords(id);
        if (reader == null)
        {
            return null;
        }

        var records = reader.BorrowRecords
            .OrderByDescending(br => br.BorrowDate)
            .ThenByDescending(br => br.BorrowRecordId)
            .ToList();

        return new ReaderDetailsViewModel
        {
            Reader = reader,
            ActiveBorrowCount = records.Count(br => br.Status == BorrowStatus.Borrowing),
            OverdueBorrowCount = records.Count(br => br.Status == BorrowStatus.Overdue),
            ReturnedBorrowCount = records.Count(br => br.Status == BorrowStatus.Returned),
            BorrowRecords = records
        };
    }

    public string GenerateNextReaderCode()
    {
        return _readerRepository.GetNextReaderCode();
    }

    public ServiceResult CreateReader(Reader reader)
    {
        var validationError = ValidateReader(reader);
        if (validationError != null)
        {
            return ServiceResult.Fail(validationError);
        }

        NormalizeReader(reader);

        if (_readerRepository.GetByCode(reader.ReaderCode) != null)
        {
            return ServiceResult.Fail($"Mã độc giả '{reader.ReaderCode}' đã tồn tại trong hệ thống.");
        }

        _readerRepository.Add(reader);
        return ServiceResult.Ok($"Đã thêm độc giả '{reader.FullName}' ({reader.ReaderCode}) thành công.");
    }

    public ServiceResult UpdateReader(Reader reader)
    {
        var existing = _readerRepository.GetById(reader.ReaderId);
        if (existing == null)
        {
            return ServiceResult.Fail("Không tìm thấy độc giả cần cập nhật.");
        }

        var validationError = ValidateReader(reader);
        if (validationError != null)
        {
            return ServiceResult.Fail(validationError);
        }

        NormalizeReader(reader);

        var sameCode = _readerRepository.GetByCode(reader.ReaderCode);
        if (sameCode != null && sameCode.ReaderId != reader.ReaderId)
        {
            return ServiceResult.Fail($"Mã độc giả '{reader.ReaderCode}' đã thuộc về độc giả khác.");
        }

        _readerRepository.Update(reader);
        return ServiceResult.Ok($"Đã cập nhật hồ sơ độc giả '{reader.FullName}' thành công.");
    }

    public ServiceResult ToggleReaderStatus(int id)
    {
        var reader = _readerRepository.GetById(id);
        if (reader == null)
        {
            return ServiceResult.Fail("Không tìm thấy độc giả.");
        }

        reader.IsActive = !reader.IsActive;
        _readerRepository.Update(reader);

        var statusText = reader.IsActive ? "Đang hoạt động" : "Đã khóa";
        return ServiceResult.Ok($"Thẻ độc giả '{reader.FullName}' đã chuyển sang trạng thái '{statusText}'.");
    }

    public ServiceResult DeleteReader(int id)
    {
        var reader = _readerRepository.GetById(id);
        if (reader == null)
        {
            return ServiceResult.Fail("Không tìm thấy độc giả.");
        }

        if (_readerRepository.HasBorrowRecords(id))
        {
            return ServiceResult.Fail(
                $"Không thể xóa độc giả '{reader.FullName}' vì đã có lịch sử mượn sách. Hãy khóa thẻ thay thế.");
        }

        _readerRepository.Delete(id);
        return ServiceResult.Ok($"Đã xóa độc giả '{reader.FullName}' ({reader.ReaderCode}).");
    }

    private static string? ValidateReader(Reader reader)
    {
        if (reader.JoinDate.Date > DateTime.Today)
        {
            return "Ngày lập thẻ không được lớn hơn ngày hiện tại.";
        }

        if (reader.JoinDate.Year < 1990)
        {
            return "Ngày lập thẻ không hợp lệ (trước năm 1990).";
        }

        return null;
    }

    private static void NormalizeReader(Reader reader)
    {
        reader.ReaderCode = reader.ReaderCode.Trim().ToUpper();
        reader.FullName = reader.FullName.Trim();
        reader.Phone = reader.Phone.Trim();
        reader.Email = string.IsNullOrWhiteSpace(reader.Email) ? null : reader.Email.Trim();
        reader.Address = string.IsNullOrWhiteSpace(reader.Address) ? null : reader.Address.Trim();
        reader.JoinDate = reader.JoinDate.Date;
    }
}
