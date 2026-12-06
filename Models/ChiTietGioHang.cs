using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class ChiTietGioHang
    {
        public int ChiTietGioHangId { get; set; }
        public int GioHangId { get; set; }
        public int BienTheId { get; set; }
        public int SoLuong { get; set; }
        public DateTime NgayThem { get; set; }

        public virtual BienTheSanPham BienThe { get; set; } = null!;
        public virtual GioHang GioHang { get; set; } = null!;
    }
}
