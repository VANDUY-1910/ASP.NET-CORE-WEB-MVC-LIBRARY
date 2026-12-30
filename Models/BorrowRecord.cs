using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LibraryMVC.Models;

public class BorrowRecord
{
    [Key]
    public int BorrowRecordId { get; set; }

    [ValidateNever]
    [MaxLength(20)]
    [Display(Name = "Mã phiếu mượn")]
    public string BorrowCode { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn độc giả.")]
    [Display(Name = "Độc giả")]
    public int ReaderId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn sách.")]
    [Display(Name = "Sách")]
    public int BookId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày mượn.")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày mượn")]
    public DateTime BorrowDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Vui lòng chọn hạn trả.")]
    [DataType(DataType.Date)]
    [Display(Name = "Hạn trả")]
    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(14);

    [DataType(DataType.Date)]
    [Display(Name = "Ngày trả thực tế")]
    public DateTime? ReturnDate { get; set; }

    [Range(1, 5, ErrorMessage = "Số cuốn mượn phải từ 1 đến 5 cuốn.")]
    [Display(Name = "Số cuốn mượn")]
    public int Quantity { get; set; } = 1;

    [Display(Name = "Trạng thái")]
    public BorrowStatus Status { get; set; } = BorrowStatus.Borrowing;

    [MaxLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }

    [ValidateNever]
    public Reader? Reader { get; set; }

    [ValidateNever]
    public Book? Book { get; set; }
}
