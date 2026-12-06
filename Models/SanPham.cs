using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class SanPham
    {
        public SanPham()
        {
            BienTheSanPhams = new HashSet<BienTheSanPham>();
            DanhGiaSanPhams = new HashSet<DanhGiaSanPham>();
            YeuThiches = new HashSet<YeuThich>();
        }

        public int SanPhamId { get; set; }
        public int DanhMucId { get; set; }
        public string TenSanPham { get; set; } = null!;
        public string? MoTa { get; set; }
        public decimal GiaNiemYet { get; set; }
        public string? HinhAnhChinh { get; set; }
        public string? HuongDanSize { get; set; }
        public string TrangThai { get; set; } = null!;
        public DateTime NgayTao { get; set; }

        public virtual DanhMuc DanhMuc { get; set; } = null!;
        public virtual ICollection<BienTheSanPham> BienTheSanPhams { get; set; }
        public virtual ICollection<DanhGiaSanPham> DanhGiaSanPhams { get; set; }
        public virtual ICollection<YeuThich> YeuThiches { get; set; }
    }
}
