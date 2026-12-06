using System.ComponentModel.DataAnnotations;
using QuanLyBanQuanAo.Models;
namespace QuanLyBanQuanAo.ViewModels;
public class NhapHangViewModel
{
    [Range(1,int.MaxValue,ErrorMessage="Chọn nhà cung cấp.")] public int Supplier {get;set;}
    [Range(1,int.MaxValue,ErrorMessage="Chọn biến thể sản phẩm.")] public int Product {get;set;}
    [Range(1,10000,ErrorMessage="Số lượng từ 1 đến 10.000.")] public int Qty {get;set;}=1;
    [Range(typeof(decimal),"0","1000000000",ErrorMessage="Đơn giá từ 0 đến 1 tỷ đồng.")] public decimal Cost {get;set;}
    public List<NhaCungCap> NhaCungCaps {get;set;}=new();
    public List<BienTheSanPham> BienThes {get;set;}=new();
}
