using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;
using QuanLyBanQuanAo.ViewModels;
namespace QuanLyBanQuanAo.Areas.NoiBo.Controllers;
[Authorize]
[Area("NoiBo")]
public partial class DuLieuController : NoiBoController
{
    public DuLieuController(QuanLyBanQuanAoContext context) : base(context) {}
    [HttpGet("/api/store")]
    public async Task<IActionResult> Load()
    {
        var variants=await db.BienTheSanPhams.AsNoTracking().Include(v=>v.SanPham).ThenInclude(p=>p.DanhMuc).Include(v=>v.KichCo).Include(v=>v.MauSac).OrderBy(v=>v.BienTheId).ToListAsync();
        var products=variants.Select(v=>new {id=v.BienTheId.ToString(),sku=v.Sku,name=v.SanPham.TenSanPham,category=v.SanPham.DanhMuc.TenDanhMuc,color=v.MauSac.TenMau,size=v.KichCo.TenKichCo,price=v.GiaBan??v.SanPham.GiaNiemYet,stock=v.SoLuongTon,image=v.SanPham.HinhAnhChinh,active=v.TrangThai==true && v.SanPham.TrangThai!="NgungBan"}).ToList();
        object orders=Array.Empty<object>();
        if ((User.IsInRole("BanHang")||User.IsInRole("QuanTri"))) {
            var data=await db.DonHangs.AsNoTracking().Include(o=>o.ChiTietDonHangs).OrderByDescending(o=>o.NgayDat).ToListAsync();
            orders=data.Select(o=>new {id=o.MaDonHang,customer=o.HoTenNguoiNhan,phone=o.SoDienThoaiNhan,address=o.DiaChiNhan,total=o.TongTien,status=Label(o.TrangThaiDonHang),date=Date(o.NgayDat),hour=o.NgayDat.Hour,payment=o.PhuongThucThanhToan,note=o.GhiChu,lines=o.ChiTietDonHangs.Select(l=>new {id=l.BienTheId.ToString(),qty=l.SoLuong,size=l.KichCoLucMua,name=l.TenSanPhamLucMua,price=l.DonGiaLucMua})});
        }
        var suppliers=await db.NhaCungCaps.AsNoTracking().Where(s=>s.TrangThai==true).Select(s=>new {id=s.NhaCungCapId.ToString(),name=s.TenNhaCungCap,phone=s.SoDienThoai??"",email=s.Email??""}).ToListAsync();
        var receipts=await db.ChiTietPhieuNhaps.AsNoTracking().Include(r=>r.PhieuNhap).ThenInclude(p=>p.NhaCungCap).Include(r=>r.BienThe).ThenInclude(v=>v.SanPham).OrderByDescending(r=>r.PhieuNhap.NgayNhap).ToListAsync();
        var counts=await db.KiemKes.AsNoTracking().OrderByDescending(c=>c.NgayTao).ToListAsync();
        return Ok(new {products,orders,suppliers,receipts=receipts.Select(r=>new {id="PN"+r.PhieuNhapId,product=r.BienThe.SanPham.TenSanPham+" / "+r.BienThe.Sku,supplier=r.PhieuNhap.NhaCungCap.TenNhaCungCap,qty=r.SoLuongNhap,date=Date(r.PhieuNhap.NgayNhap)}),counts=counts.Select(c=>new {id="KK"+c.Id,product=variants.FirstOrDefault(v=>v.BienTheId==c.BienTheId)?.Sku??c.BienTheId.ToString(),before=c.TonTruoc,after=c.TonThucTe,note=c.LyDo,date=Date(c.NgayTao)}),cart=Array.Empty<object>()});
    }

}
