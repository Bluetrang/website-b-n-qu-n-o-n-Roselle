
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
public class NhapHangController : NoiBoController
{
    public NhapHangController(QuanLyBanQuanAoContext context) : base(context) {}
    [HttpPost("/api/store/receipts"),Authorize(Roles="Kho,QuanTri"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Receive([FromBody] ReceiptInput input) {
        if(input.Qty<1||input.Qty>10000||input.Cost<0||input.Cost>1000000000)return BadRequest(new {message="Số lượng hoặc đơn giá nhập không hợp lệ."});
        await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var variant=await db.BienTheSanPhams.FindAsync(input.Product);
        if(variant==null||!await db.NhaCungCaps.AnyAsync(s=>s.NhaCungCapId==input.Supplier&&s.TrangThai==true))return BadRequest(new {message="Sản phẩm hoặc nhà cung cấp không tồn tại."});
        variant.SoLuongTon=checked(variant.SoLuongTon+input.Qty);
        var receipt=new PhieuNhap {NhaCungCapId=input.Supplier,NhanVienLapId=StaffId,NgayNhap=DateTime.Now,TrangThai="DaNhap"};
        receipt.ChiTietPhieuNhaps.Add(new ChiTietPhieuNhap {BienTheId=input.Product,SoLuongNhap=input.Qty,DonGiaNhap=input.Cost});
        db.PhieuNhaps.Add(receipt);await db.SaveChangesAsync();await tx.CommitAsync();return Ok();
    }


    public async Task<IActionResult> Index()=>View(await db.PhieuNhaps.AsNoTracking().Include(p=>p.NhaCungCap).Include(p=>p.NhanVienLap).Include(p=>p.ChiTietPhieuNhaps).OrderByDescending(p=>p.NgayNhap).ToListAsync());
    public async Task<IActionResult> ChiTiet(int id)
    {
        var receipt=await db.PhieuNhaps.AsNoTracking().Include(p=>p.NhaCungCap).Include(p=>p.NhanVienLap).Include(p=>p.ChiTietPhieuNhaps).ThenInclude(l=>l.BienThe).ThenInclude(v=>v.SanPham).SingleOrDefaultAsync(p=>p.PhieuNhapId==id);
        return receipt==null?NotFound():View(receipt);
    }
    private async Task NapDanhSach(NhapHangViewModel model){model.BienThes=await BienTheQuery().ToListAsync();model.NhaCungCaps=await db.NhaCungCaps.AsNoTracking().Where(s=>s.TrangThai==true).ToListAsync();}
    [HttpGet]
    public async Task<IActionResult> Tao(){var model=new NhapHangViewModel();await NapDanhSach(model);return View(model);}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Tao(NhapHangViewModel model)
    {
        if(ModelState.IsValid){var result=await Receive(new ReceiptInput(model.Supplier,model.Product,model.Qty,model.Cost));if(ThanhCong(result)){TempData["ThongBao"]="Đã lưu phiếu nhập và cập nhật tồn kho.";return RedirectToAction(nameof(Index));}ModelState.AddModelError("",Loi(result));}
        await NapDanhSach(model);return View(model);
    }

}
