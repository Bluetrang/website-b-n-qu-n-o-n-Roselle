using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;

namespace QuanLyBanQuanAo.Controllers
{
    [Authorize(Roles = "KhachHang")]
    public class DonHangController : Controller
    {
        private readonly QuanLyBanQuanAoContext db;
        private readonly Microsoft.Extensions.Options.IOptions<CauHinhThanhToan> cauHinh;
        private readonly IWebHostEnvironment env;

        public DonHangController(QuanLyBanQuanAoContext context, Microsoft.Extensions.Options.IOptions<CauHinhThanhToan> cauHinh, IWebHostEnvironment env)
        {
            db = context;
            this.cauHinh = cauHinh;
            this.env = env;
        }

        private int GetKhachHangId()
        {
            var claim = User.FindFirst("KhachHangId");
            return claim != null ? int.Parse(claim.Value) : 0;
        }

        // GET: Đặt hàng
        public async Task<IActionResult> DatHang()
        {
            int khachHangId = GetKhachHangId();
            var khachHang = await db.KhachHangs.FindAsync(khachHangId);
            var gioHang = await db.GioHangs
                .Include(g => g.ChiTietGioHangs)
                    .ThenInclude(c => c.BienThe)
                        .ThenInclude(b => b.SanPham)
                .Include(g => g.ChiTietGioHangs)
                    .ThenInclude(c => c.BienThe)
                        .ThenInclude(b => b.KichCo)
                .Include(g => g.ChiTietGioHangs)
                    .ThenInclude(c => c.BienThe)
                        .ThenInclude(b => b.MauSac)
                .FirstOrDefaultAsync(g => g.KhachHangId == khachHangId);

            if (gioHang == null || !gioHang.ChiTietGioHangs.Any())
            {
                return RedirectToAction("Index", "GioHang");
            }

            ViewBag.KhachHang = khachHang;
            return View(gioHang);
        }

        private static readonly string[] PhuongThucHopLe = { "COD", "CHUYENKHOAN", "MOMO" };

        // POST: Xử lý Đặt hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatHang(string hoTenNguoiNhan, string soDienThoaiNhan, string diaChiNhan, string phuongThucThanhToan, string? ghiChu)
        {
            int khachHangId = GetKhachHangId();
            var gioHang = await db.GioHangs
                .Include(g => g.ChiTietGioHangs)
                    .ThenInclude(c => c.BienThe)
                        .ThenInclude(b => b.SanPham)
                .Include(g => g.ChiTietGioHangs)
                    .ThenInclude(c => c.BienThe)
                        .ThenInclude(b => b.KichCo)
                .Include(g => g.ChiTietGioHangs)
                    .ThenInclude(c => c.BienThe)
                        .ThenInclude(b => b.MauSac)
                .FirstOrDefaultAsync(g => g.KhachHangId == khachHangId);

            if (gioHang == null || !gioHang.ChiTietGioHangs.Any())
            {
                return RedirectToAction("Index", "GioHang");
            }

            if (!PhuongThucHopLe.Contains(phuongThucThanhToan))
            {
                phuongThucThanhToan = "COD";
            }

            // Kiểm tra tồn kho trước khi tạo đơn
            foreach (var item in gioHang.ChiTietGioHangs)
            {
                if (item.BienThe == null || item.BienThe.TrangThai == false || item.BienThe.SoLuongTon < item.SoLuong)
                {
                    TempData["LoiGioHang"] = $"Sản phẩm \"{item.BienThe?.SanPham?.TenSanPham}\" ({item.BienThe?.MauSac?.TenMau}, size {item.BienThe?.KichCo?.TenKichCo}) không đủ số lượng trong kho. Vui lòng giảm số lượng hoặc bỏ khỏi giỏ.";
                    return RedirectToAction("Index", "GioHang");
                }
            }

            decimal tienHang = gioHang.ChiTietGioHangs.Sum(c => (c.BienThe?.GiaBan ?? c.BienThe?.SanPham?.GiaNiemYet ?? 0) * c.SoLuong);

            using var transaction = await db.Database.BeginTransactionAsync();
            try
            {
                var donHang = new DonHang
                {
                    MaDonHang = "ROS" + DateTime.Now.ToString("yyMMddHHmmss") + Random.Shared.Next(10, 100),
                    KhachHangId = khachHangId,
                    NgayDat = DateTime.Now,
                    HoTenNguoiNhan = hoTenNguoiNhan.Trim(),
                    SoDienThoaiNhan = soDienThoaiNhan.Trim(),
                    DiaChiNhan = diaChiNhan.Trim(),
                    PhuongThucThanhToan = phuongThucThanhToan,
                    TrangThaiDonHang = "ChoXacNhan",
                    TrangThaiThanhToan = "ChuaThanhToan",
                    TienHang = tienHang,
                    TienGiam = 0,
                    PhiVanChuyen = 0,
                    TongTien = tienHang,
                    GhiChu = ghiChu
                };

                db.DonHangs.Add(donHang);
                await db.SaveChangesAsync();

                foreach (var item in gioHang.ChiTietGioHangs)
                {
                    var chiTietDonHang = new ChiTietDonHang
                    {
                        DonHangId = donHang.DonHangId,
                        BienTheId = item.BienTheId,
                        TenSanPhamLucMua = item.BienThe?.SanPham?.TenSanPham ?? "",
                        SkulucMua = item.BienThe?.Sku ?? "",
                        KichCoLucMua = item.BienThe?.KichCo?.TenKichCo ?? "",
                        MauSacLucMua = item.BienThe?.MauSac?.TenMau ?? "",
                        SoLuong = item.SoLuong,
                        DonGiaLucMua = item.BienThe?.GiaBan ?? item.BienThe?.SanPham?.GiaNiemYet ?? 0
                    };
                    db.ChiTietDonHangs.Add(chiTietDonHang);

                    // Trừ tồn kho
                    if (item.BienThe != null)
                    {
                        item.BienThe.SoLuongTon -= item.SoLuong;
                    }
                }

                // Ghi nhận giao dịch thanh toán (chờ thanh toán)
                db.ThanhToans.Add(new ThanhToan
                {
                    DonHangId = donHang.DonHangId,
                    CongThanhToan = phuongThucThanhToan,
                    SoTien = tienHang,
                    TrangThai = "ChoThanhToan"
                });

                // Xóa giỏ hàng sau khi đặt thành công
                db.ChiTietGioHangs.RemoveRange(gioHang.ChiTietGioHangs);
                await db.SaveChangesAsync();

                await transaction.CommitAsync();

                if (phuongThucThanhToan == "COD")
                {
                    TempData["ThongBao"] = $"Đặt hàng thành công! Mã đơn {donHang.MaDonHang}. Bạn sẽ thanh toán khi nhận hàng. Cảm ơn bạn đã lựa chọn ROSELLE 🌸";
                    return RedirectToAction(nameof(ChiTiet), new { id = donHang.DonHangId });
                }

                // Chuyển khoản / MoMo: sang trang hướng dẫn thanh toán
                return RedirectToAction(nameof(ThanhToan), new { id = donHang.DonHangId });
            }
            catch
            {
                await transaction.RollbackAsync();
                ViewBag.Loi = "Đặt hàng thất bại. Vui lòng kiểm tra lại.";
                ViewBag.KhachHang = await db.KhachHangs.FindAsync(khachHangId);
                return View(gioHang);
            }
        }

