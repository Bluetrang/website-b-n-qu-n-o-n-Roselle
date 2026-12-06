using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class YeuThich
    {
        public int YeuThichId { get; set; }
        public int KhachHangId { get; set; }
        public int SanPhamId { get; set; }
        public DateTime NgayThem { get; set; }

        public virtual KhachHang KhachHang { get; set; } = null!;
        public virtual SanPham SanPham { get; set; } = null!;
    }
}
