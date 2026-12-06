using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;

namespace QuanLyBanQuanAo.Controllers
{
    [Authorize(Roles = "QuanTri,BanHang")]
    public class KhachHangController : Controller
    {
        private readonly QuanLyBanQuanAoContext db;

        public KhachHangController(QuanLyBanQuanAoContext context)
        {
            db = context;
        }

        // Hiển thị danh sách khách hàng
        public IActionResult Index(string tuKhoa)
        {
            var dsKhachHang = db.KhachHangs
                .Include(k => k.TaiKhoan)
                .AsQueryable();

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                dsKhachHang = dsKhachHang.Where(k =>
                    k.HoTen.Contains(tuKhoa) ||
                    k.SoDienThoai.Contains(tuKhoa));
            }

            return View(dsKhachHang.ToList());
        }

        // Xem chi tiết khách hàng
        public IActionResult ChiTiet(int id)
        {
            var khachHang = db.KhachHangs
                .Include(k => k.TaiKhoan)
                .FirstOrDefault(k => k.KhachHangId == id);

            if (khachHang == null)
                return NotFound();

            return View(khachHang);
        }

        // Hiển thị form sửa
        [Authorize(Roles = "QuanTri")]
        [HttpGet]
        public IActionResult Sua(int id)
        {
            var khachHang = db.KhachHangs
                .FirstOrDefault(k => k.KhachHangId == id);

            if (khachHang == null)
                return NotFound();

            return View(khachHang);
        }

        // Cập nhật thông tin khách hàng
        [Authorize(Roles = "QuanTri")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sua(
            int id,
            string hoTen,
            string soDienThoai,
            DateTime? ngaySinh,
            string diaChi)
        {
            var khachHang = db.KhachHangs
                .FirstOrDefault(k => k.KhachHangId == id);

            if (khachHang == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                ModelState.AddModelError("",
                    "Vui lòng nhập họ tên.");

                return View(khachHang);
            }

            khachHang.HoTen = hoTen.Trim();
            khachHang.SoDienThoai = soDienThoai?.Trim();
            khachHang.NgaySinh = ngaySinh;
            khachHang.DiaChi = diaChi?.Trim();

            db.SaveChanges();

            TempData["ThongBao"] = "Cập nhật khách hàng thành công.";

            return RedirectToAction("Index");
        }

        // Khóa tài khoản khách hàng
        [Authorize(Roles = "QuanTri")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Khoa(int id)
        {
            var khachHang = db.KhachHangs
                .Include(k => k.TaiKhoan)
                .FirstOrDefault(k => k.KhachHangId == id);

            if (khachHang == null)
                return NotFound();

            khachHang.TaiKhoan.TrangThai =
                khachHang.TaiKhoan.TrangThai == "HoatDong"
                ? "Khoa"
                : "HoatDong";

            db.SaveChanges();

            TempData["ThongBao"] = "Đã cập nhật trạng thái tài khoản.";

            return RedirectToAction("Index");
        }
    }
}