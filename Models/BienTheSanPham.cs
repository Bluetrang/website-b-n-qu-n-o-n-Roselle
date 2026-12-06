using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class BienTheSanPham
    {
        public BienTheSanPham()
        {
            ChiTietDonHangs = new HashSet<ChiTietDonHang>();
            ChiTietFlashSales = new HashSet<ChiTietFlashSale>();
            ChiTietGioHangs = new HashSet<ChiTietGioHang>();
            ChiTietPhieuNhaps = new HashSet<ChiTietPhieuNhap>();
        }

        public int BienTheId { get; set; }
        public int SanPhamId { get; set; }
        public int KichCoId { get; set; }
        public int MauSacId { get; set; }
        public string Sku { get; set; } = null!;
        public decimal? GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public int MucCanhBaoTon { get; set; }
        public bool? TrangThai { get; set; }

        public virtual KichCo KichCo { get; set; } = null!;
        public virtual MauSac MauSac { get; set; } = null!;
        public virtual SanPham SanPham { get; set; } = null!;
        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
        public virtual ICollection<ChiTietFlashSale> ChiTietFlashSales { get; set; }
        public virtual ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; }
        public virtual ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
    }
}
