using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class LichSuDiemThuong
    {
        public int LichSuDiemId { get; set; }
        public int KhachHangId { get; set; }
        public int? DonHangId { get; set; }
        public int SoDiemThayDoi { get; set; }
        public string LyDo { get; set; } = null!;
        public DateTime NgayPhatSinh { get; set; }

        public virtual DonHang? DonHang { get; set; }
        public virtual KhachHang KhachHang { get; set; } = null!;
    }
}
