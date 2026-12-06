using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;
using System.Security.Claims;

namespace QuanLyBanQuanAo.Controllers
{
    public class GioHangController : Controller
    {
        private readonly QuanLyBanQuanAoContext db;

        public GioHangController(QuanLyBanQuanAoContext context)
        {
            db = context;
        }

        // Lấy KhachHangId của khách đang đăng nhập (0 nếu chưa đăng nhập hoặc không phải khách hàng)
        private Task<int> LayHoacTaoKhachHangIdAsync()
        {
            var claim = User.FindFirst("KhachHangId");
            return Task.FromResult(claim != null && int.TryParse(claim.Value, out int id) ? id : 0);
        }

        // Đường dẫn trang khách vừa bấm (cùng máy chủ), dùng để quay lại sau khi đăng nhập
        private string DuongDanTrangTruoc()
        {
            if (Uri.TryCreate(Request.Headers["Referer"].ToString(), UriKind.Absolute, out var uri)
                && string.Equals(uri.Host, Request.Host.Host, StringComparison.OrdinalIgnoreCase))
            {
                return uri.PathAndQuery;
            }
            return "/";
        }

        // 1. XEM GIỎ HÀNG: GET: /GioHang
        [Authorize(Roles = "KhachHang")]
        public async Task<IActionResult> Index()
        {
            int khachHangId = await LayHoacTaoKhachHangIdAsync();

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

            if (gioHang == null)
            {
                gioHang = new GioHang
                {
                    KhachHangId = khachHangId,
                    NgayTao = DateTime.Now,
                    NgayCapNhat = DateTime.Now
                };
                db.GioHangs.Add(gioHang);
                await db.SaveChangesAsync();
            }

            return View(gioHang);
        }

