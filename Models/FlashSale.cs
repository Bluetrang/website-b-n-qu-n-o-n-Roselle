using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class FlashSale
    {
        public FlashSale()
        {
            ChiTietFlashSales = new HashSet<ChiTietFlashSale>();
        }

        public int FlashSaleId { get; set; }
        public string TenChuongTrinh { get; set; } = null!;
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public bool? TrangThai { get; set; }

        public virtual ICollection<ChiTietFlashSale> ChiTietFlashSales { get; set; }
    }
}
