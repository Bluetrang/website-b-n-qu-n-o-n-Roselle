using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class KichCo
    {
        public KichCo()
        {
            BienTheSanPhams = new HashSet<BienTheSanPham>();
        }

        public int KichCoId { get; set; }
        public string TenKichCo { get; set; } = null!;
        public string? MoTa { get; set; }

        public virtual ICollection<BienTheSanPham> BienTheSanPhams { get; set; }
    }
}
