using System.ComponentModel.DataAnnotations;

namespace LibraryMVC.Models;

public class Book
{
    [Key]
    public int BookId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã sách.")]
    [MaxLength(20, ErrorMessage = "Mã sách tối đa 20 ký tự.")]
    [Display(Name = "Mã sách")]
    public string BookCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên sách.")]
    [MaxLength(200, ErrorMessage = "Tên sách tối đa 200 ký tự.")]
    [Display(Name = "Tên sách")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên tác giả.")]
    [MaxLength(100, ErrorMessage = "Tác giả tối đa 100 ký tự.")]
    [Display(Name = "Tác giả")]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn hoặc nhập thể loại.")]
    [MaxLength(100, ErrorMessage = "Thể loại tối đa 100 ký tự.")]
    [Display(Name = "Thể loại")]
    public string Category { get; set; } = string.Empty;

    [Range(1900, 2100, ErrorMessage = "Năm xuất bản phải từ 1900 đến 2100.")]
    [Display(Name = "Năm xuất bản")]
    public int PublishedYear { get; set; } = 2024;

    [Range(0, 1000, ErrorMessage = "Tổng số cuốn phải từ 0 đến 1000.")]
    [Display(Name = "Tổng số cuốn")]
    public int TotalCopies { get; set; } = 1;

    [Range(0, 1000, ErrorMessage = "Số cuốn hiện còn phải từ 0 đến 1000.")]
    [Display(Name = "Số cuốn còn trong kho")]
    public int AvailableCopies { get; set; } = 1;

    public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
}
