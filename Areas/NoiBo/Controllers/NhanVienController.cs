using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;
namespace QuanLyBanQuanAo.Areas.NoiBo.Controllers;

// Chỉ chủ cửa hàng: duyệt tài khoản nhân viên đăng ký, phân quyền, khóa/mở khóa, đặt lại mật khẩu.
[Authorize(Roles="QuanTri")]
[Area("NoiBo")]
public class NhanVienController : NoiBoController
{
    public NhanVienController(QuanLyBanQuanAoContext context):base(context){}

    public async Task<IActionResult> Index()
    {
        var ds=await db.NhanViens.AsNoTracking().Include(n=>n.TaiKhoan).ThenInclude(t=>t.VaiTro).ToListAsync();
        // Tài khoản chờ duyệt lên đầu.
        return View(ds.OrderBy(n=>n.TaiKhoan.TrangThai=="HoatDong").ThenByDescending(n=>n.NhanVienId).ToList());
    }

    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Duyet(int id)
    {
        var nv=await db.NhanViens.Include(n=>n.TaiKhoan).SingleOrDefaultAsync(n=>n.NhanVienId==id);
        if(nv==null)return NotFound();
        nv.TaiKhoan.TrangThai="HoatDong";nv.TrangThai="DangLam";
        await db.SaveChangesAsync();
        TempData["ThongBao"]="Đã kích hoạt tài khoản của "+nv.HoTen+".";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Khoa(int id)
    {
        if(id==StaffId){TempData["Loi"]="Bạn không thể tự khóa tài khoản của mình.";return RedirectToAction(nameof(Index));}
        var nv=await db.NhanViens.Include(n=>n.TaiKhoan).SingleOrDefaultAsync(n=>n.NhanVienId==id);
        if(nv==null)return NotFound();
        nv.TaiKhoan.TrangThai="Khoa";
        await db.SaveChangesAsync();
        TempData["ThongBao"]="Đã khóa tài khoản của "+nv.HoTen+".";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> DoiVaiTro(int id,string viTri)
    {
        if(id==StaffId){TempData["Loi"]="Bạn không thể tự đổi vai trò của mình.";return RedirectToAction(nameof(Index));}
        if(viTri!="BanHang"&&viTri!="Kho"&&viTri!="QuanTri"){TempData["Loi"]="Vai trò không hợp lệ.";return RedirectToAction(nameof(Index));}
        var role=await db.VaiTros.FirstOrDefaultAsync(r=>r.TenVaiTro==viTri||(viTri=="Kho"&&r.TenVaiTro=="QuanLyKho"));
        var nv=await db.NhanViens.Include(n=>n.TaiKhoan).SingleOrDefaultAsync(n=>n.NhanVienId==id);
        if(role==null||nv==null)return NotFound();
        nv.TaiKhoan.VaiTroId=role.VaiTroId;nv.ChucVu=role.TenVaiTro;
        await db.SaveChangesAsync();
        TempData["ThongBao"]="Đã đổi vai trò của "+nv.HoTen+".";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> DatLaiMatKhau(int id,string matKhauMoi)
    {
        if(string.IsNullOrEmpty(matKhauMoi)||matKhauMoi.Length<8||matKhauMoi.Length>100){TempData["Loi"]="Mật khẩu mới cần từ 8 đến 100 ký tự.";return RedirectToAction(nameof(Index));}
        var nv=await db.NhanViens.Include(n=>n.TaiKhoan).SingleOrDefaultAsync(n=>n.NhanVienId==id);
        if(nv==null)return NotFound();
        nv.TaiKhoan.MatKhauHash=new PasswordHasher<TaiKhoan>().HashPassword(nv.TaiKhoan,matKhauMoi);
        await db.SaveChangesAsync();
        TempData["ThongBao"]="Đã đặt lại mật khẩu cho "+nv.HoTen+".";
        return RedirectToAction(nameof(Index));
    }
}
