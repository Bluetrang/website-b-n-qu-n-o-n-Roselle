using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class ChiTietPhieuNhap
    {
        public int ChiTietPhieuNhapId { get; set; }
        public int PhieuNhapId { get; set; }
        public int BienTheId { get; set; }
        public int SoLuongNhap { get; set; }
        public decimal DonGiaNhap { get; set; }

        public virtual BienTheSanPham BienThe { get; set; } = null!;
        public virtual PhieuNhap PhieuNhap { get; set; } = null!;
    }
}
