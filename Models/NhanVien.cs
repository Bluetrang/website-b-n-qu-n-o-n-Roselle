using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class NhanVien
    {
        public NhanVien()
        {
            DonHangs = new HashSet<DonHang>();
            HoaDons = new HashSet<HoaDon>();
            PhieuNhaps = new HashSet<PhieuNhap>();
            YeuCauDoiTras = new HashSet<YeuCauDoiTra>();
        }

        public int NhanVienId { get; set; }
        public int TaiKhoanId { get; set; }
        public string HoTen { get; set; } = null!;
        public string ChucVu { get; set; } = null!;
        public string? GioiTinh { get; set; }
        public string? SoDienThoai { get; set; }
        public DateTime? NgayVaoLam { get; set; }
        public string TrangThai { get; set; } = null!;

        public virtual TaiKhoan TaiKhoan { get; set; } = null!;
        public virtual ICollection<DonHang> DonHangs { get; set; }
        public virtual ICollection<HoaDon> HoaDons { get; set; }
        public virtual ICollection<PhieuNhap> PhieuNhaps { get; set; }
        public virtual ICollection<YeuCauDoiTra> YeuCauDoiTras { get; set; }
    }
}
