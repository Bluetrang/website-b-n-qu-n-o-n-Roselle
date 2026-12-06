using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class HoaDon
    {
        public int HoaDonId { get; set; }
        public int DonHangId { get; set; }
        public int? NhanVienLapId { get; set; }
        public string SoHoaDon { get; set; } = null!;
        public DateTime NgayLap { get; set; }
        public decimal TongTien { get; set; }
        public string? GhiChu { get; set; }

        public virtual DonHang DonHang { get; set; } = null!;
        public virtual NhanVien? NhanVienLap { get; set; }
    }
}
