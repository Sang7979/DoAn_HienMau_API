using Microsoft.EntityFrameworkCore;
using DoAn_HienMau_API.Models;

namespace DoAn_HienMau_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ======================= BẢNG ===========================
        public DbSet<Admin> Admin { get; set; }
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<NguoiHienMau> NguoiHienMau { get; set; }

        public DbSet<DiemHienMau> DiemHienMau { get; set; }
        public DbSet<LichHienMau> LichHienMau { get; set; }
        public DbSet<DangKyHienMau> DangKyHienMau { get; set; }
        public DbSet<ThongBao> ThongBao { get; set; }
        public DbSet<KhoMau> KhoMau { get; set; }
        public DbSet<PhieuXuatKho> PhieuXuatKho { get; set; }
        public DbSet<ChiTietXuatKho> ChiTietXuatKho { get; set; }
        public DbSet<TinTuc> TinTucs { get; set; }
        






        // 🔥 BẢNG PHÂN CÔNG NHÂN VIÊN MỚI
        public DbSet<PhanCong> PhanCongs { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ========================= TÊN BẢNG ===========================
            modelBuilder.Entity<Admin>().ToTable("Admin");
            modelBuilder.Entity<NhanVien>().ToTable("NhanVien");
            modelBuilder.Entity<NguoiHienMau>().ToTable("NguoiHienMau");

            modelBuilder.Entity<DiemHienMau>().ToTable("DiemHienMau");
            modelBuilder.Entity<LichHienMau>().ToTable("LichHienMau");
            modelBuilder.Entity<DangKyHienMau>().ToTable("DangKyHienMau");
            modelBuilder.Entity<PhanCong>().ToTable("PhanCong");


            // ======================================================
            // 🔥 QUAN HỆ LỊCH – ĐĂNG KÝ (1-n)
            // ======================================================
            modelBuilder.Entity<DangKyHienMau>()
                .HasOne(d => d.LichHienMau)
                .WithMany(l => l.DangKyHienMaus)
                .HasForeignKey(d => d.MaLichHienMau)
                .OnDelete(DeleteBehavior.Cascade);

            // ======================================================
            // 🔥 QUAN HỆ NGƯỜI HIẾN MÁU – ĐĂNG KÝ (1-n)
            // ======================================================
            modelBuilder.Entity<DangKyHienMau>()
                .HasOne(d => d.NguoiHienMau)
                .WithMany(u => u.DangKyHienMaus)
                .HasForeignKey(d => d.MaNguoiHienMau)
                .OnDelete(DeleteBehavior.Cascade);

            // ======================================================
            // 🔥 QUAN HỆ LỊCH – PHÂN CÔNG (1-n)
            // ======================================================
            modelBuilder.Entity<PhanCong>()
                .HasOne(pc => pc.LichHienMau)
                .WithMany(l => l.PhanCongs)
                .HasForeignKey(pc => pc.MaLich)
                .OnDelete(DeleteBehavior.Cascade);

            // ======================================================
            // 🔥 QUAN HỆ NHÂN VIÊN – PHÂN CÔNG (1-n)
            // ======================================================
            modelBuilder.Entity<PhanCong>()
                .HasOne(pc => pc.NhanVien)
                .WithMany()
                .HasForeignKey(pc => pc.MaNhanVien)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
