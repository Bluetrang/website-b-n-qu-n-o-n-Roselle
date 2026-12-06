namespace QuanLyBanQuanAo.Models
{
    public class CauHinhThanhToan
    {
        public NganHangCfg NganHang { get; set; } = new();
        public MomoCfg Momo { get; set; } = new();
    }

    public class NganHangCfg
    {
        public string MaNganHang { get; set; } = "VCB";  
        public string TenNganHang { get; set; } = "Vietcombank";
        public string SoTaiKhoan { get; set; } = "1035062769";
        public string TenChuTaiKhoan { get; set; } = "NGUYEN THI TRANG";
    }

    public class MomoCfg
    {
        public string SoDienThoai { get; set; } = "0339798485";
        public string TenChuTaiKhoan { get; set; } = "NGUYEN THI TRANG";
        public string AnhQR { get; set; } = "momo-qr.png";  
    }

    public static class ThanhToanHelper
    {
        public static string TenPhuongThuc(string? m) => m switch
        {
            "COD" => "Thanh toán khi nhận hàng (COD)",
            "CHUYENKHOAN" => "Chuyển khoản ngân hàng",
            "MOMO" => "Ví MoMo",
            "VNPAY" => "VNPay",
            _ => m ?? ""
        };

        public static (string Text, string Css) TrangThaiThanhToan(string? t) => t switch
        {
            "DaThanhToan" => ("Đã thanh toán", "bg-success"),
            "ChoXacNhan" => ("Chờ shop xác nhận tiền", "bg-info text-dark"),
            "ThatBai" => ("Thanh toán thất bại", "bg-danger"),
            "HoanTien" => ("Đã hoàn tiền", "bg-secondary"),
            _ => ("Chưa thanh toán", "bg-warning text-dark")
        };

        public static (string Text, string Css) TrangThaiDon(string? t) => t switch
        {
            "ChoXacNhan" => ("Chờ xác nhận", "bg-warning text-dark"),
            "DaXacNhan" => ("Đã xác nhận", "bg-info text-dark"),
            "DangDongGoi" => ("Đang đóng gói", "bg-info text-white"),
            "DangGiao" => ("Đang giao", "bg-primary"),
            "HoanThanh" => ("Hoàn thành", "bg-success"),
            "DaHuy" => ("Đã hủy", "bg-danger"),
            _ => (t ?? "", "bg-secondary")
        };
    }
}
