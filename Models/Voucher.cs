using System;
using System.Collections.Generic;

namespace QuanLyBanQuanAo.Models
{
    public partial class Voucher
    {
        public Voucher()
        {
            DonHangs = new HashSet<DonHang>();
        }

        public int VoucherId { get; set; }
        public string MaVoucher { get; set; } = null!;
        public string TenVoucher { get; set; } = null!;
        public string LoaiGiamGia { get; set; } = null!;
        public decimal GiaTriGiam { get; set; }
        public decimal DonToiThieu { get; set; }
        public decimal? GiamToiDa { get; set; }
        public int? SoLuongPhatHanh { get; set; }
        public int SoLuongDaDung { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public bool? TrangThai { get; set; }

        public virtual ICollection<DonHang> DonHangs { get; set; }
    }
}
