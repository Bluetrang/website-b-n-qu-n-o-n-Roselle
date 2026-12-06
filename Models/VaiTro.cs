using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class VaiTro
    {
        public VaiTro()
        {
            TaiKhoans = new HashSet<TaiKhoan>();
        }

        public int VaiTroId { get; set; }
        public string TenVaiTro { get; set; } = null!;
        public string? MoTa { get; set; }

        public virtual ICollection<TaiKhoan> TaiKhoans { get; set; }
    }
}
