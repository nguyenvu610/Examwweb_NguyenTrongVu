using Microsoft.EntityFrameworkCore.Migrations;

namespace Examwweb_NguyenTrongVu.Migrations
{
    public partial class ThemDuLieuMau : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DiaNhacs",
                columns: new[] { "Id", "GiaBan", "NgheSi", "SoLuong", "TrongNuoc", "TuaCD" },
                values: new object[,]
                {
                    { 1, 150000.0, "Sơn Tùng M-TP", 50, true, "CD Nỗi buồn gác trọ" },
                    { 2, 200000.0, "Ed Sheeran", 30, false, "CD Bài tình ca đêm" },
                    { 3, 120000.0, "Hoàng Oanh", 25, true, "CD BABYMONSTER" },
                    { 4, 250000.0, "Taylor Swift", 15, false, "CD Chuyện chúng mình" },
                    { 5, 100000.0, "Various Artists", 5, false, "CD Today's US-UK Hit" },
                    { 6, 100000.0, "Various Artists", 5, true, "CD Đoá hồng nhạc việt" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DiaNhacs",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DiaNhacs",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DiaNhacs",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "DiaNhacs",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "DiaNhacs",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "DiaNhacs",
                keyColumn: "Id",
                keyValue: 6);
        }
    }
}
