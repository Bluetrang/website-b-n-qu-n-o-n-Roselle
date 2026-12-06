using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class PhieuNhap
    {
        public PhieuNhap()
        {
            ChiTietPhieuNhaps = new HashSet<ChiTietPhieuNhap>();
        }

        public int PhieuNhapId { get; set; }
        public int NhaCungCapId { get; set; }
        public int NhanVienLapId { get; set; }
        public DateTime NgayNhap { get; set; }
        public string TrangThai { get; set; } = null!;
        public string? GhiChu { get; set; }

        public virtual NhaCungCap NhaCungCap { get; set; } = null!;
        public virtual NhanVien NhanVienLap { get; set; } = null!;
        public virtual ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
    }
}
