using System.ComponentModel.DataAnnotations;
using QuanLyBanQuanAo.Models;
namespace QuanLyBanQuanAo.ViewModels;
public class CheckoutInput
{
    [Required(ErrorMessage="Nhập tên người nhận."),StringLength(150)] public string Customer {get;set;}="";
    [Required,RegularExpression(@"0\d{9}",ErrorMessage="Số điện thoại cần 10 chữ số, bắt đầu bằng 0.")] public string Phone {get;set;}="";
    [Required(ErrorMessage="Nhập địa chỉ nhận hàng."),StringLength(300)] public string Address {get;set;}="";
    public List<Line> Lines {get;set;}=new();
}
