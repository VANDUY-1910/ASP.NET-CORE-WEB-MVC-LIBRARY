using System.ComponentModel.DataAnnotations;

namespace LibraryMVC.Models;

public enum BorrowStatus
{
    [Display(Name = "Đang mượn")]
    Borrowing = 0,

    [Display(Name = "Đã trả")]
    Returned = 1,

    [Display(Name = "Quá hạn")]
    Overdue = 2,

    [Display(Name = "Đã hủy")]
    Cancelled = 3
}

public static class LibraryConstants
{
    public static readonly IReadOnlyList<string> Categories =
    [
        "Lập trình",
        "Văn học",
        "Kinh tế",
        "Kỹ năng sống",
        "Khoa học",
        "Lịch sử",
        "Ngoại ngữ",
        "Thiếu nhi"
    ];

    public static string GetStatusDisplayName(BorrowStatus status) => status switch
    {
        BorrowStatus.Borrowing => "Đang mượn",
        BorrowStatus.Returned => "Đã trả",
        BorrowStatus.Overdue => "Quá hạn",
        BorrowStatus.Cancelled => "Đã hủy",
        _ => status.ToString()
    };

    public static string GetStatusBadgeClass(BorrowStatus status) => status switch
    {
        BorrowStatus.Borrowing => "bg-primary",
        BorrowStatus.Returned => "bg-success",
        BorrowStatus.Overdue => "bg-danger",
        BorrowStatus.Cancelled => "bg-secondary",
        _ => "bg-light text-dark"
    };
}
