using System.ComponentModel.DataAnnotations;
using QuanLyBanQuanAo.Models;
namespace QuanLyBanQuanAo.ViewModels;
public class DonHangViewModel
{
    public List<DonHang> DonHangs {get;set;}=new();
    public Dictionary<string,int> SoLuongTheoTrangThai {get;set;}=new();
    public string? TuKhoa {get;set;}
    public string? TrangThai {get;set;}
}
