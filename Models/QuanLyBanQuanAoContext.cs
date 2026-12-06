using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace QuanLyBanQuanAo.Models
{
    public partial class QuanLyBanQuanAoContext : DbContext
    {
        public QuanLyBanQuanAoContext()
        {
        }

        public QuanLyBanQuanAoContext(DbContextOptions<QuanLyBanQuanAoContext> options)
            : base(options)
        {
        }

        public virtual DbSet<BienTheSanPham> BienTheSanPhams { get; set; } = null!;
        public virtual DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; } = null!;
        public virtual DbSet<ChiTietFlashSale> ChiTietFlashSales { get; set; } = null!;
        public virtual DbSet<ChiTietGioHang> ChiTietGioHangs { get; set; } = null!;
        public virtual DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = null!;
        public virtual DbSet<DanhGiaSanPham> DanhGiaSanPhams { get; set; } = null!;
        public virtual DbSet<DanhMuc> DanhMucs { get; set; } = null!;
        public virtual DbSet<DonHang> DonHangs { get; set; } = null!;
        public virtual DbSet<FlashSale> FlashSales { get; set; } = null!;
        public virtual DbSet<GioHang> GioHangs { get; set; } = null!;
        public virtual DbSet<HoaDon> HoaDons { get; set; } = null!;
        public virtual DbSet<KhachHang> KhachHangs { get; set; } = null!;
        public virtual DbSet<KichCo> KichCos { get; set; } = null!;
        public virtual DbSet<LichSuDiemThuong> LichSuDiemThuongs { get; set; } = null!;
        public virtual DbSet<MauSac> MauSacs { get; set; } = null!;
        public virtual DbSet<NhaCungCap> NhaCungCaps { get; set; } = null!;
        public virtual DbSet<NhanVien> NhanViens { get; set; } = null!;
        public virtual DbSet<PhieuNhap> PhieuNhaps { get; set; } = null!;
        public virtual DbSet<SanPham> SanPhams { get; set; } = null!;
        public virtual DbSet<TaiKhoan> TaiKhoans { get; set; } = null!;
        public virtual DbSet<ThanhToan> ThanhToans { get; set; } = null!;
        public virtual DbSet<ThongBao> ThongBaos { get; set; } = null!;
        public virtual DbSet<VaiTro> VaiTros { get; set; } = null!;
        public virtual DbSet<Voucher> Vouchers { get; set; } = null!;
        public virtual DbSet<YeuCauDoiTra> YeuCauDoiTras { get; set; } = null!;
        public virtual DbSet<YeuThich> YeuThiches { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS01;Database=QuanLyBanQuanAo;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BienTheSanPham>(entity =>
            {
                entity.HasKey(e => e.BienTheId)
                    .HasName("PK__BienTheS__B57086227EEF622D");

                entity.ToTable("BienTheSanPham");

                entity.HasIndex(e => e.SanPhamId, "IX_BienThe_SanPham");

                entity.HasIndex(e => e.SoLuongTon, "IX_BienThe_TonKho");

                entity.HasIndex(e => new { e.SanPhamId, e.KichCoId, e.MauSacId }, "UQ_BienThe_SanPham_Size_Mau")
                    .IsUnique();

                entity.HasIndex(e => e.Sku, "UQ__BienTheS__CA1ECF0DB12FDB5C")
                    .IsUnique();

                entity.Property(e => e.BienTheId).HasColumnName("BienTheID");

                entity.Property(e => e.GiaBan).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.KichCoId).HasColumnName("KichCoID");

                entity.Property(e => e.MauSacId).HasColumnName("MauSacID");

                entity.Property(e => e.MucCanhBaoTon).HasDefaultValueSql("((5))");

                entity.Property(e => e.SanPhamId).HasColumnName("SanPhamID");

                entity.Property(e => e.Sku)
                    .HasMaxLength(80)
                    .HasColumnName("SKU");

                entity.Property(e => e.TrangThai)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.HasOne(d => d.KichCo)
                    .WithMany(p => p.BienTheSanPhams)
                    .HasForeignKey(d => d.KichCoId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_BienThe_KichCo");

                entity.HasOne(d => d.MauSac)
                    .WithMany(p => p.BienTheSanPhams)
                    .HasForeignKey(d => d.MauSacId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_BienThe_MauSac");

                entity.HasOne(d => d.SanPham)
                    .WithMany(p => p.BienTheSanPhams)
                    .HasForeignKey(d => d.SanPhamId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_BienThe_SanPham");
            });

            modelBuilder.Entity<ChiTietDonHang>(entity =>
            {
                entity.ToTable("ChiTietDonHang");

                entity.HasIndex(e => e.DonHangId, "IX_CTDH_DonHang");

                entity.HasIndex(e => new { e.DonHangId, e.BienTheId }, "UQ_CTDH_DonHang_BienThe")
                    .IsUnique();

                entity.Property(e => e.ChiTietDonHangId).HasColumnName("ChiTietDonHangID");

                entity.Property(e => e.BienTheId).HasColumnName("BienTheID");

                entity.Property(e => e.DonGiaLucMua).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.DonHangId).HasColumnName("DonHangID");

                entity.Property(e => e.KichCoLucMua).HasMaxLength(30);

                entity.Property(e => e.MauSacLucMua).HasMaxLength(50);

                entity.Property(e => e.SkulucMua)
                    .HasMaxLength(80)
                    .HasColumnName("SKULucMua");

                entity.Property(e => e.TenSanPhamLucMua).HasMaxLength(200);

                entity.HasOne(d => d.BienThe)
                    .WithMany(p => p.ChiTietDonHangs)
                    .HasForeignKey(d => d.BienTheId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CTDH_BienThe");

                entity.HasOne(d => d.DonHang)
                    .WithMany(p => p.ChiTietDonHangs)
                    .HasForeignKey(d => d.DonHangId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CTDH_DonHang");
            });

            modelBuilder.Entity<ChiTietFlashSale>(entity =>
            {
                entity.ToTable("ChiTietFlashSale");

                entity.HasIndex(e => new { e.FlashSaleId, e.BienTheId }, "UQ_CTFLS_FlashSale_BienThe")
                    .IsUnique();

                entity.Property(e => e.ChiTietFlashSaleId).HasColumnName("ChiTietFlashSaleID");

                entity.Property(e => e.BienTheId).HasColumnName("BienTheID");

                entity.Property(e => e.FlashSaleId).HasColumnName("FlashSaleID");

                entity.Property(e => e.GiaFlashSale).HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.BienThe)
                    .WithMany(p => p.ChiTietFlashSales)
                    .HasForeignKey(d => d.BienTheId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CTFLS_BienThe");

                entity.HasOne(d => d.FlashSale)
                    .WithMany(p => p.ChiTietFlashSales)
                    .HasForeignKey(d => d.FlashSaleId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CTFLS_FlashSale");
            });

            modelBuilder.Entity<ChiTietGioHang>(entity =>
            {
                entity.ToTable("ChiTietGioHang");

                entity.HasIndex(e => new { e.GioHangId, e.BienTheId }, "UQ_CTGioHang_GioHang_BienThe")
                    .IsUnique();

                entity.Property(e => e.ChiTietGioHangId).HasColumnName("ChiTietGioHangID");

                entity.Property(e => e.BienTheId).HasColumnName("BienTheID");

                entity.Property(e => e.GioHangId).HasColumnName("GioHangID");

                entity.Property(e => e.NgayThem)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.HasOne(d => d.BienThe)
                    .WithMany(p => p.ChiTietGioHangs)
                    .HasForeignKey(d => d.BienTheId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CTGioHang_BienThe");

                entity.HasOne(d => d.GioHang)
                    .WithMany(p => p.ChiTietGioHangs)
                    .HasForeignKey(d => d.GioHangId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CTGioHang_GioHang");
            });

            modelBuilder.Entity<ChiTietPhieuNhap>(entity =>
            {
                entity.ToTable("ChiTietPhieuNhap");

                entity.HasIndex(e => new { e.PhieuNhapId, e.BienTheId }, "UQ_CTPN_PhieuNhap_BienThe")
                    .IsUnique();

                entity.Property(e => e.ChiTietPhieuNhapId).HasColumnName("ChiTietPhieuNhapID");

                entity.Property(e => e.BienTheId).HasColumnName("BienTheID");

                entity.Property(e => e.DonGiaNhap).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PhieuNhapId).HasColumnName("PhieuNhapID");

                entity.HasOne(d => d.BienThe)
                    .WithMany(p => p.ChiTietPhieuNhaps)
                    .HasForeignKey(d => d.BienTheId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CTPN_BienThe");

                entity.HasOne(d => d.PhieuNhap)
                    .WithMany(p => p.ChiTietPhieuNhaps)
                    .HasForeignKey(d => d.PhieuNhapId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CTPN_PhieuNhap");
            });

            modelBuilder.Entity<DanhGiaSanPham>(entity =>
            {
                entity.HasKey(e => e.DanhGiaId)
                    .HasName("PK__DanhGiaS__52C0CA25CD1F1ECD");

                entity.ToTable("DanhGiaSanPham");

                entity.HasIndex(e => new { e.SanPhamId, e.TrangThai }, "IX_DanhGia_SanPham_TrangThai");

                entity.Property(e => e.DanhGiaId).HasColumnName("DanhGiaID");

                entity.Property(e => e.DonHangId).HasColumnName("DonHangID");

                entity.Property(e => e.KhachHangId).HasColumnName("KhachHangID");

                entity.Property(e => e.NgayDanhGia)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.NoiDung).HasMaxLength(1000);

                entity.Property(e => e.SanPhamId).HasColumnName("SanPhamID");

                entity.Property(e => e.TrangThai)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("(N'HienThi')");

                entity.HasOne(d => d.DonHang)
                    .WithMany(p => p.DanhGiaSanPhams)
                    .HasForeignKey(d => d.DonHangId)
                    .HasConstraintName("FK_DanhGia_DonHang");

                entity.HasOne(d => d.KhachHang)
                    .WithMany(p => p.DanhGiaSanPhams)
                    .HasForeignKey(d => d.KhachHangId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DanhGia_KhachHang");

                entity.HasOne(d => d.SanPham)
                    .WithMany(p => p.DanhGiaSanPhams)
                    .HasForeignKey(d => d.SanPhamId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DanhGia_SanPham");
            });

            modelBuilder.Entity<DanhMuc>(entity =>
            {
                entity.ToTable("DanhMuc");

                entity.HasIndex(e => e.TenDanhMuc, "UQ__DanhMuc__650CAE4ED9158E2B")
                    .IsUnique();

                entity.Property(e => e.DanhMucId).HasColumnName("DanhMucID");

                entity.Property(e => e.MoTa).HasMaxLength(500);

                entity.Property(e => e.TenDanhMuc).HasMaxLength(100);

                entity.Property(e => e.TrangThai)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<DonHang>(entity =>
            {
                entity.ToTable("DonHang");

                entity.HasIndex(e => new { e.KhachHangId, e.NgayDat }, "IX_DonHang_KhachHang_NgayDat");

                entity.HasIndex(e => new { e.TrangThaiDonHang, e.TrangThaiThanhToan }, "IX_DonHang_TrangThai");

                entity.HasIndex(e => e.MaDonHang, "UQ__DonHang__129584ACE8B58B37")
                    .IsUnique();

                entity.Property(e => e.DonHangId).HasColumnName("DonHangID");

                entity.Property(e => e.DiaChiNhan).HasMaxLength(400);

                entity.Property(e => e.GhiChu).HasMaxLength(500);

                entity.Property(e => e.HoTenNguoiNhan).HasMaxLength(150);

                entity.Property(e => e.KhachHangId).HasColumnName("KhachHangID");

                entity.Property(e => e.MaDonHang).HasMaxLength(30);

                entity.Property(e => e.NgayDat)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.NhanVienXuLyId).HasColumnName("NhanVienXuLyID");

                entity.Property(e => e.PhiVanChuyen).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PhuongThucThanhToan).HasMaxLength(30);

                entity.Property(e => e.SoDienThoaiNhan)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.TienGiam).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.TienHang).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.TongTien).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.TrangThaiDonHang)
                    .HasMaxLength(30)
                    .HasDefaultValueSql("(N'ChoXacNhan')");

                entity.Property(e => e.TrangThaiThanhToan)
                    .HasMaxLength(30)
                    .HasDefaultValueSql("(N'ChuaThanhToan')");

                entity.Property(e => e.VoucherId).HasColumnName("VoucherID");

                entity.HasOne(d => d.KhachHang)
                    .WithMany(p => p.DonHangs)
                    .HasForeignKey(d => d.KhachHangId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DonHang_KhachHang");

                entity.HasOne(d => d.NhanVienXuLy)
                    .WithMany(p => p.DonHangs)
                    .HasForeignKey(d => d.NhanVienXuLyId)
                    .HasConstraintName("FK_DonHang_NhanVien");

                entity.HasOne(d => d.Voucher)
                    .WithMany(p => p.DonHangs)
                    .HasForeignKey(d => d.VoucherId)
                    .HasConstraintName("FK_DonHang_Voucher");
            });

            modelBuilder.Entity<FlashSale>(entity =>
            {
                entity.ToTable("FlashSale");

                entity.Property(e => e.FlashSaleId).HasColumnName("FlashSaleID");

                entity.Property(e => e.NgayBatDau).HasPrecision(0);

                entity.Property(e => e.NgayKetThuc).HasPrecision(0);

                entity.Property(e => e.TenChuongTrinh).HasMaxLength(150);

                entity.Property(e => e.TrangThai)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<GioHang>(entity =>
            {
                entity.ToTable("GioHang");

                entity.HasIndex(e => e.KhachHangId, "UQ__GioHang__880F211A637F7F87")
                    .IsUnique();

                entity.Property(e => e.GioHangId).HasColumnName("GioHangID");

                entity.Property(e => e.KhachHangId).HasColumnName("KhachHangID");

                entity.Property(e => e.NgayCapNhat)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.NgayTao)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.HasOne(d => d.KhachHang)
                    .WithOne(p => p.GioHang)
                    .HasForeignKey<GioHang>(d => d.KhachHangId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_GioHang_KhachHang");
            });

            modelBuilder.Entity<HoaDon>(entity =>
            {
                entity.ToTable("HoaDon");

                entity.HasIndex(e => e.SoHoaDon, "UQ__HoaDon__012E9E5323306226")
                    .IsUnique();

                entity.HasIndex(e => e.DonHangId, "UQ__HoaDon__D159F4DF1BA93F72")
                    .IsUnique();

                entity.Property(e => e.HoaDonId).HasColumnName("HoaDonID");

                entity.Property(e => e.DonHangId).HasColumnName("DonHangID");

                entity.Property(e => e.GhiChu).HasMaxLength(300);

                entity.Property(e => e.NgayLap)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.NhanVienLapId).HasColumnName("NhanVienLapID");

                entity.Property(e => e.SoHoaDon).HasMaxLength(50);

                entity.Property(e => e.TongTien).HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.DonHang)
                    .WithOne(p => p.HoaDon)
                    .HasForeignKey<HoaDon>(d => d.DonHangId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_HoaDon_DonHang");

                entity.HasOne(d => d.NhanVienLap)
                    .WithMany(p => p.HoaDons)
                    .HasForeignKey(d => d.NhanVienLapId)
                    .HasConstraintName("FK_HoaDon_NhanVien");
            });

            modelBuilder.Entity<KhachHang>(entity =>
            {
                entity.ToTable("KhachHang");

                entity.HasIndex(e => e.TaiKhoanId, "UQ__KhachHan__9A124B64E742FE3C")
                    .IsUnique();

                entity.Property(e => e.KhachHangId).HasColumnName("KhachHangID");

                entity.Property(e => e.DiaChi).HasMaxLength(300);

                entity.Property(e => e.HoTen).HasMaxLength(150);

                entity.Property(e => e.NgayDangKy)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.NgaySinh).HasColumnType("date");

                entity.Property(e => e.SoDienThoai)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");

                entity.HasOne(d => d.TaiKhoan)
                    .WithOne(p => p.KhachHang)
                    .HasForeignKey<KhachHang>(d => d.TaiKhoanId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_KhachHang_TaiKhoan");
            });

            modelBuilder.Entity<KichCo>(entity =>
            {
                entity.ToTable("KichCo");

                entity.HasIndex(e => e.TenKichCo, "UQ__KichCo__01CD3C214A1ED466")
                    .IsUnique();

                entity.Property(e => e.KichCoId).HasColumnName("KichCoID");

                entity.Property(e => e.MoTa).HasMaxLength(200);

                entity.Property(e => e.TenKichCo).HasMaxLength(30);
            });

            modelBuilder.Entity<LichSuDiemThuong>(entity =>
            {
                entity.HasKey(e => e.LichSuDiemId)
                    .HasName("PK__LichSuDi__B2B573F762E70D4E");

                entity.ToTable("LichSuDiemThuong");

                entity.Property(e => e.LichSuDiemId).HasColumnName("LichSuDiemID");

                entity.Property(e => e.DonHangId).HasColumnName("DonHangID");

                entity.Property(e => e.KhachHangId).HasColumnName("KhachHangID");

                entity.Property(e => e.LyDo).HasMaxLength(250);

                entity.Property(e => e.NgayPhatSinh)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.HasOne(d => d.DonHang)
                    .WithMany(p => p.LichSuDiemThuongs)
                    .HasForeignKey(d => d.DonHangId)
                    .HasConstraintName("FK_Diem_DonHang");

                entity.HasOne(d => d.KhachHang)
                    .WithMany(p => p.LichSuDiemThuongs)
                    .HasForeignKey(d => d.KhachHangId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Diem_KhachHang");
            });

            modelBuilder.Entity<MauSac>(entity =>
            {
                entity.ToTable("MauSac");

                entity.HasIndex(e => e.TenMau, "UQ__MauSac__332F6A9103E57D76")
                    .IsUnique();

                entity.Property(e => e.MauSacId).HasColumnName("MauSacID");

                entity.Property(e => e.MaMauHex)
                    .HasMaxLength(7)
                    .IsUnicode(false);

                entity.Property(e => e.TenMau).HasMaxLength(50);
            });

            modelBuilder.Entity<NhaCungCap>(entity =>
            {
                entity.ToTable("NhaCungCap");

                entity.Property(e => e.NhaCungCapId).HasColumnName("NhaCungCapID");

                entity.Property(e => e.DiaChi).HasMaxLength(300);

                entity.Property(e => e.Email).HasMaxLength(255);

                entity.Property(e => e.SoDienThoai)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.TenNhaCungCap).HasMaxLength(200);

                entity.Property(e => e.TrangThai)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<NhanVien>(entity =>
            {
                entity.ToTable("NhanVien");

                entity.HasIndex(e => e.TaiKhoanId, "UQ__NhanVien__9A124B641B216FD0")
                    .IsUnique();

                entity.Property(e => e.NhanVienId).HasColumnName("NhanVienID");

                entity.Property(e => e.ChucVu).HasMaxLength(80);

                entity.Property(e => e.GioiTinh).HasMaxLength(20);

                entity.Property(e => e.HoTen).HasMaxLength(150);

                entity.Property(e => e.NgayVaoLam).HasColumnType("date");

                entity.Property(e => e.SoDienThoai)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");

                entity.Property(e => e.TrangThai)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("(N'DangLam')");

                entity.HasOne(d => d.TaiKhoan)
                    .WithOne(p => p.NhanVien)
                    .HasForeignKey<NhanVien>(d => d.TaiKhoanId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_NhanVien_TaiKhoan");
            });

            modelBuilder.Entity<PhieuNhap>(entity =>
            {
                entity.ToTable("PhieuNhap");

                entity.HasIndex(e => e.NgayNhap, "IX_PhieuNhap_NgayNhap");

                entity.Property(e => e.PhieuNhapId).HasColumnName("PhieuNhapID");

                entity.Property(e => e.GhiChu).HasMaxLength(500);

                entity.Property(e => e.NgayNhap)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.NhaCungCapId).HasColumnName("NhaCungCapID");

                entity.Property(e => e.NhanVienLapId).HasColumnName("NhanVienLapID");

                entity.Property(e => e.TrangThai)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("(N'NhapNhap')");

                entity.HasOne(d => d.NhaCungCap)
                    .WithMany(p => p.PhieuNhaps)
                    .HasForeignKey(d => d.NhaCungCapId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PhieuNhap_NhaCungCap");

                entity.HasOne(d => d.NhanVienLap)
                    .WithMany(p => p.PhieuNhaps)
                    .HasForeignKey(d => d.NhanVienLapId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PhieuNhap_NhanVien");
            });

            modelBuilder.Entity<SanPham>(entity =>
            {
                entity.ToTable("SanPham");

                entity.HasIndex(e => new { e.DanhMucId, e.TrangThai }, "IX_SanPham_DanhMuc_TrangThai");

                entity.Property(e => e.SanPhamId).HasColumnName("SanPhamID");

                entity.Property(e => e.DanhMucId).HasColumnName("DanhMucID");

                entity.Property(e => e.GiaNiemYet).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.HinhAnhChinh).HasMaxLength(500);

                entity.Property(e => e.HuongDanSize).HasMaxLength(1000);

                entity.Property(e => e.NgayTao)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.TenSanPham).HasMaxLength(200);

                entity.Property(e => e.TrangThai)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("(N'DangBan')");

                entity.HasOne(d => d.DanhMuc)
                    .WithMany(p => p.SanPhams)
                    .HasForeignKey(d => d.DanhMucId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_SanPham_DanhMuc");
            });

            modelBuilder.Entity<TaiKhoan>(entity =>
            {
                entity.ToTable("TaiKhoan");

                entity.HasIndex(e => e.TenDangNhap, "UQ__TaiKhoan__55F68FC04C0191AD")
                    .IsUnique();

                entity.HasIndex(e => e.Email, "UQ__TaiKhoan__A9D1053483B7609E")
                    .IsUnique();

                entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");

                entity.Property(e => e.Email).HasMaxLength(255);

                entity.Property(e => e.MatKhauHash).HasMaxLength(255);

                entity.Property(e => e.NgayTao)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.TenDangNhap).HasMaxLength(100);

                entity.Property(e => e.TrangThai)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("(N'HoatDong')");

                entity.Property(e => e.VaiTroId).HasColumnName("VaiTroID");

                entity.HasOne(d => d.VaiTro)
                    .WithMany(p => p.TaiKhoans)
                    .HasForeignKey(d => d.VaiTroId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TaiKhoan_VaiTro");
            });

            modelBuilder.Entity<ThanhToan>(entity =>
            {
                entity.ToTable("ThanhToan");

                entity.Property(e => e.ThanhToanId).HasColumnName("ThanhToanID");

                entity.Property(e => e.CongThanhToan).HasMaxLength(30);

                entity.Property(e => e.DonHangId).HasColumnName("DonHangID");

                entity.Property(e => e.MaGiaoDich).HasMaxLength(150);

                entity.Property(e => e.SoTien).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.ThoiGianThanhToan).HasPrecision(0);

                entity.Property(e => e.TrangThai)
                    .HasMaxLength(30)
                    .HasDefaultValueSql("(N'KhoiTao')");

                entity.HasOne(d => d.DonHang)
                    .WithMany(p => p.ThanhToans)
                    .HasForeignKey(d => d.DonHangId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ThanhToan_DonHang");
            });

            modelBuilder.Entity<ThongBao>(entity =>
            {
                entity.ToTable("ThongBao");

                entity.HasIndex(e => new { e.TaiKhoanId, e.DaDoc }, "IX_ThongBao_TaiKhoan_DaDoc");

                entity.Property(e => e.ThongBaoId).HasColumnName("ThongBaoID");

                entity.Property(e => e.DonHangId).HasColumnName("DonHangID");

                entity.Property(e => e.NgayTao)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.NoiDung).HasMaxLength(1000);

                entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");

                entity.Property(e => e.TieuDe).HasMaxLength(200);

                entity.HasOne(d => d.DonHang)
                    .WithMany(p => p.ThongBaos)
                    .HasForeignKey(d => d.DonHangId)
                    .HasConstraintName("FK_ThongBao_DonHang");

                entity.HasOne(d => d.TaiKhoan)
                    .WithMany(p => p.ThongBaos)
                    .HasForeignKey(d => d.TaiKhoanId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ThongBao_TaiKhoan");
            });

            modelBuilder.Entity<VaiTro>(entity =>
            {
                entity.ToTable("VaiTro");

                entity.HasIndex(e => e.TenVaiTro, "UQ__VaiTro__1DA5581401B3DAD2")
                    .IsUnique();

                entity.Property(e => e.VaiTroId).HasColumnName("VaiTroID");

                entity.Property(e => e.MoTa).HasMaxLength(250);

                entity.Property(e => e.TenVaiTro).HasMaxLength(50);
            });

            modelBuilder.Entity<Voucher>(entity =>
            {
                entity.ToTable("Voucher");

                entity.HasIndex(e => e.MaVoucher, "UQ__Voucher__0AAC5B10F48CD139")
                    .IsUnique();

                entity.Property(e => e.VoucherId).HasColumnName("VoucherID");

                entity.Property(e => e.DonToiThieu).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.GiaTriGiam).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.GiamToiDa).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.LoaiGiamGia).HasMaxLength(10);

                entity.Property(e => e.MaVoucher).HasMaxLength(50);

                entity.Property(e => e.NgayBatDau).HasPrecision(0);

                entity.Property(e => e.NgayKetThuc).HasPrecision(0);

                entity.Property(e => e.TenVoucher).HasMaxLength(150);

                entity.Property(e => e.TrangThai)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<YeuCauDoiTra>(entity =>
            {
                entity.ToTable("YeuCauDoiTra");

                entity.Property(e => e.YeuCauDoiTraId).HasColumnName("YeuCauDoiTraID");

                entity.Property(e => e.DonHangId).HasColumnName("DonHangID");

                entity.Property(e => e.GhiChuXuLy).HasMaxLength(500);

                entity.Property(e => e.KhachHangId).HasColumnName("KhachHangID");

                entity.Property(e => e.LoaiYeuCau).HasMaxLength(20);

                entity.Property(e => e.LyDo).HasMaxLength(500);

                entity.Property(e => e.NgayYeuCau)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.NhanVienXuLyId).HasColumnName("NhanVienXuLyID");

                entity.Property(e => e.TrangThai)
                    .HasMaxLength(25)
                    .HasDefaultValueSql("(N'ChoDuyet')");

                entity.HasOne(d => d.DonHang)
                    .WithMany(p => p.YeuCauDoiTras)
                    .HasForeignKey(d => d.DonHangId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DoiTra_DonHang");

                entity.HasOne(d => d.KhachHang)
                    .WithMany(p => p.YeuCauDoiTras)
                    .HasForeignKey(d => d.KhachHangId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DoiTra_KhachHang");

                entity.HasOne(d => d.NhanVienXuLy)
                    .WithMany(p => p.YeuCauDoiTras)
                    .HasForeignKey(d => d.NhanVienXuLyId)
                    .HasConstraintName("FK_DoiTra_NhanVien");
            });

            modelBuilder.Entity<YeuThich>(entity =>
            {
                entity.ToTable("YeuThich");

                entity.HasIndex(e => new { e.KhachHangId, e.SanPhamId }, "UQ_YeuThich_Khach_SanPham")
                    .IsUnique();

                entity.Property(e => e.YeuThichId).HasColumnName("YeuThichID");

                entity.Property(e => e.KhachHangId).HasColumnName("KhachHangID");

                entity.Property(e => e.NgayThem)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.SanPhamId).HasColumnName("SanPhamID");

                entity.HasOne(d => d.KhachHang)
                    .WithMany(p => p.YeuThiches)
                    .HasForeignKey(d => d.KhachHangId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_YeuThich_KhachHang");

                entity.HasOne(d => d.SanPham)
                    .WithMany(p => p.YeuThiches)
                    .HasForeignKey(d => d.SanPhamId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_YeuThich_SanPham");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
