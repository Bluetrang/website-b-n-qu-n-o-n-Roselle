using QuanLyBanQuanAo.Models;
namespace QuanLyBanQuanAo.ViewModels;
public class TonKhoViewModel
{
    public List<BienTheSanPham> BienThes {get;set;}=new();
    public string? TuKhoa {get;set;}
    // "het" = hết hàng, "thap" = dưới mức cảnh báo, rỗng = tất cả
    public string? TonKho {get;set;}
    public int TongBienThe => BienThes.Count;
    public int SoHetHang => BienThes.Count(v=>v.SoLuongTon==0);
    public int SoSapHet => BienThes.Count(v=>v.SoLuongTon>0&&v.SoLuongTon<=v.MucCanhBaoTon);
}
