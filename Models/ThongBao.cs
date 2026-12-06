using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class ThongBao
    {
        public int ThongBaoId { get; set; }
        public int TaiKhoanId { get; set; }
        public int? DonHangId { get; set; }
        public string TieuDe { get; set; } = null!;
        public string NoiDung { get; set; } = null!;
        public bool DaDoc { get; set; }
        public DateTime NgayTao { get; set; }

        public virtual DonHang? DonHang { get; set; }
        public virtual TaiKhoan TaiKhoan { get; set; } = null!;
    }
}
