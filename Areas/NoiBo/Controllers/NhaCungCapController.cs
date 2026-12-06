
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
public class NhaCungCapController : NoiBoController
{
    public NhaCungCapController(QuanLyBanQuanAoContext context) : base(context) {}
    [HttpPost("/api/store/suppliers"),Authorize(Roles="Kho,QuanTri"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Supplier([FromBody] SupplierInput input) {
        if (!TryValidateModel(input)) return ValidationProblem(ModelState);
        var supplier=input.Id.HasValue?await db.NhaCungCaps.FindAsync(input.Id.Value):new NhaCungCap {TrangThai=true};
        if(supplier==null)return NotFound();
        supplier.TenNhaCungCap=input.Name.Trim();supplier.SoDienThoai=input.Phone;supplier.Email=input.Email.Trim();
        if(!input.Id.HasValue)db.NhaCungCaps.Add(supplier);
        await db.SaveChangesAsync();return Ok();
    }


    public async Task<IActionResult> Index(string? tuKhoa)
    {
        ViewBag.TuKhoa=tuKhoa;var query=db.NhaCungCaps.AsNoTracking().Where(s=>s.TrangThai==true);
        if(!string.IsNullOrWhiteSpace(tuKhoa))query=query.Where(s=>s.TenNhaCungCap.Contains(tuKhoa)||(s.SoDienThoai!=null&&s.SoDienThoai.Contains(tuKhoa)));
        return View(await query.OrderBy(s=>s.TenNhaCungCap).ToListAsync());
    }
    public IActionResult Them()=>View(new SupplierInput());
    public async Task<IActionResult> Sua(int id)
    {
        var supplier=await db.NhaCungCaps.AsNoTracking().SingleOrDefaultAsync(s=>s.NhaCungCapId==id);
        return supplier==null?NotFound():View(new SupplierInput {Id=id,Name=supplier.TenNhaCungCap,Phone=supplier.SoDienThoai??"",Email=supplier.Email??""});
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Luu(SupplierInput model)
    {
        if(ModelState.IsValid){var result=await Supplier(model);if(ThanhCong(result)){TempData["ThongBao"]="Đã lưu nhà cung cấp.";return RedirectToAction(nameof(Index));}ModelState.AddModelError("",Loi(result));}
        return View(model.Id.HasValue?"Sua":"Them",model);
    }

}
