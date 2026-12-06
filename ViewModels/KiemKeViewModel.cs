using System.ComponentModel.DataAnnotations;
using QuanLyBanQuanAo.Models;
namespace QuanLyBanQuanAo.ViewModels;
public class KiemKeViewModel
{
    [Range(1,int.MaxValue)] public int Product {get;set;}
    [Range(0,1000000)] public int Actual {get;set;}
    public int Expected {get;set;}
    [Required(ErrorMessage="Nhập lý do kiểm kê."),StringLength(500)] public string Note {get;set;}="";
    public List<BienTheSanPham> BienThes {get;set;}=new();
}
