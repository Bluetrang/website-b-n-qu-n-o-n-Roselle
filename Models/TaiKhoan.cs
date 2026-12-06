using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class TaiKhoan
    {
        public TaiKhoan()
        {
            ThongBaos = new HashSet<ThongBao>();
        }

        public int TaiKhoanId { get; set; }
        public int VaiTroId { get; set; }
        public string TenDangNhap { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string MatKhauHash { get; set; } = null!;
        public string TrangThai { get; set; } = null!;
        public DateTime NgayTao { get; set; }

        public virtual VaiTro VaiTro { get; set; } = null!;
        public virtual KhachHang KhachHang { get; set; } = null!;
        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual ICollection<ThongBao> ThongBaos { get; set; }
    }
}
