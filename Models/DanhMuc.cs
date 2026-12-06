using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class DanhMuc
    {
        public DanhMuc()
        {
            SanPhams = new HashSet<SanPham>();
        }

        public int DanhMucId { get; set; }
        public string TenDanhMuc { get; set; } = null!;
        public string? MoTa { get; set; }
        public bool? TrangThai { get; set; }

        public virtual ICollection<SanPham> SanPhams { get; set; }
    }
}
