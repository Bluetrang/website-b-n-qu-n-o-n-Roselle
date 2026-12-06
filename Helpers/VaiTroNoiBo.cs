namespace QuanLyBanQuanAo.Helpers
{
    // Quy ước vai trò: QuanTri (chủ shop), BanHang, Kho (DB cũ có thể đặt tên QuanLyKho), KhachHang.
    public static class VaiTroNoiBo
    {
        public static string? ChuanHoaVaiTro(string? tenVaiTro) => tenVaiTro == "QuanLyKho" ? "Kho" : tenVaiTro;

        public static bool LaNhanVien(string? vaiTro) => vaiTro == "BanHang" || vaiTro == "Kho";

        public static string ChuanHoaSoDienThoai(string? value)
        {
            var s = (value ?? "").Trim().Replace(" ", "").Replace(".", "").Replace("-", "");
            if (s.StartsWith("+84")) s = "0" + s.Substring(3);
            else if (s.StartsWith("84") && s.Length == 11) s = "0" + s.Substring(2);
            return s;
        }
    }
}
