using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;

namespace QuanLyBanQuanAo.Controllers
{
    public class DangKyController : Controller
    {
        private readonly QuanLyBanQuanAoContext db;
        private readonly PasswordHasher<TaiKhoan> passwordHasher = new();

        public DangKyController(QuanLyBanQuanAoContext context) => db = context;

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            string hoTen, string soDienThoai, string email,
            string matKhau, string xacNhanMatKhau)
        {
            hoTen = hoTen?.Trim() ?? string.Empty;
            soDienThoai = soDienThoai?.Trim() ?? string.Empty;
            email = email?.Trim() ?? string.Empty;

            // Giữ lại thông tin đã nhập khi có lỗi (không giữ mật khẩu)
            ViewBag.HoTen = hoTen;
            ViewBag.SoDienThoai = soDienThoai;
            ViewBag.Email = email;

            if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(soDienThoai) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(matKhau))
            {
                ViewBag.Loi = "Vui lòng nhập đầy đủ thông tin.";
                return View();
            }

            if (hoTen.Length > 150 || soDienThoai.Length > 20 || email.Length > 255)
            {
                ViewBag.Loi = "Họ tên, số điện thoại hoặc email vượt quá độ dài cho phép.";
                return View();
            }

            if (!Regex.IsMatch(soDienThoai, @"^[0-9+\- ]{9,20}$"))
            {
                ViewBag.Loi = "Số điện thoại không hợp lệ.";
                return View();
            }

            if (!Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
            {
                ViewBag.Loi = "Email không hợp lệ.";
                return View();
            }

            if (matKhau.Length < 8)
            {
                ViewBag.Loi = "Mật khẩu phải có ít nhất 8 ký tự.";
                return View();
            }

            if (matKhau != xacNhanMatKhau)
            {
                ViewBag.Loi = "Mật khẩu xác nhận không khớp.";
                return View();
            }

            // TaiKhoan.TenDangNhap duoc dung lam so dien thoai dang nhap.
            if (await db.TaiKhoans.AnyAsync(t => t.TenDangNhap == soDienThoai))
            {
                ViewBag.Loi = "Số điện thoại đã được đăng ký.";
                return View();
            }

            if (await db.TaiKhoans.AnyAsync(t => t.Email == email))
            {
                ViewBag.Loi = "Email đã được sử dụng.";
                return View();
            }

            var vaiTro = await db.VaiTros.FirstOrDefaultAsync(v => v.TenVaiTro == "KhachHang");
            if (vaiTro == null)
            {
                ViewBag.Loi = "Không tìm thấy vai trò KhachHang trong bảng VaiTro.";
                return View();
            }

            await using var transaction = await db.Database.BeginTransactionAsync();
            try
            {
                var taiKhoan = new TaiKhoan
                {
                    VaiTroId = vaiTro.VaiTroId,
                    TenDangNhap = soDienThoai,
                    Email = email,
                    TrangThai = "HoatDong",
                    NgayTao = DateTime.Now
                };
                taiKhoan.MatKhauHash = passwordHasher.HashPassword(taiKhoan, matKhau);

                db.TaiKhoans.Add(taiKhoan);
                await db.SaveChangesAsync();

                var khachHang = new KhachHang
                {
                    TaiKhoanId = taiKhoan.TaiKhoanId,
                    HoTen = hoTen,
                    SoDienThoai = soDienThoai,
                    NgayDangKy = DateTime.Now,
                    DiemTichLuy = 0
                };
                db.KhachHangs.Add(khachHang);
                await db.SaveChangesAsync();

                db.GioHangs.Add(new GioHang
                {
                    KhachHangId = khachHang.KhachHangId,
                    NgayTao = DateTime.Now,
                    NgayCapNhat = DateTime.Now
                });
                await db.SaveChangesAsync();

                await transaction.CommitAsync();
                TempData["ThongBao"] = "Đăng ký thành công. Vui lòng đăng nhập.";
                return RedirectToAction("Index", "DangNhap");
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();
                ViewBag.Loi = "Không thể tạo tài khoản. Số điện thoại hoặc email có thể đã tồn tại.";
                return View();
            }
            catch
            {
                await transaction.RollbackAsync();
                ViewBag.Loi = "Đăng ký thất bại. Vui lòng thử lại.";
                return View();
            }
        }
    }
}
