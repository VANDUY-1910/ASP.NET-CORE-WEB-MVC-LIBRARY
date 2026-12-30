using LibraryMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryMVC;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Reader> Readers => Set<Reader>();
    public DbSet<BorrowRecord> BorrowRecords => Set<BorrowRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasIndex(b => b.BookCode).IsUnique();
        });

        modelBuilder.Entity<Reader>(entity =>
        {
            entity.HasIndex(r => r.ReaderCode).IsUnique();
            entity.Property(r => r.JoinDate).HasColumnType("date");
        });

        modelBuilder.Entity<BorrowRecord>(entity =>
        {
            entity.Property(br => br.BorrowCode).IsRequired().HasMaxLength(20);
            entity.HasIndex(br => br.BorrowCode).IsUnique();
            entity.Property(br => br.BorrowDate).HasColumnType("date");
            entity.Property(br => br.DueDate).HasColumnType("date");
            entity.Property(br => br.ReturnDate).HasColumnType("date");

            entity.HasOne(br => br.Reader)
                .WithMany(r => r.BorrowRecords)
                .HasForeignKey(br => br.ReaderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(br => br.Book)
                .WithMany(b => b.BorrowRecords)
                .HasForeignKey(br => br.BookId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Lưu ý tính nhất quán kho: AvailableCopies = TotalCopies - tổng Quantity các phiếu Borrowing / Overdue của đầu sách đó.
        modelBuilder.Entity<Book>().HasData(
            new Book
            {
                BookId = 1,
                BookCode = "S001",
                Title = "Clean Code - Mã nguồn sạch",
                Author = "Robert C. Martin",
                Category = "Lập trình",
                PublishedYear = 2020,
                TotalCopies = 10,
                AvailableCopies = 7 // Đang mượn/quá hạn: PM0003 (2) + PM0006 (1) = 3
            },
            new Book
            {
                BookId = 2,
                BookCode = "S002",
                Title = "Nhà giả kim",
                Author = "Paulo Coelho",
                Category = "Văn học",
                PublishedYear = 2018,
                TotalCopies = 8,
                AvailableCopies = 7 // Đang mượn: PM0009 (1) = 1
            },
            new Book
            {
                BookId = 3,
                BookCode = "S003",
                Title = "Tư duy nhanh và chậm",
                Author = "Daniel Kahneman",
                Category = "Kinh tế",
                PublishedYear = 2021,
                TotalCopies = 6,
                AvailableCopies = 5 // Quá hạn: PM0004 (1) = 1
            },
            new Book
            {
                BookId = 4,
                BookCode = "S004",
                Title = "Đắc nhân tâm",
                Author = "Dale Carnegie",
                Category = "Kỹ năng sống",
                PublishedYear = 2019,
                TotalCopies = 12,
                AvailableCopies = 10 // Đang mượn: PM0007 (2) = 2
            },
            new Book
            {
                BookId = 5,
                BookCode = "S005",
                Title = "Lược sử thời gian",
                Author = "Stephen Hawking",
                Category = "Khoa học",
                PublishedYear = 2017,
                TotalCopies = 5,
                AvailableCopies = 4 // Đang mượn: PM0008 (1) = 1
            },
            new Book
            {
                BookId = 6,
                BookCode = "S006",
                Title = "ASP.NET Core MVC Thực chiến",
                Author = "Adam Freeman",
                Category = "Lập trình",
                PublishedYear = 2024,
                TotalCopies = 2,
                AvailableCopies = 0 // Đang mượn: PM0005 (2) = 2 -> hết kho để test lọc sách còn trong kho
            },
            new Book
            {
                BookId = 7,
                BookCode = "S007",
                Title = "Thiết kế hệ thống hướng dữ liệu",
                Author = "Martin Kleppmann",
                Category = "Lập trình",
                PublishedYear = 2022,
                TotalCopies = 4,
                AvailableCopies = 4 // Chưa có phiếu mượn nào
            }
        );

        modelBuilder.Entity<Reader>().HasData(
            new Reader
            {
                ReaderId = 1,
                ReaderCode = "DG001",
                FullName = "Nguyễn Minh Anh",
                Phone = "0903111201",
                Email = "minhanh@gmail.com",
                Address = "12 Nguyễn Huệ, Quận 1, TP.HCM",
                JoinDate = new DateTime(2026, 1, 15),
                IsActive = true
            },
            new Reader
            {
                ReaderId = 2,
                ReaderCode = "DG002",
                FullName = "Trần Hoàng Nam",
                Phone = "0903111202",
                Email = "hoangnam@gmail.com",
                Address = "45 Lê Văn Sỹ, Quận 3, TP.HCM",
                JoinDate = new DateTime(2026, 3, 10),
                IsActive = true
            },
            new Reader
            {
                ReaderId = 3,
                ReaderCode = "DG003",
                FullName = "Lê Thị Thu Hà",
                Phone = "0903111203",
                Email = "thuha@gmail.com",
                Address = "88 Cộng Hòa, Tân Bình, TP.HCM",
                JoinDate = new DateTime(2026, 5, 22),
                IsActive = true
            },
            new Reader
            {
                ReaderId = 4,
                ReaderCode = "DG004",
                FullName = "Phạm Quốc Bảo",
                Phone = "0903111204",
                Email = "quocbao@gmail.com",
                Address = "210 Điện Biên Phủ, Bình Thạnh, TP.HCM",
                JoinDate = new DateTime(2026, 7, 5),
                IsActive = true
            },
            new Reader
            {
                ReaderId = 5,
                ReaderCode = "DG005",
                FullName = "Vũ Ngọc Thảo",
                Phone = "0903111205",
                Email = "ngocthao@gmail.com",
                Address = "19 Võ Văn Ngân, TP. Thủ Đức",
                JoinDate = new DateTime(2026, 9, 18),
                IsActive = true
            },
            new Reader
            {
                ReaderId = 6,
                ReaderCode = "DG006",
                FullName = "Đặng Văn Tuấn",
                Phone = "0903111206",
                Email = "vantuan@gmail.com",
                Address = "77 Lý Thường Kiệt, Quận 10, TP.HCM",
                JoinDate = new DateTime(2026, 2, 20),
                IsActive = false
            }
        );

        modelBuilder.Entity<BorrowRecord>().HasData(
            new BorrowRecord
            {
                BorrowRecordId = 1,
                BorrowCode = "PM0001",
                ReaderId = 1,
                BookId = 1,
                BorrowDate = new DateTime(2026, 12, 1),
                DueDate = new DateTime(2026, 12, 15),
                ReturnDate = new DateTime(2026, 12, 14),
                Quantity = 1,
                Status = BorrowStatus.Returned,
                Note = "Trả đúng hạn, sách giữ gìn tốt"
            },
            new BorrowRecord
            {
                BorrowRecordId = 2,
                BorrowCode = "PM0002",
                ReaderId = 2,
                BookId = 2,
                BorrowDate = new DateTime(2026, 12, 5),
                DueDate = new DateTime(2026, 12, 19),
                ReturnDate = new DateTime(2026, 12, 18),
                Quantity = 1,
                Status = BorrowStatus.Returned,
                Note = "Đã kiểm tra đủ trang"
            },
            new BorrowRecord
            {
                BorrowRecordId = 3,
                BorrowCode = "PM0003",
                ReaderId = 3,
                BookId = 1,
                BorrowDate = new DateTime(2026, 12, 10),
                DueDate = new DateTime(2026, 12, 24),
                ReturnDate = null,
                Quantity = 2,
                Status = BorrowStatus.Overdue,
                Note = "Quá hạn trả, đã gửi thông báo nhắc"
            },
            new BorrowRecord
            {
                BorrowRecordId = 4,
                BorrowCode = "PM0004",
                ReaderId = 4,
                BookId = 3,
                BorrowDate = new DateTime(2026, 12, 12),
                DueDate = new DateTime(2026, 12, 26),
                ReturnDate = null,
                Quantity = 1,
                Status = BorrowStatus.Overdue,
                Note = "Độc giả xin gia hạn nhưng chưa phản hồi"
            },
            new BorrowRecord
            {
                BorrowRecordId = 5,
                BorrowCode = "PM0005",
                ReaderId = 1,
                BookId = 6,
                BorrowDate = new DateTime(2026, 12, 20),
                DueDate = new DateTime(2027, 1, 3),
                ReturnDate = null,
                Quantity = 2,
                Status = BorrowStatus.Borrowing,
                Note = "Mượn phục vụ đồ án môn học"
            },
            new BorrowRecord
            {
                BorrowRecordId = 6,
                BorrowCode = "PM0006",
                ReaderId = 2,
                BookId = 1,
                BorrowDate = new DateTime(2026, 12, 22),
                DueDate = new DateTime(2027, 1, 5),
                ReturnDate = null,
                Quantity = 1,
                Status = BorrowStatus.Borrowing,
                Note = null
            },
            new BorrowRecord
            {
                BorrowRecordId = 7,
                BorrowCode = "PM0007",
                ReaderId = 5,
                BookId = 4,
                BorrowDate = new DateTime(2026, 12, 24),
                DueDate = new DateTime(2027, 1, 7),
                ReturnDate = null,
                Quantity = 2,
                Status = BorrowStatus.Borrowing,
                Note = "Mượn cho câu lạc bộ đọc sách"
            },
            new BorrowRecord
            {
                BorrowRecordId = 8,
                BorrowCode = "PM0008",
                ReaderId = 4,
                BookId = 5,
                BorrowDate = new DateTime(2026, 12, 26),
                DueDate = new DateTime(2027, 1, 9),
                ReturnDate = null,
                Quantity = 1,
                Status = BorrowStatus.Borrowing,
                Note = null
            },
            new BorrowRecord
            {
                BorrowRecordId = 9,
                BorrowCode = "PM0009",
                ReaderId = 3,
                BookId = 2,
                BorrowDate = new DateTime(2026, 12, 28),
                DueDate = new DateTime(2027, 1, 11),
                ReturnDate = null,
                Quantity = 1,
                Status = BorrowStatus.Borrowing,
                Note = null
            },
            new BorrowRecord
            {
                BorrowRecordId = 10,
                BorrowCode = "PM0010",
                ReaderId = 5,
                BookId = 6,
                BorrowDate = new DateTime(2026, 12, 15),
                DueDate = new DateTime(2026, 12, 29),
                ReturnDate = null,
                Quantity = 1,
                Status = BorrowStatus.Cancelled,
                Note = "Độc giả hủy phiếu trước khi nhận sách"
            }
        );
    }
}
