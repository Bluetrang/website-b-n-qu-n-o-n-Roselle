using System.ComponentModel.DataAnnotations;
namespace QuanLyBanQuanAo.ViewModels;
public class DangKyNhanVienViewModel
{
    [Required(ErrorMessage = "Nhập họ và tên."), StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
    public string HoTen { get; set; } = "";

    [Required(ErrorMessage = "Nhập số điện thoại."), RegularExpression(@"^(\+84|84|0)[\d \.\-]{8,12}$", ErrorMessage = "Số điện thoại không hợp lệ (10 chữ số, bắt đầu bằng 0).")]
    public string SoDienThoai { get; set; } = "";

    [Required(ErrorMessage = "Nhập email."), EmailAddress(ErrorMessage = "Email không hợp lệ."), StringLength(150, ErrorMessage = "Email tối đa 150 ký tự.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Chọn vị trí làm việc.")]
    public string ViTri { get; set; } = "BanHang";

    [Required(ErrorMessage = "Nhập mật khẩu."), StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu cần ít nhất 8 ký tự."), DataType(DataType.Password)]
    public string MatKhau { get; set; } = "";

    [Required(ErrorMessage = "Nhập lại mật khẩu."), Compare(nameof(MatKhau), ErrorMessage = "Mật khẩu nhập lại chưa khớp."), DataType(DataType.Password)]
    public string XacNhanMatKhau { get; set; } = "";
}
