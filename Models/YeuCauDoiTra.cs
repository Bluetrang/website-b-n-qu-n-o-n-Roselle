using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class YeuCauDoiTra
    {
        public int YeuCauDoiTraId { get; set; }
        public int DonHangId { get; set; }
        public int KhachHangId { get; set; }
        public int? NhanVienXuLyId { get; set; }
        public string LoaiYeuCau { get; set; } = null!;
        public string LyDo { get; set; } = null!;
        public string TrangThai { get; set; } = null!;
        public DateTime NgayYeuCau { get; set; }
        public string? GhiChuXuLy { get; set; }

        public virtual DonHang DonHang { get; set; } = null!;
        public virtual KhachHang KhachHang { get; set; } = null!;
        public virtual NhanVien? NhanVienXuLy { get; set; }
    }
}
