using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class KhachHang
    {
        public KhachHang()
        {
            DanhGiaSanPhams = new HashSet<DanhGiaSanPham>();
            DonHangs = new HashSet<DonHang>();
            LichSuDiemThuongs = new HashSet<LichSuDiemThuong>();
            YeuCauDoiTras = new HashSet<YeuCauDoiTra>();
            YeuThiches = new HashSet<YeuThich>();
        }

        public int KhachHangId { get; set; }
        public int TaiKhoanId { get; set; }
        public string HoTen { get; set; } = null!;
        public string? SoDienThoai { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string? DiaChi { get; set; }
        public int DiemTichLuy { get; set; }
        public DateTime NgayDangKy { get; set; }

        public virtual TaiKhoan TaiKhoan { get; set; } = null!;
        public virtual GioHang GioHang { get; set; } = null!;
        public virtual ICollection<DanhGiaSanPham> DanhGiaSanPhams { get; set; }
        public virtual ICollection<DonHang> DonHangs { get; set; }
        public virtual ICollection<LichSuDiemThuong> LichSuDiemThuongs { get; set; }
        public virtual ICollection<YeuCauDoiTra> YeuCauDoiTras { get; set; }
        public virtual ICollection<YeuThich> YeuThiches { get; set; }
    }
}
