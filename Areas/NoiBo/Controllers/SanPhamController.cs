using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;
using QuanLyBanQuanAo.ViewModels;
namespace QuanLyBanQuanAo.Areas.NoiBo.Controllers;
[Area("NoiBo")]
public class SanPhamController : NoiBoController
{
    public SanPhamController(QuanLyBanQuanAoContext context):base(context){}
    public async Task<IActionResult> Index(string? tuKhoa,int? danhMucId)
    {
        var query=BienTheQuery();
        if(!string.IsNullOrWhiteSpace(tuKhoa))query=query.Where(v=>v.Sku.Contains(tuKhoa)||v.SanPham.TenSanPham.Contains(tuKhoa));
        if(danhMucId.HasValue)query=query.Where(v=>v.SanPham.DanhMucId==danhMucId);
        return View(new SanPhamViewModel {BienThes=await query.OrderBy(v=>v.SanPhamId).ThenBy(v=>v.BienTheId).ToListAsync(),DanhMucs=await db.DanhMucs.AsNoTracking().ToListAsync(),TuKhoa=tuKhoa,DanhMucId=danhMucId});
    }
    public async Task<IActionResult> ChiTiet(int id)
    {
        var product=await db.SanPhams.AsNoTracking().Include(p=>p.DanhMuc).Include(p=>p.BienTheSanPhams).ThenInclude(v=>v.KichCo).Include(p=>p.BienTheSanPhams).ThenInclude(v=>v.MauSac).SingleOrDefaultAsync(p=>p.SanPhamId==id);
        return product==null?NotFound():View(product);
    }
}
