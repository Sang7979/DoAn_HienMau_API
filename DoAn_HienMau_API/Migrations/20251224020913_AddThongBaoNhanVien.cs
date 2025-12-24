using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAn_HienMau_API.Migrations
{
    /// <inheritdoc />
    public partial class AddThongBaoNhanVien : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LyDoHuy",
                table: "KhoMau",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaNhanVienHuy",
                table: "KhoMau",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayHuy",
                table: "KhoMau",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ThongBaoNhanVien",
                columns: table => new
                {
                    MaThongBaoNV = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNhanVien = table.Column<int>(type: "int", nullable: false),
                    MaLich = table.Column<int>(type: "int", nullable: true),
                    TieuDe = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Loai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ThoiGian = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DaDoc = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThongBaoNhanVien", x => x.MaThongBaoNV);
                });

            migrationBuilder.CreateTable(
                name: "TinTuc",
                columns: table => new
                {
                    MaTin = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TieuDe = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnhUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Tag = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NgayDang = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TinTuc", x => x.MaTin);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietXuatKho_MaPhieuXuat",
                table: "ChiTietXuatKho",
                column: "MaPhieuXuat");

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietXuatKho_PhieuXuatKho_MaPhieuXuat",
                table: "ChiTietXuatKho",
                column: "MaPhieuXuat",
                principalTable: "PhieuXuatKho",
                principalColumn: "MaPhieuXuat",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietXuatKho_PhieuXuatKho_MaPhieuXuat",
                table: "ChiTietXuatKho");

            migrationBuilder.DropTable(
                name: "ThongBaoNhanVien");

            migrationBuilder.DropTable(
                name: "TinTuc");

            migrationBuilder.DropIndex(
                name: "IX_ChiTietXuatKho_MaPhieuXuat",
                table: "ChiTietXuatKho");

            migrationBuilder.DropColumn(
                name: "LyDoHuy",
                table: "KhoMau");

            migrationBuilder.DropColumn(
                name: "MaNhanVienHuy",
                table: "KhoMau");

            migrationBuilder.DropColumn(
                name: "NgayHuy",
                table: "KhoMau");
        }
    }
}
