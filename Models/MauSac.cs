using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class MauSac
    {
        public MauSac()
        {
            BienTheSanPhams = new HashSet<BienTheSanPham>();
        }

        public int MauSacId { get; set; }
        public string TenMau { get; set; } = null!;
        public string? MaMauHex { get; set; }

        public virtual ICollection<BienTheSanPham> BienTheSanPhams { get; set; }
    }
}
