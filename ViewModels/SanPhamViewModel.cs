using System.ComponentModel.DataAnnotations;
using QuanLyBanQuanAo.Models;
namespace QuanLyBanQuanAo.ViewModels;
public class SanPhamViewModel
{
    public List<BienTheSanPham> BienThes {get;set;}=new();
    public List<DanhMuc> DanhMucs {get;set;}=new();
    public string? TuKhoa {get;set;}
    public int? DanhMucId {get;set;}
    public string? TonKho {get;set;}
}
