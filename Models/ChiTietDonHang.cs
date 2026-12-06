using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class ChiTietDonHang
    {
        public int ChiTietDonHangId { get; set; }
        public int DonHangId { get; set; }
        public int BienTheId { get; set; }
        public string TenSanPhamLucMua { get; set; } = null!;
        public string SkulucMua { get; set; } = null!;
        public string KichCoLucMua { get; set; } = null!;
        public string MauSacLucMua { get; set; } = null!;
        public int SoLuong { get; set; }
        public decimal DonGiaLucMua { get; set; }

        public virtual BienTheSanPham BienThe { get; set; } = null!;
        public virtual DonHang DonHang { get; set; } = null!;
    }
}
