using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using QuanLyBanQuanAo.Helpers;
using QuanLyBanQuanAo.Models;
using QuanLyBanQuanAo.ViewModels;

namespace QuanLyBanQuanAo.Controllers
{
    // Nhân viên tự đăng ký. Tài khoản tạo ở trạng thái "Khoa" (chờ duyệt);
    // chủ shop duyệt ở trang Nhân viên thì mới đăng nhập được.
    public class DangKyNhanVienController : Controller
    {
        private readonly QuanLyBanQuanAoContext db;
        private readonly IMemoryCache cache;

        public DangKyNhanVienController(QuanLyBanQuanAoContext context, IMemoryCache memoryCache)
        {
            db = context;
            cache = memoryCache;
        }

        [HttpGet]
        public IActionResult Index() => User.Identity?.IsAuthenticated == true
            ? RedirectToAction("Index", "DangNhap")
            : View(new DangKyNhanVienViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(DangKyNhanVienViewModel model)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "DangNhap");
            model.HoTen = (model.HoTen ?? "").Trim();
            model.Email = (model.Email ?? "").Trim();
            var phone = VaiTroNoiBo.ChuanHoaSoDienThoai(model.SoDienThoai);
            if (ModelState.IsValid && !Regex.IsMatch(phone, @"^0\d{9}$"))
                ModelState.AddModelError(nameof(model.SoDienThoai), "Số điện thoại cần đủ 10 chữ số, bắt đầu bằng 0.");
            if (model.ViTri != "BanHang" && model.ViTri != "Kho")
                ModelState.AddModelError(nameof(model.ViTri), "Vị trí không hợp lệ.");
            if (!ModelState.IsValid) return View(model);

            var key = "dangky:" + HttpContext.Connection.RemoteIpAddress;
            int solan = cache.Get<int>(key);
            if (solan >= 5)
            {
                ModelState.AddModelError("", "Bạn đã đăng ký quá nhiều lần. Vui lòng thử lại sau 1 giờ.");
                return View(model);
            }

            var viTri = model.ViTri;
            var role = await db.VaiTros.FirstOrDefaultAsync(r => r.TenVaiTro == viTri || (viTri == "Kho" && r.TenVaiTro == "QuanLyKho"));
            if (role == null)
            {
                ModelState.AddModelError("", "Hệ thống chưa có vai trò này. Vui lòng liên hệ chủ shop.");
                return View(model);
            }

            var email = model.Email;
            if (await db.TaiKhoans.AnyAsync(a => a.Email == email))
                ModelState.AddModelError(nameof(model.Email), "Email này đã được sử dụng.");
            if (await db.TaiKhoans.AnyAsync(a => a.TenDangNhap == phone) || await db.NhanViens.AnyAsync(n => n.SoDienThoai == phone))
                ModelState.AddModelError(nameof(model.SoDienThoai), "Số điện thoại này đã được đăng ký.");
            if (!ModelState.IsValid) return View(model);

            var account = new TaiKhoan { TenDangNhap = phone, Email = email, VaiTroId = role.VaiTroId, TrangThai = "Khoa", NgayTao = DateTime.Now };
            account.MatKhauHash = new PasswordHasher<TaiKhoan>().HashPassword(account, model.MatKhau);
            account.NhanVien = new NhanVien { HoTen = model.HoTen, SoDienThoai = phone, ChucVu = role.TenVaiTro, TrangThai = "DangLam", NgayVaoLam = DateTime.Now };
            db.TaiKhoans.Add(account);
            try { await db.SaveChangesAsync(); }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Không thể lưu đăng ký. Email hoặc số điện thoại có thể đã tồn tại, vui lòng kiểm tra lại.");
                return View(model);
            }
            cache.Set(key, solan + 1, TimeSpan.FromHours(1));
            TempData["ThongBao"] = "Đăng ký thành công! Tài khoản đang chờ chủ shop duyệt. Sau khi được duyệt, bạn đăng nhập bằng số điện thoại hoặc email vừa đăng ký.";
            return RedirectToAction("NhanVien", "DangNhap");
        }
    }
}
