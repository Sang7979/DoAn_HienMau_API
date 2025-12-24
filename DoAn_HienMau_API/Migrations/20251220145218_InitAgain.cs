using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAn_HienMau_API.Migrations
{
    /// <inheritdoc />
    public partial class InitAgain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Admin",
                columns: table => new
                {
                    MaAdmin = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TenDangNhap = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admin", x => x.MaAdmin);
                });

            migrationBuilder.CreateTable(
                name: "DiemHienMau",
                columns: table => new
                {
                    MaDiem = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDiem = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Tinh = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Huyen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiemHienMau", x => x.MaDiem);
                });

            migrationBuilder.CreateTable(
                name: "NguoiHienMau",
                columns: table => new
                {
                    MaNguoiHienMau = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CCCD = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TenDangNhap = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    NhomMau = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    SoLanHien = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiHienMau", x => x.MaNguoiHienMau);
                });

            migrationBuilder.CreateTable(
                name: "NhanVien",
                columns: table => new
                {
                    MaNhanVien = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CCCD = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TenDangNhap = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SoDienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ViTriCongTac = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhanVien", x => x.MaNhanVien);
                });

            migrationBuilder.CreateTable(
                name: "ThongBao",
                columns: table => new
                {
                    MaThongBao = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNguoiHienMau = table.Column<int>(type: "int", nullable: false),
                    MaDangKy = table.Column<int>(type: "int", nullable: true),
                    TieuDe = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Loai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ThoiGian = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DaDoc = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThongBao", x => x.MaThongBao);
                });

            migrationBuilder.CreateTable(
                name: "LichHienMau",
                columns: table => new
                {
                    MaLich = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TieuDe = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    BenhVien = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DiaDiem = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NgayHien = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThuTrongTuan = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ThoiGianBatDau = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ThoiGianKetThuc = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    SoLuongToiDa = table.Column<int>(type: "int", nullable: false),
                    SoLuongDaDangKy = table.Column<int>(type: "int", nullable: false),
                    LoaiHienMau = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VaiTro = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DiemHienMauMaDiem = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichHienMau", x => x.MaLich);
                    table.ForeignKey(
                        name: "FK_LichHienMau_DiemHienMau_DiemHienMauMaDiem",
                        column: x => x.DiemHienMauMaDiem,
                        principalTable: "DiemHienMau",
                        principalColumn: "MaDiem");
                });

            migrationBuilder.CreateTable(
                name: "DangKyHienMau",
                columns: table => new
                {
                    MaDangKy = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNguoiHienMau = table.Column<int>(type: "int", nullable: false),
                    MaLichHienMau = table.Column<int>(type: "int", nullable: false),
                    NgayDangKy = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NgheNghiep = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CongTy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThoiGianLayMau = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DaTungHienMau = table.Column<bool>(type: "bit", nullable: false),
                    NgayHienGanNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MacBenh = table.Column<bool>(type: "bit", nullable: false),
                    NghienRuou = table.Column<bool>(type: "bit", nullable: false),
                    PhauThuat = table.Column<bool>(type: "bit", nullable: false),
                    ChichNguaDai = table.Column<bool>(type: "bit", nullable: false),
                    SutCan = table.Column<bool>(type: "bit", nullable: false),
                    XamMinh = table.Column<bool>(type: "bit", nullable: false),
                    QuanHeNguyCo = table.Column<bool>(type: "bit", nullable: false),
                    SotPhatBan = table.Column<bool>(type: "bit", nullable: false),
                    ChichNguaGanB = table.Column<bool>(type: "bit", nullable: false),
                    CamLanh = table.Column<bool>(type: "bit", nullable: false),
                    DungThuoc = table.Column<bool>(type: "bit", nullable: false),
                    ChichNguaUonVan = table.Column<bool>(type: "bit", nullable: false),
                    TanTat = table.Column<bool>(type: "bit", nullable: false),
                    TrangThaiLayMau = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LuongMauDaHien = table.Column<int>(type: "int", nullable: true),
                    DatXetNghiem = table.Column<bool>(type: "bit", nullable: true),
                    NhomMau = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HIV = table.Column<bool>(type: "bit", nullable: true),
                    HBsAg = table.Column<bool>(type: "bit", nullable: true),
                    HCV = table.Column<bool>(type: "bit", nullable: true),
                    GiangMai = table.Column<bool>(type: "bit", nullable: true),
                    NgayDuyet = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayTuChoi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayHuy = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayDiemDanh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayLayMau = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayHienMau = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DaNhapKho = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DangKyHienMau", x => x.MaDangKy);
                    table.ForeignKey(
                        name: "FK_DangKyHienMau_LichHienMau_MaLichHienMau",
                        column: x => x.MaLichHienMau,
                        principalTable: "LichHienMau",
                        principalColumn: "MaLich",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DangKyHienMau_NguoiHienMau_MaNguoiHienMau",
                        column: x => x.MaNguoiHienMau,
                        principalTable: "NguoiHienMau",
                        principalColumn: "MaNguoiHienMau",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PhanCong",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaLich = table.Column<int>(type: "int", nullable: false),
                    MaNhanVien = table.Column<int>(type: "int", nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhanCong", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhanCong_LichHienMau_MaLich",
                        column: x => x.MaLich,
                        principalTable: "LichHienMau",
                        principalColumn: "MaLich",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PhanCong_NhanVien_MaNhanVien",
                        column: x => x.MaNhanVien,
                        principalTable: "NhanVien",
                        principalColumn: "MaNhanVien",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KhoMau",
                columns: table => new
                {
                    MaKho = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaDangKy = table.Column<int>(type: "int", nullable: false),
                    NhomMau = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    TheTich = table.Column<int>(type: "int", nullable: false),
                    NgayNhapKho = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HanSuDung = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhoMau", x => x.MaKho);
                    table.ForeignKey(
                        name: "FK_KhoMau_DangKyHienMau_MaDangKy",
                        column: x => x.MaDangKy,
                        principalTable: "DangKyHienMau",
                        principalColumn: "MaDangKy",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DangKyHienMau_MaLichHienMau",
                table: "DangKyHienMau",
                column: "MaLichHienMau");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyHienMau_MaNguoiHienMau",
                table: "DangKyHienMau",
                column: "MaNguoiHienMau");

            migrationBuilder.CreateIndex(
                name: "IX_KhoMau_MaDangKy",
                table: "KhoMau",
                column: "MaDangKy");

            migrationBuilder.CreateIndex(
                name: "IX_LichHienMau_DiemHienMauMaDiem",
                table: "LichHienMau",
                column: "DiemHienMauMaDiem");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCong_MaLich",
                table: "PhanCong",
                column: "MaLich");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCong_MaNhanVien",
                table: "PhanCong",
                column: "MaNhanVien");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admin");

            migrationBuilder.DropTable(
                name: "KhoMau");

            migrationBuilder.DropTable(
                name: "PhanCong");

            migrationBuilder.DropTable(
                name: "ThongBao");

            migrationBuilder.DropTable(
                name: "DangKyHienMau");

            migrationBuilder.DropTable(
                name: "NhanVien");

            migrationBuilder.DropTable(
                name: "LichHienMau");

            migrationBuilder.DropTable(
                name: "NguoiHienMau");

            migrationBuilder.DropTable(
                name: "DiemHienMau");
        }
    }
}