        // 2. THÊM VÀO GIỎ HÀNG: POST: /GioHang/ThemVaoGio
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemVaoGio(int bienTheId, int soLuong = 1, bool muaNgay = false)
        {
            // Quay lại đúng trang người dùng vừa bấm (chỉ chấp nhận cùng máy chủ)
            IActionResult QuayLai()
            {
                if (Uri.TryCreate(Request.Headers["Referer"].ToString(), UriKind.Absolute, out var uri)
                    && string.Equals(uri.Host, Request.Host.Host, StringComparison.OrdinalIgnoreCase))
                {
                    return LocalRedirect(uri.PathAndQuery);
                }
                return RedirectToAction(nameof(Index));
            }

            // Phải đăng nhập bằng tài khoản khách hàng mới có giỏ hàng
            if (!(User.Identity?.IsAuthenticated ?? false))
            {
                TempData["ThongBaoDangNhap"] = "Vui lòng đăng nhập để thêm sản phẩm vào giỏ hàng.";
                return RedirectToAction("Index", "DangNhap", new { returnUrl = DuongDanTrangTruoc() });
            }
            if (!User.IsInRole("KhachHang"))
            {
                TempData["LoiGioHang"] = "Chỉ tài khoản khách hàng mới có thể mua hàng.";
                return QuayLai();
            }

            if (soLuong < 1) soLuong = 1;

            // Phân loại phải tồn tại, đang bán và còn hàng
            var bienThe = await db.BienTheSanPhams
                .AsNoTracking()
                .Include(b => b.SanPham)
                .Include(b => b.MauSac)
                .Include(b => b.KichCo)
                .FirstOrDefaultAsync(b => b.BienTheId == bienTheId && b.TrangThai != false);
            if (bienThe == null)
            {
                TempData["LoiGioHang"] = "Phân loại sản phẩm này không còn tồn tại.";
                return QuayLai();
            }
            if (bienThe.SoLuongTon <= 0)
            {
                TempData["LoiGioHang"] = "Sản phẩm này đã hết hàng.";
                return QuayLai();
            }

            int khachHangId = await LayHoacTaoKhachHangIdAsync();

            // Tìm hoặc tạo giỏ hàng cho khách hàng
            var gioHang = await db.GioHangs.FirstOrDefaultAsync(g => g.KhachHangId == khachHangId);
            if (gioHang == null)
            {
                gioHang = new GioHang
                {
                    KhachHangId = khachHangId,
                    NgayTao = DateTime.Now,
                    NgayCapNhat = DateTime.Now
                };
                db.GioHangs.Add(gioHang);
                await db.SaveChangesAsync();
            }

            // Kiểm tra phân loại này đã có trong giỏ chưa
            var chiTiet = await db.ChiTietGioHangs
                .FirstOrDefaultAsync(c => c.GioHangId == gioHang.GioHangId && c.BienTheId == bienTheId);

            // Tổng số lượng trong giỏ không được vượt quá tồn kho
            int daCoTrongGio = chiTiet?.SoLuong ?? 0;
            if (daCoTrongGio + soLuong > bienThe.SoLuongTon)
            {
                // "Mua ngay" mà sản phẩm đã có sẵn trong giỏ: đi thẳng tới thanh toán
                if (muaNgay && daCoTrongGio > 0)
                {
                    return RedirectToAction("DatHang", "DonHang");
                }
                int conThem = Math.Max(0, bienThe.SoLuongTon - daCoTrongGio);
                TempData["LoiGioHang"] = conThem == 0
                    ? $"Trong giỏ bạn đã có {daCoTrongGio} sản phẩm này, bằng số lượng còn lại trong kho."
                    : $"Chỉ còn {bienThe.SoLuongTon} sản phẩm, bạn có thể thêm tối đa {conThem} sản phẩm nữa.";
                return QuayLai();
            }

            if (chiTiet != null)
            {
                chiTiet.SoLuong += soLuong;
            }
            else
            {
                chiTiet = new ChiTietGioHang
                {
                    GioHangId = gioHang.GioHangId,
                    BienTheId = bienTheId,
                    SoLuong = soLuong,
                    NgayThem = DateTime.Now
                };
                db.ChiTietGioHangs.Add(chiTiet);
            }

            gioHang.NgayCapNhat = DateTime.Now;
            await db.SaveChangesAsync();

            TempData["ThongBaoGioHang"] = $"Đã thêm \"{bienThe.SanPham.TenSanPham}\" (màu {bienThe.MauSac.TenMau}, size {bienThe.KichCo.TenKichCo}) vào giỏ hàng 🌸";
            if (muaNgay)
            {
                // Mua ngay: sang trang đặt hàng / chọn hình thức thanh toán
                return RedirectToAction("DatHang", "DonHang");
            }

            return QuayLai();
        }

        // 3. CẬP NHẬT SỐ LƯỢNG: POST: /GioHang/CapNhatSoLuong
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "KhachHang")]
        public async Task<IActionResult> CapNhatSoLuong(int chiTietGioHangId, int soLuong)
        {
            int khId = await LayHoacTaoKhachHangIdAsync();
            var item = await db.ChiTietGioHangs
                .Include(c => c.GioHang)
                .FirstOrDefaultAsync(c => c.ChiTietGioHangId == chiTietGioHangId && c.GioHang.KhachHangId == khId);
            if (item != null)
            {
                if (soLuong > 0)
                {
                    item.SoLuong = soLuong;
                }
                else
                {
                    db.ChiTietGioHangs.Remove(item);
                }
                await db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // 4. XÓA MẶT HÀNG KHỎI GIỎ: POST: /GioHang/XoaKhoiGio
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "KhachHang")]
        public async Task<IActionResult> XoaKhoiGio(int chiTietGioHangId)
        {
            int khId = await LayHoacTaoKhachHangIdAsync();
            var item = await db.ChiTietGioHangs
                .Include(c => c.GioHang)
                .FirstOrDefaultAsync(c => c.ChiTietGioHangId == chiTietGioHangId && c.GioHang.KhachHangId == khId);
            if (item != null)
            {
                db.ChiTietGioHangs.Remove(item);
                await db.SaveChangesAsync();
                TempData["ThongBaoGioHang"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}