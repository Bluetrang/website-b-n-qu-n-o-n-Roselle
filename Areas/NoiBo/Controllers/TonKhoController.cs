using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;
using QuanLyBanQuanAo.ViewModels;
namespace QuanLyBanQuanAo.Areas.NoiBo.Controllers;
[Authorize(Roles="Kho,QuanTri")]
[Area("NoiBo")]
public class TonKhoController : NoiBoController
{
    public TonKhoController(QuanLyBanQuanAoContext context):base(context){}
    public async Task<IActionResult> Index(string? tuKhoa,string? tonKho)
    {
        var query=BienTheQuery();
        if(!string.IsNullOrWhiteSpace(tuKhoa))query=query.Where(v=>v.Sku.Contains(tuKhoa)||v.SanPham.TenSanPham.Contains(tuKhoa));
        if(tonKho=="het")query=query.Where(v=>v.SoLuongTon==0);
        if(tonKho=="thap")query=query.Where(v=>v.SoLuongTon>0&&v.SoLuongTon<=v.MucCanhBaoTon);
        return View(new TonKhoViewModel {BienThes=await query.OrderBy(v=>v.SoLuongTon).ToListAsync(),TuKhoa=tuKhoa,TonKho=tonKho});
    }
}