        // Trang hướng dẫn thanh toán chuyển khoản / MoMo
        public async Task<IActionResult> ThanhToan(int id)
        {
            int khachHangId = GetKhachHangId();
            var donHang = await db.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefaultAsync(d => d.DonHangId == id && d.KhachHangId == khachHangId);
            if (donHang == null) return NotFound();

            if (donHang.PhuongThucThanhToan == "COD" || donHang.TrangThaiThanhToan == "DaThanhToan")
            {
                return RedirectToAction(nameof(ChiTiet), new { id });
            }

            var cfg = cauHinh.Value;
            ViewBag.CauHinh = cfg;

            // Mã QR VietQR (ảnh tạo sẵn, tự điền số tiền + nội dung chuyển khoản)
            ViewBag.QrNganHang =
                $"https://img.vietqr.io/image/{Uri.EscapeDataString(cfg.NganHang.MaNganHang)}-{Uri.EscapeDataString(cfg.NganHang.SoTaiKhoan)}-compact2.png" +
                $"?amount={(long)donHang.TongTien}&addInfo={Uri.EscapeDataString(donHang.MaDonHang)}&accountName={Uri.EscapeDataString(cfg.NganHang.TenChuTaiKhoan)}";

            // Ảnh QR MoMo của shop (nếu đã đặt vào wwwroot/images)
            var duongDanQr = Path.Combine(env.WebRootPath ?? "", "images", cfg.Momo.AnhQR ?? "");
            ViewBag.CoAnhMomo = !string.IsNullOrEmpty(cfg.Momo.AnhQR) && System.IO.File.Exists(duongDanQr);

            return View(donHang);
        }

        // Khách báo "Tôi đã chuyển khoản" -> chờ shop kiểm tra và xác nhận
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DaChuyenKhoan(int id)
        {
            int khachHangId = GetKhachHangId();
            var donHang = await db.DonHangs
                .Include(d => d.ThanhToans)
                .FirstOrDefaultAsync(d => d.DonHangId == id && d.KhachHangId == khachHangId);
            if (donHang == null) return NotFound();

            if (donHang.PhuongThucThanhToan != "COD" && donHang.TrangThaiThanhToan == "ChuaThanhToan")
            {
                donHang.TrangThaiThanhToan = "ChoXacNhan";
                var gd = donHang.ThanhToans.OrderByDescending(t => t.ThanhToanId).FirstOrDefault();
                if (gd != null) gd.TrangThai = "ChoXacNhan";
                await db.SaveChangesAsync();
                TempData["ThongBao"] = "Cảm ơn bạn! Shop sẽ kiểm tra khoản chuyển và xác nhận đơn hàng trong thời gian sớm nhất 🌸";
            }
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        // Danh sách Đơn hàng của tôi
        public async Task<IActionResult> Index()
        {
            int khachHangId = GetKhachHangId();
            var dsDonHang = await db.DonHangs
                .Where(d => d.KhachHangId == khachHangId)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            return View(dsDonHang);
        }

        // Chi tiết đơn hàng
        public async Task<IActionResult> ChiTiet(int id)
        {
            int khachHangId = GetKhachHangId();
            var donHang = await db.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .Include(d => d.ThanhToans)
                .FirstOrDefaultAsync(d => d.DonHangId == id && d.KhachHangId == khachHangId);

            if (donHang == null) return NotFound();

            return View(donHang);
        }
    }
}