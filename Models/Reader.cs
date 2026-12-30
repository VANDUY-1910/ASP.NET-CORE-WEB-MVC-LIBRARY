using System.ComponentModel.DataAnnotations;

namespace LibraryMVC.Models;

public class Reader
{
    [Key]
    public int ReaderId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã độc giả.")]
    [MaxLength(20, ErrorMessage = "Mã độc giả tối đa 20 ký tự.")]
    [Display(Name = "Mã độc giả")]
    public string ReaderCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ tên độc giả.")]
    [MaxLength(100, ErrorMessage = "Họ và tên tối đa 100 ký tự.")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [MaxLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự.")]
    [Phone(ErrorMessage = "Số điện thoại không đúng định dạng.")]
    [RegularExpression(@"^0\d{8,10}$", ErrorMessage = "Số điện thoại phải bắt đầu bằng 0 và gồm 9–11 chữ số.")]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(100, ErrorMessage = "Email tối đa 100 ký tự.")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [MaxLength(250, ErrorMessage = "Địa chỉ tối đa 250 ký tự.")]
    [Display(Name = "Địa chỉ")]
    public string? Address { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày lập thẻ.")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày lập thẻ")]
    public DateTime JoinDate { get; set; } = DateTime.Today;

    [Display(Name = "Trạng thái thẻ")]
    public bool IsActive { get; set; } = true;

    public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
}
