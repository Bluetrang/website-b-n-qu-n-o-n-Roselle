using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Helpers;
using QuanLyBanQuanAo.Models;
using QuanLyBanQuanAo.ViewModels;
namespace QuanLyBanQuanAo.Areas.NoiBo.Controllers;
[Area("NoiBo")]
public class TongQuanController : NoiBoController
{
    public TongQuanController(QuanLyBanQuanAoContext context):base(context){}
    public async Task<IActionResult> Index(DateTime? ngay,string cheDo="day")
    {
        var model=new TongQuanViewModel {Ngay=(ngay??DateTime.Now).Date,CheDo=new[]{"day","month","year"}.Contains(cheDo)?cheDo:"day",BienThes=await BienTheQuery().ToListAsync(),SoPhieuNhap=await db.PhieuNhaps.CountAsync(),SoPhieuKiemKe=await db.KiemKes.CountAsync()};
        if((User.IsInRole("BanHang")||User.IsInRole("QuanTri"))) {
            model.DonHangs=await db.DonHangs.AsNoTracking().Include(o=>o.ChiTietDonHangs).OrderByDescending(o=>o.NgayDat).ToListAsync();
            var completed=model.DonHangs.Where(o=>RoselleUi.DaHoanThanh(o.TrangThaiDonHang));
            int count=model.CheDo=="year"?12:model.CheDo=="month"?DateTime.DaysInMonth(model.Ngay.Year,model.Ngay.Month):24;
            for(int i=0;i<count;i++) {
                var subset=completed.Where(o=>o.NgayDat.Year==model.Ngay.Year && (model.CheDo=="year"?o.NgayDat.Month==i+1:o.NgayDat.Month==model.Ngay.Month&&(model.CheDo=="month"?o.NgayDat.Day==i+1:o.NgayDat.Day==model.Ngay.Day&&o.NgayDat.Hour==i))).ToList();
                model.BieuDo.Add(new DoanhThuCot(model.CheDo=="year"?"T"+(i+1):model.CheDo=="month"?(i+1).ToString():i.ToString("00")+":00",subset.Sum(o=>o.TongTien),subset.Count));
            }
        }
        return View(model);
    }
}
