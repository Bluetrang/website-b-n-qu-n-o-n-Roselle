namespace QuanLyBanQuanAo.Models
{
    public static class GiaoHangHelper
    {
        private static readonly string[] Thu = { "Chủ nhật", "Thứ hai", "Thứ ba", "Thứ tư", "Thứ năm", "Thứ sáu", "Thứ bảy" };
        public const int GioChot = 16;

        private static DateTime BoChuNhat(DateTime d)
        {
            while (d.DayOfWeek == DayOfWeek.Sunday) d = d.AddDays(1);
            return d;
        }

        private static DateTime CongNgayLamViec(DateTime d, int n)
        {
            for (int i = 0; i < n; i++) d = BoChuNhat(d.AddDays(1));
            return d;
        }

        // Ngày shop bàn giao cho đơn vị vận chuyển
        public static DateTime NgayBanGiao(DateTime ngayDat)
        {
            var d = ngayDat.Date;
            if (ngayDat.Hour >= GioChot) d = d.AddDays(1);
            return BoChuNhat(d);
        }

        public static (DateTime Tu, DateTime Den) DuKien(DateTime ngayDat)
        {
            var gui = NgayBanGiao(ngayDat);
            return (CongNgayLamViec(gui, 2), CongNgayLamViec(gui, 4));
        }

        public static string Ngay(DateTime d) => $"{Thu[(int)d.DayOfWeek]}, {d:dd/MM}";

        public static string ChuoiDuKien(DateTime ngayDat)
        {
            var (tu, den) = DuKien(ngayDat);
            return $"{Ngay(tu)} - {Ngay(den)}";
        }
    }
}
