using System.Text.Json;
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;
using QuanLyBanQuanAo.ViewModels;
namespace QuanLyBanQuanAo.Areas.NoiBo.Controllers;
[Authorize(Roles="BanHang,QuanTri") ]
[Area("NoiBo")]
public class HoaDonController : NoiBoController
{
    public HoaDonController(QuanLyBanQuanAoContext context) : base(context) {}
    [HttpPost("/api/store/checkout"),Authorize(Roles="BanHang,QuanTri"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout([FromBody] CheckoutInput input)
    {
        if (!TryValidateModel(input)) return ValidationProblem(ModelState);
        if (input.Lines.Count==0 || input.Lines.Count>100 || input.Lines.Any(l=>l.Qty<1 || l.Qty>10000)) return BadRequest(new {message="Giỏ hàng không hợp lệ."});
        var lines=input.Lines.GroupBy(l=>l.Id).Select(g=>new Line(g.Key,g.Sum(l=>l.Qty))).ToList();
        await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var ids=lines.Select(l=>l.Id).ToList();
        var variants=await db.BienTheSanPhams.Include(v=>v.SanPham).Include(v=>v.KichCo).Include(v=>v.MauSac).Where(v=>ids.Contains(v.BienTheId)).ToListAsync();
        if (variants.Count!=lines.Count || lines.Any(l=>variants.Single(v=>v.BienTheId==l.Id).SoLuongTon<l.Qty) || variants.Any(v=>v.TrangThai!=true || v.SanPham.TrangThai=="NgungBan")) return Conflict(new {message="Sản phẩm ngừng bán hoặc không đủ tồn kho. Vui lòng tải lại dữ liệu."});
        var customer=await db.KhachHangs.FirstOrDefaultAsync(c=>c.SoDienThoai==input.Phone);
        if (customer==null) {
            var role=await db.VaiTros.SingleOrDefaultAsync(r=>r.TenVaiTro=="KhachHang");
            if(role==null) return BadRequest(new {message="Chưa có vai trò KhachHang. Hãy chạy lệnh khởi tạo dữ liệu."});
            var account=new TaiKhoan {TenDangNhap="kh_"+Guid.NewGuid().ToString("N"),Email=Guid.NewGuid().ToString("N")+"@pos.roselle.invalid",VaiTroId=role.VaiTroId,TrangThai="Khoa",NgayTao=DateTime.Now};
            account.MatKhauHash=new PasswordHasher<TaiKhoan>().HashPassword(account,Guid.NewGuid().ToString("N"));
            customer=new KhachHang {TaiKhoan=account,HoTen=input.Customer.Trim(),SoDienThoai=input.Phone,DiaChi=input.Address.Trim(),NgayDangKy=DateTime.Now};
            db.KhachHangs.Add(customer);
        }
        var order=new DonHang {MaDonHang="DH"+DateTime.Now.ToString("yyMMddHHmmss")+Guid.NewGuid().ToString("N")[..8],KhachHang=customer,NhanVienXuLyId=StaffId,NgayDat=DateTime.Now,HoTenNguoiNhan=input.Customer.Trim(),SoDienThoaiNhan=input.Phone,DiaChiNhan=input.Address.Trim(),PhuongThucThanhToan="COD",TrangThaiDonHang="DaXacNhan",TrangThaiThanhToan="ChuaThanhToan"};
        foreach(var line in lines) {
            var v=variants.Single(v=>v.BienTheId==line.Id); var price=v.GiaBan??v.SanPham.GiaNiemYet;
            v.SoLuongTon-=line.Qty;
            order.TienHang+=price*line.Qty;
            order.ChiTietDonHangs.Add(new ChiTietDonHang {BienTheId=v.BienTheId,TenSanPhamLucMua=v.SanPham.TenSanPham,SkulucMua=v.Sku,KichCoLucMua=v.KichCo.TenKichCo,MauSacLucMua=v.MauSac.TenMau,SoLuong=line.Qty,DonGiaLucMua=price});
        }
        order.TongTien=order.TienHang;
        order.HoaDon=new HoaDon {SoHoaDon="HD"+Guid.NewGuid().ToString("N"),NgayLap=DateTime.Now,NhanVienLapId=StaffId,TongTien=order.TongTien};
        db.DonHangs.Add(order); await db.SaveChangesAsync(); await tx.CommitAsync();
        return Ok(new {id=order.MaDonHang});
    }


    public async Task<IActionResult> Index()=>View(await db.HoaDons.AsNoTracking().Include(h=>h.DonHang).OrderByDescending(h=>h.NgayLap).ToListAsync());
    [HttpGet]
    public async Task<IActionResult> Lap()=>View(new LapHoaDonViewModel {BienThes=await BienTheQuery().Where(v=>v.TrangThai==true&&v.SanPham.TrangThai!="NgungBan").ToListAsync()});
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Lap(LapHoaDonViewModel model)
    {
        if(ModelState.IsValid) {
            var result=await Checkout(new CheckoutInput {Customer=model.Customer,Phone=model.Phone,Address=model.Address,Lines=model.Lines.Where(l=>l.Qty!=0).ToList()});
            if(result is OkObjectResult ok) {
                var code=JsonSerializer.SerializeToElement(ok.Value).GetProperty("id").GetString();
                var order=await db.DonHangs.AsNoTracking().SingleAsync(o=>o.MaDonHang==code);
                TempData["ThongBao"]="Đã tạo đơn và hóa đơn, cập nhật tồn kho.";
                return RedirectToAction("ChiTiet","QuanLyDonHang",new {id=order.DonHangId});
            }
            ModelState.AddModelError("",Loi(result));
        }
        model.BienThes=await BienTheQuery().Where(v=>v.TrangThai==true&&v.SanPham.TrangThai!="NgungBan").ToListAsync();
        return View(model);
    }
    public async Task<IActionResult> In(int id)
    {
        var invoice=await db.HoaDons.AsNoTracking().Include(h=>h.DonHang).ThenInclude(o=>o.ChiTietDonHangs).SingleOrDefaultAsync(h=>h.HoaDonId==id);
        return invoice==null?NotFound():View(invoice);
    }

}
