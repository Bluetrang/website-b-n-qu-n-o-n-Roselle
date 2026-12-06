using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;

namespace QuanLyBanQuanAo.Controllers
{
    // Trang thông tin tài khoản của người đang đăng nhập (khách hàng hoặc nhân viên)
    [Authorize]
    public class TaiKhoanController : Controller
    {
        private readonly QuanLyBanQuanAoContext db;
        private readonly PasswordHasher<TaiKhoan> passwordHasher = new();

        public TaiKhoanController(QuanLyBanQuanAoContext context) => db = context;

        private int LayTaiKhoanId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            return claim != null && int.TryParse(claim.Value, out int id) ? id : 0;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int id = LayTaiKhoanId();
            var taiKhoan = await db.TaiKhoans
                .Include(t => t.VaiTro)
                .Include(t => t.KhachHang)
                .Include(t => t.NhanVien)
                .FirstOrDefaultAsync(t => t.TaiKhoanId == id);
            if (taiKhoan == null) return RedirectToAction("Index", "DangNhap");

            if (taiKhoan.KhachHang != null)
            {
                int khId = taiKhoan.KhachHang.KhachHangId;
                ViewBag.SoDonHang = await db.DonHangs.CountAsync(d => d.KhachHangId == khId);
                ViewBag.DonDangXuLy = await db.DonHangs.CountAsync(d => d.KhachHangId == khId
                    && d.TrangThaiDonHang != "HoanThanh" && d.TrangThaiDonHang != "DaHuy");
            }
            return View(taiKhoan);
        }

        // Cập nhật thông tin cá nhân (khách hàng)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "KhachHang")]
        public async Task<IActionResult> CapNhat(string hoTen, string? soDienThoai, string? diaChi, DateTime? ngaySinh)
        {
            var claim = User.FindFirst("KhachHangId");
            int khId = claim != null && int.TryParse(claim.Value, out int v) ? v : 0;
            var kh = await db.KhachHangs.FirstOrDefaultAsync(k => k.KhachHangId == khId);
            if (kh == null) return NotFound();

            hoTen = hoTen?.Trim() ?? "";
            soDienThoai = soDienThoai?.Trim();
            diaChi = diaChi?.Trim();

            if (hoTen.Length == 0 || hoTen.Length > 150)
            {
                TempData["Loi"] = "Họ tên không được để trống và tối đa 150 ký tự.";
                return RedirectToAction(nameof(Index));
            }
            if (!string.IsNullOrEmpty(soDienThoai) && !Regex.IsMatch(soDienThoai, @"^[0-9+\- ]{9,20}$"))
            {
                TempData["Loi"] = "Số điện thoại không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }
            if (!string.IsNullOrEmpty(diaChi) && diaChi.Length > 300)
            {
                TempData["Loi"] = "Địa chỉ tối đa 300 ký tự.";
                return RedirectToAction(nameof(Index));
            }
            if (ngaySinh.HasValue && (ngaySinh.Value.Date > DateTime.Today || ngaySinh.Value.Year < 1900))
            {
                TempData["Loi"] = "Ngày sinh không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            kh.HoTen = hoTen;
            kh.SoDienThoai = string.IsNullOrEmpty(soDienThoai) ? null : soDienThoai;
            kh.DiaChi = string.IsNullOrEmpty(diaChi) ? null : diaChi;
            kh.NgaySinh = ngaySinh;
            await db.SaveChangesAsync();

            // Cập nhật tên hiển thị trên menu ngay (không cần đăng nhập lại)
            var ketQua = await HttpContext.AuthenticateAsync();
            var claims = User.Claims.Where(c => c.Type != ClaimTypes.Name).ToList();
            claims.Add(new Claim(ClaimTypes.Name, hoTen));
            var identity = new ClaimsIdentity(claims, User.Identity!.AuthenticationType);
            await HttpContext.SignInAsync(new ClaimsPrincipal(identity), ketQua.Properties);

            TempData["ThongBao"] = "Đã lưu thông tin tài khoản.";
            return RedirectToAction(nameof(Index));
        }

        // Đổi mật khẩu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhau(string matKhauCu, string matKhauMoi, string xacNhanMatKhau)
        {
            var taiKhoan = await db.TaiKhoans.FirstOrDefaultAsync(t => t.TaiKhoanId == LayTaiKhoanId());
            if (taiKhoan == null) return RedirectToAction("Index", "DangNhap");

            if (string.IsNullOrEmpty(matKhauCu) || string.IsNullOrEmpty(matKhauMoi))
            {
                TempData["LoiMatKhau"] = "Vui lòng nhập đầy đủ mật khẩu.";
            }
            else if (passwordHasher.VerifyHashedPassword(taiKhoan, taiKhoan.MatKhauHash, matKhauCu) == PasswordVerificationResult.Failed)
            {
                TempData["LoiMatKhau"] = "Mật khẩu hiện tại không đúng.";
            }
            else if (matKhauMoi.Length < 8)
            {
                TempData["LoiMatKhau"] = "Mật khẩu mới phải có ít nhất 8 ký tự.";
            }
            else if (matKhauMoi != xacNhanMatKhau)
            {
                TempData["LoiMatKhau"] = "Mật khẩu xác nhận không khớp.";
            }
            else
            {
                taiKhoan.MatKhauHash = passwordHasher.HashPassword(taiKhoan, matKhauMoi);
                await db.SaveChangesAsync();
                TempData["ThongBaoMatKhau"] = "Đã đổi mật khẩu thành công.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}