using QuanLyBanQuanAo.Services;

using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;
using QuanLyBanQuanAo.ViewModels;
namespace QuanLyBanQuanAo.Areas.NoiBo.Controllers;
[Authorize(Roles="BanHang,QuanTri")]
[Area("NoiBo")]
public class QuanLyDonHangController : NoiBoController
{
    private readonly DonHangService donHangService;
    public QuanLyDonHangController(QuanLyBanQuanAoContext context,DonHangService service) : base(context) => donHangService=service;
    [HttpPost("/api/store/orders/{id}/status"),Authorize(Roles="BanHang,QuanTri"),ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(string id, [FromBody] StatusInput input)
    {
        if(input==null)return BadRequest(new {message="Thông tin trạng thái không hợp lệ."});
        var result=await donHangService.CapNhatTrangThai(id,input,StaffId);
        return result.Status==200?Ok():StatusCode(result.Status,new {message=result.Error});
    }


    public async Task<IActionResult> Index(string? tuKhoa,string? trangThai)
    {
        var query=db.DonHangs.AsNoTracking();
        var counts=await query.GroupBy(o=>o.TrangThaiDonHang).Select(g=>new {State=g.Key,Count=g.Count()}).ToDictionaryAsync(x=>x.State,x=>x.Count);
        // "DaGiao" là giá trị cũ của "HoanThanh": gộp chung khi đếm.
        if(counts.TryGetValue("DaGiao",out int daGiao)){counts.Remove("DaGiao");counts["HoanThanh"]=counts.GetValueOrDefault("HoanThanh")+daGiao;}
        if(!string.IsNullOrWhiteSpace(tuKhoa))query=query.Where(o=>o.MaDonHang.Contains(tuKhoa)||o.HoTenNguoiNhan.Contains(tuKhoa)||o.SoDienThoaiNhan.Contains(tuKhoa));
        if(!string.IsNullOrEmpty(trangThai))query=trangThai=="HoanThanh"?query.Where(o=>o.TrangThaiDonHang=="HoanThanh"||o.TrangThaiDonHang=="DaGiao"):query.Where(o=>o.TrangThaiDonHang==trangThai);
        return View(new DonHangViewModel {DonHangs=await query.OrderByDescending(o=>o.NgayDat).ToListAsync(),SoLuongTheoTrangThai=counts,TuKhoa=tuKhoa,TrangThai=trangThai});
    }
    public async Task<IActionResult> ChiTiet(int id)
    {
        var order=await db.DonHangs.AsNoTracking().Include(o=>o.ChiTietDonHangs).ThenInclude(l=>l.BienThe).ThenInclude(v=>v.SanPham).Include(o=>o.HoaDon).SingleOrDefaultAsync(o=>o.DonHangId==id);
        return order==null?NotFound():View(order);
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> CapNhatTrangThai(int id,string trangThaiMoi)
    {
        var order=await db.DonHangs.AsNoTracking().SingleOrDefaultAsync(o=>o.DonHangId==id);if(order==null)return NotFound();
        var result=await ChangeStatus(order.MaDonHang,new StatusInput(trangThaiMoi,null,null));
        TempData[ThanhCong(result)?"ThongBao":"Loi"]=ThanhCong(result)?"Đã cập nhật trạng thái đơn hàng.":Loi(result);
        return RedirectToAction(nameof(ChiTiet),new {id});
    }
    // Xác nhận đã nhận tiền (chuyển khoản / MoMo) để đơn được tính là đã thanh toán.
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> XacNhanThanhToan(int id)
    {
        var result=await donHangService.XacNhanThanhToan(id,StaffId);
        if(result.Status==200)TempData["ThongBao"]="Đã xác nhận thanh toán cho đơn hàng.";
        else TempData["Loi"]=result.Error??"Không thể xác nhận thanh toán.";
        return RedirectToAction(nameof(ChiTiet),new {id});
    }

}
