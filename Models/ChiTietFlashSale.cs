using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class ChiTietFlashSale
    {
        public int ChiTietFlashSaleId { get; set; }
        public int FlashSaleId { get; set; }
        public int BienTheId { get; set; }
        public decimal GiaFlashSale { get; set; }
        public int? SoLuongGioiHan { get; set; }
        public int SoLuongDaBan { get; set; }

        public virtual BienTheSanPham BienThe { get; set; } = null!;
        public virtual FlashSale FlashSale { get; set; } = null!;
    }
}
