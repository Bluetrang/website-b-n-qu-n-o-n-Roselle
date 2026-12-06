using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;

namespace QuanLyBanQuanAo.Controllers
{
    [Authorize(Roles = "QuanTri,BanHang,Kho")]
    public class QuanLyDonHangController : Controller
    {
        private readonly QuanLyBanQuanAoContext db;

        public QuanLyDonHangController(QuanLyBanQuanAoContext context)
        {
            db = context;
        }

        // Danh sách đơn hàng
        public async Task<IActionResult> Index(string? trangThai)
        {
            var query = db.DonHangs
                .Include(d => d.KhachHang)
                .Include(d => d.ChiTietDonHangs)
                .AsQueryable();

            if (!string.IsNullOrEmpty(trangThai))
            {
                query = query.Where(d => d.TrangThaiDonHang == trangThai);
            }

            ViewBag.CurrentTab = trangThai ?? "TatCa";
            return View(await query.OrderByDescending(d => d.NgayDat).ToListAsync());
        }

        // Xem chi tiết & chuyển trạng thái
        public async Task<IActionResult> ChiTiet(int id)
        {
            var donHang = await db.DonHangs
                .Include(d => d.KhachHang)
                .Include(d => d.ThanhToans)
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(c => c.BienThe)
                .FirstOrDefaultAsync(d => d.DonHangId == id);

            if (donHang == null) return NotFound();
            return View(donHang);
        }

        // Cập nhật trạng thái đơn (Xác nhận -> Đóng gói -> Giao hàng -> Hoàn thành / Hủy)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(int donHangId, string trangThaiMoi)
        {
            var donHang = await db.DonHangs
                .Include(d => d.ThanhToans)
                .Include(d => d.ChiTietDonHangs).ThenInclude(c => c.BienThe)
                .FirstOrDefaultAsync(d => d.DonHangId == donHangId);
            if (donHang != null)
            {
                if (donHang.TrangThaiDonHang == "DaHuy" || donHang.TrangThaiDonHang == "HoanThanh")
                {
                    TempData["ThongBao"] = "Đơn hàng đã kết thúc, không thể đổi trạng thái.";
                    return RedirectToAction(nameof(ChiTiet), new { id = donHangId });
                }

                donHang.TrangThaiDonHang = trangThaiMoi;

                if (trangThaiMoi == "HoanThanh")
                {
                    // COD: thu tiền khi giao xong
                    DanhDauDaThanhToan(donHang);
                }
                else if (trangThaiMoi == "DaHuy")
                {
                    // Hoàn lại tồn kho
                    foreach (var ct in donHang.ChiTietDonHangs)
                    {
                        if (ct.BienThe != null) ct.BienThe.SoLuongTon += ct.SoLuong;
                    }
                }

                await db.SaveChangesAsync();
                TempData["ThongBao"] = $"Đã cập nhật trạng thái đơn hàng #{donHang.MaDonHang} thành: {ThanhToanHelper.TrangThaiDon(trangThaiMoi).Text}";
            }
            return RedirectToAction(nameof(ChiTiet), new { id = donHangId });
        }

        // Shop đã kiểm tra tiền về (chuyển khoản / MoMo) -> xác nhận đã thanh toán
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanThanhToan(int donHangId)
        {
            var donHang = await db.DonHangs
                .Include(d => d.ThanhToans)
                .FirstOrDefaultAsync(d => d.DonHangId == donHangId);
            if (donHang != null && donHang.TrangThaiThanhToan != "DaThanhToan")
            {
                DanhDauDaThanhToan(donHang);
                if (donHang.TrangThaiDonHang == "ChoXacNhan") donHang.TrangThaiDonHang = "DaXacNhan";
                await db.SaveChangesAsync();
                TempData["ThongBao"] = $"Đã xác nhận nhận tiền cho đơn #{donHang.MaDonHang}.";
            }
            return RedirectToAction(nameof(ChiTiet), new { id = donHangId });
        }

        private static void DanhDauDaThanhToan(DonHang donHang)
        {
            donHang.TrangThaiThanhToan = "DaThanhToan";
            var gd = donHang.ThanhToans.OrderByDescending(t => t.ThanhToanId).FirstOrDefault();
            if (gd != null)
            {
                gd.TrangThai = "ThanhCong";
                gd.ThoiGianThanhToan = DateTime.Now;
            }
        }
    }
}
