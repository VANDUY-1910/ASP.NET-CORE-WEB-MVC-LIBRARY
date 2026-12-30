using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraryMVC.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    BookId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Author = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PublishedYear = table.Column<int>(type: "int", nullable: false),
                    TotalCopies = table.Column<int>(type: "int", nullable: false),
                    AvailableCopies = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.BookId);
                });

            migrationBuilder.CreateTable(
                name: "Readers",
                columns: table => new
                {
                    ReaderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReaderCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    JoinDate = table.Column<DateTime>(type: "date", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Readers", x => x.ReaderId);
                });

            migrationBuilder.CreateTable(
                name: "BorrowRecords",
                columns: table => new
                {
                    BorrowRecordId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BorrowCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ReaderId = table.Column<int>(type: "int", nullable: false),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    BorrowDate = table.Column<DateTime>(type: "date", nullable: false),
                    DueDate = table.Column<DateTime>(type: "date", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "date", nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BorrowRecords", x => x.BorrowRecordId);
                    table.ForeignKey(
                        name: "FK_BorrowRecords_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "BookId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BorrowRecords_Readers_ReaderId",
                        column: x => x.ReaderId,
                        principalTable: "Readers",
                        principalColumn: "ReaderId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "BookId", "Author", "AvailableCopies", "BookCode", "Category", "PublishedYear", "Title", "TotalCopies" },
                values: new object[,]
                {
                    { 1, "Robert C. Martin", 7, "S001", "Lập trình", 2020, "Clean Code - Mã nguồn sạch", 10 },
                    { 2, "Paulo Coelho", 7, "S002", "Văn học", 2018, "Nhà giả kim", 8 },
                    { 3, "Daniel Kahneman", 5, "S003", "Kinh tế", 2021, "Tư duy nhanh và chậm", 6 },
                    { 4, "Dale Carnegie", 10, "S004", "Kỹ năng sống", 2019, "Đắc nhân tâm", 12 },
                    { 5, "Stephen Hawking", 4, "S005", "Khoa học", 2017, "Lược sử thời gian", 5 },
                    { 6, "Adam Freeman", 0, "S006", "Lập trình", 2024, "ASP.NET Core MVC Thực chiến", 2 },
                    { 7, "Martin Kleppmann", 4, "S007", "Lập trình", 2022, "Thiết kế hệ thống hướng dữ liệu", 4 }
                });

            migrationBuilder.InsertData(
                table: "Readers",
                columns: new[] { "ReaderId", "Address", "Email", "FullName", "IsActive", "JoinDate", "Phone", "ReaderCode" },
                values: new object[,]
                {
                    { 1, "12 Nguyễn Huệ, Quận 1, TP.HCM", "minhanh@gmail.com", "Nguyễn Minh Anh", true, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "0903111201", "DG001" },
                    { 2, "45 Lê Văn Sỹ, Quận 3, TP.HCM", "hoangnam@gmail.com", "Trần Hoàng Nam", true, new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "0903111202", "DG002" },
                    { 3, "88 Cộng Hòa, Tân Bình, TP.HCM", "thuha@gmail.com", "Lê Thị Thu Hà", true, new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "0903111203", "DG003" },
                    { 4, "210 Điện Biên Phủ, Bình Thạnh, TP.HCM", "quocbao@gmail.com", "Phạm Quốc Bảo", true, new DateTime(2026, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "0903111204", "DG004" },
                    { 5, "19 Võ Văn Ngân, TP. Thủ Đức", "ngocthao@gmail.com", "Vũ Ngọc Thảo", true, new DateTime(2026, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "0903111205", "DG005" },
                    { 6, "77 Lý Thường Kiệt, Quận 10, TP.HCM", "vantuan@gmail.com", "Đặng Văn Tuấn", false, new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "0903111206", "DG006" }
                });

            migrationBuilder.InsertData(
                table: "BorrowRecords",
                columns: new[] { "BorrowRecordId", "BookId", "BorrowCode", "BorrowDate", "DueDate", "Note", "Quantity", "ReaderId", "ReturnDate", "Status" },
                values: new object[,]
                {
                    { 1, 1, "PM0001", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Trả đúng hạn, sách giữ gìn tốt", 1, 1, new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, 2, "PM0002", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đã kiểm tra đủ trang", 1, 2, new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 3, 1, "PM0003", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quá hạn trả, đã gửi thông báo nhắc", 2, 3, null, 2 },
                    { 4, 3, "PM0004", new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Độc giả xin gia hạn nhưng chưa phản hồi", 1, 4, null, 2 },
                    { 5, 6, "PM0005", new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mượn phục vụ đồ án môn học", 2, 1, null, 0 },
                    { 6, 1, "PM0006", new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 2, null, 0 },
                    { 7, 4, "PM0007", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mượn cho câu lạc bộ đọc sách", 2, 5, null, 0 },
                    { 8, 5, "PM0008", new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 4, null, 0 },
                    { 9, 2, "PM0009", new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 3, null, 0 },
                    { 10, 6, "PM0010", new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Độc giả hủy phiếu trước khi nhận sách", 1, 5, null, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Books_BookCode",
                table: "Books",
                column: "BookCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BorrowRecords_BookId",
                table: "BorrowRecords",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowRecords_BorrowCode",
                table: "BorrowRecords",
                column: "BorrowCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BorrowRecords_ReaderId",
                table: "BorrowRecords",
                column: "ReaderId");

            migrationBuilder.CreateIndex(
                name: "IX_Readers_ReaderCode",
                table: "Readers",
                column: "ReaderCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BorrowRecords");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Readers");
        }
    }
}
