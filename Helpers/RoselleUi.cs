using System.Globalization;
namespace QuanLyBanQuanAo.Helpers;

public static class RoselleUi
{
    // Các trạng thái đơn hiển thị trên màn hình quản lý ("HoanThanh" là giá trị website khách dùng; "DaGiao" là giá trị cũ).
    public static readonly string[] CacTrangThaiDon = { "ChoXacNhan", "DaXacNhan", "DangChuanBi", "DangGiao", "HoanThanh", "DaHuy", "YeuCauDoiTra" };
    public static bool DaHoanThanh(string? value) => value == "HoanThanh" || value == "DaGiao";
    public static bool DaXacNhanChuaGiao(string? value) => value == "DaXacNhan" || value == "DangChuanBi" || value == "DangDongGoi";
    public static string Tien(decimal value) => value.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " ₫";
    public static string TrangThai(string value) => value switch
    {
        "ChoXacNhan" => "Chờ xác nhận",
        "DaXacNhan" => "Đã xác nhận",
        "DangChuanBi" or "DangDongGoi" => "Đang chuẩn bị",
        "DangGiao" => "Đang giao",
        "DaGiao" or "HoanThanh" => "Hoàn thành",
        "DaHuy" => "Đã hủy",
        "YeuCauDoiTra" => "Yêu cầu đổi trả",
        "DaThanhToan" => "Đã thanh toán",
        "ChuaThanhToan" => "Chưa thanh toán",
        "ThatBai" => "Thanh toán thất bại",
        "HoanTien" => "Đã hoàn tiền",
        "COD" => "Tiền mặt (COD)",
        "CHUYENKHOAN" => "Chuyển khoản ngân hàng",
        "MOMO" => "Ví MoMo",
        "VNPAY" => "VNPay",
        _ => value
    };
    public static string MauTrangThai(string value) => value switch { "ChoXacNhan" => "warn", "DangGiao" => "blue", "DaHuy" => "red", _ => "" };
    // Ảnh sản phẩm: DB có thể lưu "ten-anh.png" (nằm trong wwwroot/images), "/images/..." hoặc đường dẫn http(s).
    public static string Anh(string? value, string? anhPhu = null)
    {
        var v = string.IsNullOrWhiteSpace(value) ? anhPhu : value;
        if (string.IsNullOrWhiteSpace(v)) return "/roselle/assets/placeholder.svg";
        v = v.Trim();
        if (v.StartsWith("http://") || v.StartsWith("https://")) return v;
        if (v.StartsWith("~/")) v = v.Substring(1);
        if (!v.StartsWith("/")) v = "/images/" + v;
        return string.Join("/", v.Split('/').Select(seg => Uri.EscapeDataString(Uri.UnescapeDataString(seg))));
    }
}