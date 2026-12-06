using System.ComponentModel.DataAnnotations;
using QuanLyBanQuanAo.Models;
namespace QuanLyBanQuanAo.ViewModels;
public class SupplierInput
{
    public int? Id {get;set;}
    [Required(ErrorMessage="Nhập tên nhà cung cấp."),StringLength(200)] public string Name {get;set;}="";
    [Required,RegularExpression(@"0\d{9,10}",ErrorMessage="Số điện thoại cần 10–11 chữ số, bắt đầu bằng 0.")] public string Phone {get;set;}="";
    [Required,EmailAddress(ErrorMessage="Email chưa đúng định dạng."),StringLength(255)] public string Email {get;set;}="";
}
