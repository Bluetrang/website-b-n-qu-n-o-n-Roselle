using System.ComponentModel.DataAnnotations;
using QuanLyBanQuanAo.Models;
namespace QuanLyBanQuanAo.ViewModels;
public class LapHoaDonViewModel : CheckoutInput
{
    public List<BienTheSanPham> BienThes {get;set;}=new();
}
