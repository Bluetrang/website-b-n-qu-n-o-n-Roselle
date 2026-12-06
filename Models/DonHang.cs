using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class DonHang
    {
        public DonHang()
        {
            ChiTietDonHangs = new HashSet<ChiTietDonHang>();
            DanhGiaSanPhams = new HashSet<DanhGiaSanPham>();
            LichSuDiemThuongs = new HashSet<LichSuDiemThuong>();
            ThanhToans = new HashSet<ThanhToan>();
            ThongBaos = new HashSet<ThongBao>();
            YeuCauDoiTras = new HashSet<YeuCauDoiTra>();
        }

        public int DonHangId { get; set; }
        public string MaDonHang { get; set; } = null!;
        public int KhachHangId { get; set; }
        public int? NhanVienXuLyId { get; set; }
        public int? VoucherId { get; set; }
        public DateTime NgayDat { get; set; }
        public string HoTenNguoiNhan { get; set; } = null!;
        public string SoDienThoaiNhan { get; set; } = null!;
        public string DiaChiNhan { get; set; } = null!;
        public string PhuongThucThanhToan { get; set; } = null!;
        public string TrangThaiDonHang { get; set; } = null!;
        public string TrangThaiThanhToan { get; set; } = null!;
        public decimal TienHang { get; set; }
        public decimal TienGiam { get; set; }
        public decimal PhiVanChuyen { get; set; }
        public decimal TongTien { get; set; }
        public string? GhiChu { get; set; }

        public virtual KhachHang KhachHang { get; set; } = null!;
        public virtual NhanVien? NhanVienXuLy { get; set; }
        public virtual Voucher? Voucher { get; set; }
        public virtual HoaDon HoaDon { get; set; } = null!;
        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
        public virtual ICollection<DanhGiaSanPham> DanhGiaSanPhams { get; set; }
        public virtual ICollection<LichSuDiemThuong> LichSuDiemThuongs { get; set; }
        public virtual ICollection<ThanhToan> ThanhToans { get; set; }
        public virtual ICollection<ThongBao> ThongBaos { get; set; }
        public virtual ICollection<YeuCauDoiTra> YeuCauDoiTras { get; set; }
    }
}
