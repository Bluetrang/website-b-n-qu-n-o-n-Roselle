using System.ComponentModel.DataAnnotations;
using QuanLyBanQuanAo.Models;
namespace QuanLyBanQuanAo.ViewModels;
public class TongQuanViewModel
{
    public List<BienTheSanPham> BienThes {get;set;}=new();
    public List<DonHang> DonHangs {get;set;}=new();
    public int SoPhieuNhap {get;set;}
    public int SoPhieuKiemKe {get;set;}
    public DateTime Ngay {get;set;}
    public string CheDo {get;set;}="day";
    public List<DoanhThuCot> BieuDo {get;set;}=new();
}
