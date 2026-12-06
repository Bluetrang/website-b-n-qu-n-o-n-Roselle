
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;
using QuanLyBanQuanAo.ViewModels;
namespace QuanLyBanQuanAo.Areas.NoiBo.Controllers;
[Authorize(Roles="Kho,QuanTri") ]
[Area("NoiBo")]
public class KiemKeController : NoiBoController
{
    public KiemKeController(QuanLyBanQuanAoContext context) : base(context) {}
    [HttpPost("/api/store/counts"),Authorize(Roles="Kho,QuanTri"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Count([FromBody] CountInput input) {
        if(input.Actual<0||input.Actual>1000000||string.IsNullOrWhiteSpace(input.Note)||input.Note.Length>500)return BadRequest(new {message="Số lượng hoặc lý do kiểm kê không hợp lệ."});
        await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var variant=await db.BienTheSanPhams.FindAsync(input.Product);if(variant==null)return NotFound();
        if(variant.SoLuongTon!=input.Expected)return Conflict(new {message="Tồn kho vừa thay đổi. Tải lại dữ liệu trước khi kiểm kê."});
        db.KiemKes.Add(new KiemKe {BienTheId=variant.BienTheId,NhanVienId=StaffId,TonTruoc=variant.SoLuongTon,TonThucTe=input.Actual,LyDo=input.Note.Trim(),NgayTao=DateTime.Now});
        variant.SoLuongTon=input.Actual;await db.SaveChangesAsync();await tx.CommitAsync();return Ok();
    }

    public async Task<IActionResult> Index()
    {
        var data=await (from k in db.KiemKes.AsNoTracking() join v in db.BienTheSanPhams on k.BienTheId equals v.BienTheId join n in db.NhanViens on k.NhanVienId equals n.NhanVienId orderby k.NgayTao descending select new DongKiemKe(k,v.Sku+" — "+v.SanPham.TenSanPham,n.HoTen)).ToListAsync();
        return View(data);
    }
    [HttpGet]
    public async Task<IActionResult> Tao(int? id)
    {
        var variants=await BienTheQuery().ToListAsync();var selected=variants.FirstOrDefault(v=>v.BienTheId==id)??variants.FirstOrDefault();
        return View(new KiemKeViewModel {BienThes=variants,Product=selected?.BienTheId??0,Expected=selected?.SoLuongTon??0,Actual=selected?.SoLuongTon??0});
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Tao(KiemKeViewModel model)
    {
        if(ModelState.IsValid){var result=await Count(new CountInput(model.Product,model.Actual,model.Expected,model.Note));if(ThanhCong(result)){TempData["ThongBao"]="Đã lưu phiếu kiểm kê.";return RedirectToAction(nameof(Index));}ModelState.AddModelError("",Loi(result));}
        model.BienThes=await BienTheQuery().ToListAsync();return View(model);
    }

}
