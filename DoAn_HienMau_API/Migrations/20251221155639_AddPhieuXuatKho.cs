using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAn_HienMau_API.Migrations
{
    /// <inheritdoc />
    public partial class AddPhieuXuatKho : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChiTietXuatKho",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaPhieuXuat = table.Column<int>(type: "int", nullable: false),
                    MaKho = table.Column<int>(type: "int", nullable: false),
                    NhomMau = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    TheTich = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietXuatKho", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChiTietXuatKho_KhoMau_MaKho",
                        column: x => x.MaKho,
                        principalTable: "KhoMau",
                        principalColumn: "MaKho",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PhieuXuatKho",
                columns: table => new
                {
                    MaPhieuXuat = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayXuat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MucDichXuat = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TongSoTui = table.Column<int>(type: "int", nullable: false),
                    TongSoML = table.Column<int>(type: "int", nullable: false),
                    MaNhanVien = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuXuatKho", x => x.MaPhieuXuat);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietXuatKho_MaKho",
                table: "ChiTietXuatKho",
                column: "MaKho");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChiTietXuatKho");

            migrationBuilder.DropTable(
                name: "PhieuXuatKho");
        }
    }
}
