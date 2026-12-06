using System.ComponentModel.DataAnnotations;
using QuanLyBanQuanAo.Models;
namespace QuanLyBanQuanAo.ViewModels;
public class DangNhapViewModel
{
    [Required(ErrorMessage="Nhập tài khoản nhân viên.")] public string TaiKhoan {get;set;}="";
    [Required(ErrorMessage="Nhập mật khẩu."),DataType(DataType.Password)] public string MatKhau {get;set;}="";
    public bool GhiNho {get;set;}
    public string? ReturnUrl {get;set;}
}
