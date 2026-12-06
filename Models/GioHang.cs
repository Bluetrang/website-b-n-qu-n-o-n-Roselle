using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class GioHang
    {
        public GioHang()
        {
            ChiTietGioHangs = new HashSet<ChiTietGioHang>();
        }

        public int GioHangId { get; set; }
        public int KhachHangId { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime NgayCapNhat { get; set; }

        public virtual KhachHang KhachHang { get; set; } = null!;
        public virtual ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; }
    }
}
