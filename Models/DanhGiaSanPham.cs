using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class DanhGiaSanPham
    {
        public int DanhGiaId { get; set; }
        public int KhachHangId { get; set; }
        public int SanPhamId { get; set; }
        public int? DonHangId { get; set; }
        public byte SoSao { get; set; }
        public string? NoiDung { get; set; }
        public DateTime NgayDanhGia { get; set; }
        public string TrangThai { get; set; } = null!;

        public virtual DonHang? DonHang { get; set; }
        public virtual KhachHang KhachHang { get; set; } = null!;
        public virtual SanPham SanPham { get; set; } = null!;
    }
}
