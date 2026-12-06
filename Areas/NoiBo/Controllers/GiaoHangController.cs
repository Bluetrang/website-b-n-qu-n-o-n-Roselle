using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;
using QuanLyBanQuanAo.ViewModels;
using QuanLyBanQuanAo.Services;
namespace QuanLyBanQuanAo.Areas.NoiBo.Controllers;
[Authorize(Roles="BanHang,QuanTri")]
[Area("NoiBo")]
public class GiaoHangController : NoiBoController
{
    private readonly DonHangService donHangService;
    public GiaoHangController(QuanLyBanQuanAoContext context,DonHangService service):base(context)=>donHangService=service;
    public async Task<IActionResult> Index()=>View(await db.DonHangs.AsNoTracking().Where(o=>o.TrangThaiDonHang=="DaXacNhan"||o.TrangThaiDonHang=="DangChuanBi"||o.TrangThaiDonHang=="DangGiao"||o.TrangThaiDonHang=="DaGiao"||o.TrangThaiDonHang=="HoanThanh").OrderByDescending(o=>o.NgayDat).ToListAsync());
    [HttpGet]
    public async Task<IActionResult> BanGiao(int id)
    {
        var order=await db.DonHangs.AsNoTracking().SingleOrDefaultAsync(o=>o.DonHangId==id);
        return order==null?NotFound():View(order);
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> BanGiao(int id,string carrier,string tracking)
    {
        var order=await db.DonHangs.AsNoTracking().SingleOrDefaultAsync(o=>o.DonHangId==id);if(order==null)return NotFound();
        // Dùng cùng quy tắc chuyển trạng thái với màn hình quản lý đơn hàng.
        var result=await donHangService.CapNhatTrangThai(order.MaDonHang,new StatusInput("Đang giao",carrier,tracking),StaffId);
        if(result.Status!=200){ModelState.AddModelError("",result.Error??"Không thể bàn giao.");return View(order);}
        TempData["ThongBao"]="Đã bàn giao vận chuyển.";return RedirectToAction(nameof(Index));
    }
}
