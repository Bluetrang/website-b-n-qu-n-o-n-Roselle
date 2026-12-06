using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class ThanhToan
    {
        public int ThanhToanId { get; set; }
        public int DonHangId { get; set; }
        public string? MaGiaoDich { get; set; }
        public string CongThanhToan { get; set; } = null!;
        public decimal SoTien { get; set; }
        public string TrangThai { get; set; } = null!;
        public DateTime? ThoiGianThanhToan { get; set; }
        public string? DuLieuPhanHoi { get; set; }

        public virtual DonHang DonHang { get; set; } = null!;
    }
}
