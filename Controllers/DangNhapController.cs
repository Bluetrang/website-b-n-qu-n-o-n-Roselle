using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using QuanLyBanQuanAo.Helpers;
using QuanLyBanQuanAo.Models;

namespace QuanLyBanQuanAo.Controllers
{
    // 3 cổng đăng nhập riêng: Khách hàng (Index), Nhân viên (NhanVien), Chủ shop (ChuShop).
    public class DangNhapController : Controller
    {
        private enum Cong { KhachHang, NhanVien, ChuShop }

        private const string SaiThongTin = "Tài khoản hoặc mật khẩu không chính xác.";
        private readonly QuanLyBanQuanAoContext db;
        private readonly IMemoryCache cache;
        private readonly PasswordHasher<TaiKhoan> passwordHasher = new();

        public DangNhapController(QuanLyBanQuanAoContext context, IMemoryCache memoryCache)
        {
            db = context;
            cache = memoryCache;
        }

        // Đã đăng nhập đúng vai trò của cổng này thì vào thẳng; đang đăng nhập vai trò khác thì đăng xuất để đăng nhập lại.
        private async Task<IActionResult?> XuLyDaDangNhap(Cong cong)
        {
            if (User.Identity?.IsAuthenticated != true) return null;
            var vt = VaiTroNoiBo.ChuanHoaVaiTro(User.FindFirst(ClaimTypes.Role)?.Value);
            var dung = cong switch
            {
                Cong.KhachHang => vt == "KhachHang",
                Cong.NhanVien => vt == "BanHang" || vt == "Kho",
                _ => vt == "QuanTri"
            };
            if (dung) return TrangChuTheoVaiTro(vt);
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return null;
        }

        // Dữ liệu cũ có thể ghi "Hoạt động", "1"... thay cho "HoatDong".
        private static bool LaHoatDong(string? trangThai)
        {
            var t = (trangThai ?? "").Trim().ToLowerInvariant().Replace(" ", "");
            return t == "hoatdong" || t == "hoạtđộng" || t == "1" || t == "active";
        }

        private static bool LaDangLam(string? trangThai)
        {
            var t = (trangThai ?? "").Trim().ToLowerInvariant().Replace(" ", "");
            return t == "danglam" || t == "đanglàmviệc" || t == "1" || t == "active";
        }

        // ---------- Cổng KHÁCH HÀNG ----------
        [HttpGet]
        public async Task<IActionResult> Index(string? returnUrl)
        {
            var daVao = await XuLyDaDangNhap(Cong.KhachHang);
            if (daVao != null) return daVao;
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Index(string? tenDangNhap, string? matKhau, string? returnUrl, bool ghiNho = false)
            => XuLyDangNhap(Cong.KhachHang, "Index", tenDangNhap, matKhau, returnUrl, ghiNho);

        // ---------- Cổng NHÂN VIÊN (bán hàng, kho) ----------
        [HttpGet]
        [ActionName("NhanVien")]
        public async Task<IActionResult> NhanVienGet(string? returnUrl)
        {
            var daVao = await XuLyDaDangNhap(Cong.NhanVien);
            if (daVao != null) return daVao;
            ViewBag.ReturnUrl = returnUrl;
            return View("NhanVien");
        }

        [HttpPost]
        [ActionName("NhanVien")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> NhanVienPost(string? tenDangNhap, string? matKhau, string? returnUrl, bool ghiNho = false)
            => XuLyDangNhap(Cong.NhanVien, "NhanVien", tenDangNhap, matKhau, returnUrl, ghiNho);

        // ---------- Cổng CHỦ SHOP ----------
        [HttpGet]
        [ActionName("ChuShop")]
        public async Task<IActionResult> ChuShopGet(string? returnUrl)
        {
            var daVao = await XuLyDaDangNhap(Cong.ChuShop);
            if (daVao != null) return daVao;
            ViewBag.ReturnUrl = returnUrl;
            return View("ChuShop");
        }

        [HttpPost]
        [ActionName("ChuShop")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> ChuShopPost(string? tenDangNhap, string? matKhau, string? returnUrl, bool ghiNho = false)
            => XuLyDangNhap(Cong.ChuShop, "ChuShop", tenDangNhap, matKhau, returnUrl, ghiNho);

        // Trang thông báo khi đăng nhập nhưng không đủ quyền
        [HttpGet]
        public IActionResult TuChoi() => View();

        // Mỗi vai trò có giao diện riêng sau khi đăng nhập
        private IActionResult TrangChuTheoVaiTro(string? vaiTro)
        {
            if (vaiTro == "QuanTri" || vaiTro == "BanHang" || vaiTro == "Kho" || vaiTro == "QuanLyKho")
                return RedirectToAction("Index", "TongQuan", new { area = "NoiBo" });
            return RedirectToAction("Index", "Home");
        }

        private IActionResult Loi(string viewName, string thongBao, string? tenDangNhap, string? returnUrl)
        {
            ViewBag.Loi = thongBao;
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.TenDangNhap = tenDangNhap;
            return View(viewName);
        }

        private async Task<IActionResult> XuLyDangNhap(Cong cong, string viewName, string? tenDangNhap, string? matKhau, string? returnUrl, bool ghiNho)
        {
            tenDangNhap = (tenDangNhap ?? "").Trim();
            if (tenDangNhap.Length == 0 || string.IsNullOrEmpty(matKhau))
                return Loi(viewName, "Vui lòng nhập tên đăng nhập/email và mật khẩu.", tenDangNhap, returnUrl);

            var key = "dangnhap:" + HttpContext.Connection.RemoteIpAddress;
            int solan = cache.Get<int>(key);
            if (solan >= 10)
                return Loi(viewName, "Bạn đã thử quá nhiều lần. Vui lòng thử lại sau 5 phút.", tenDangNhap, returnUrl);
            cache.Set(key, solan + 1, TimeSpan.FromMinutes(5));

            // Số điện thoại có thể được lưu ở dạng 0xxxxxxxxx hoặc +84...: thử cả hai cách viết.
            var chuanHoa = tenDangNhap.Contains('@') ? tenDangNhap : VaiTroNoiBo.ChuanHoaSoDienThoai(tenDangNhap);
            var taiKhoan = await db.TaiKhoans
                .Include(t => t.VaiTro)
                .FirstOrDefaultAsync(t => t.TenDangNhap == tenDangNhap || t.TenDangNhap == chuanHoa || t.Email == tenDangNhap);
            if (taiKhoan == null)
                return Loi(viewName, SaiThongTin, tenDangNhap, returnUrl);

            // Kiểm tra mật khẩu trước, rồi mới báo tình trạng tài khoản.
            PasswordVerificationResult ketQua;
            try { ketQua = passwordHasher.VerifyHashedPassword(taiKhoan, taiKhoan.MatKhauHash, matKhau); }
            catch (FormatException) { ketQua = PasswordVerificationResult.Failed; }
            if (ketQua == PasswordVerificationResult.Failed)
                return Loi(viewName, SaiThongTin, tenDangNhap, returnUrl);

            var vaiTro = VaiTroNoiBo.ChuanHoaVaiTro(taiKhoan.VaiTro?.TenVaiTro);
            if (string.IsNullOrWhiteSpace(vaiTro))
                return Loi(viewName, "Tài khoản chưa được gán vai trò hợp lệ.", tenDangNhap, returnUrl);

            // Đúng cổng mới được vào: mỗi vai trò có một trang đăng nhập riêng.
            string? sai = cong switch
            {
                Cong.KhachHang when vaiTro != "KhachHang" =>
                    vaiTro == "QuanTri" ? "Đây là tài khoản chủ shop. Vui lòng đăng nhập ở Cổng chủ shop."
                                        : "Đây là tài khoản nhân viên. Vui lòng đăng nhập ở Cổng nhân viên.",
                Cong.NhanVien when vaiTro != "BanHang" && vaiTro != "Kho" =>
                    vaiTro == "QuanTri" ? "Đây là tài khoản chủ shop. Vui lòng đăng nhập ở Cổng chủ shop."
                                        : "Đây là tài khoản khách hàng. Vui lòng đăng nhập ở Cổng khách hàng.",
                Cong.ChuShop when vaiTro != "QuanTri" =>
                    vaiTro == "KhachHang" ? "Đây là tài khoản khách hàng. Vui lòng đăng nhập ở Cổng khách hàng."
                                          : "Đây là tài khoản nhân viên. Vui lòng đăng nhập ở Cổng nhân viên.",
                _ => null
            };
            if (sai != null)
                return Loi(viewName, sai, tenDangNhap, returnUrl);

            if (!LaHoatDong(taiKhoan.TrangThai))
            {
                var thongBao = cong == Cong.KhachHang
                    ? "Tài khoản đã bị khóa. Vui lòng liên hệ cửa hàng."
                    : "Tài khoản đang chờ chủ shop duyệt hoặc đã bị khóa. Vui lòng liên hệ chủ shop.";
                return Loi(viewName, thongBao, tenDangNhap, returnUrl);
            }

            var khachHang = await db.KhachHangs.FirstOrDefaultAsync(k => k.TaiKhoanId == taiKhoan.TaiKhoanId);
            var nhanVien = await db.NhanViens.FirstOrDefaultAsync(n => n.TaiKhoanId == taiKhoan.TaiKhoanId);

            if (vaiTro == "KhachHang" && khachHang == null)
                return Loi(viewName, "Hồ sơ khách hàng chưa được khởi tạo. Vui lòng liên hệ hỗ trợ.", tenDangNhap, returnUrl);

            // Tài khoản chủ shop tạo trực tiếp bằng SQL có thể chưa có hồ sơ nhân viên: tự tạo ở lần đăng nhập đầu.
            if (vaiTro == "QuanTri" && nhanVien == null)
            {
                nhanVien = new NhanVien
                {
                    TaiKhoanId = taiKhoan.TaiKhoanId,
                    HoTen = taiKhoan.TenDangNhap,
                    ChucVu = taiKhoan.VaiTro!.TenVaiTro,
                    TrangThai = "DangLam",
                    NgayVaoLam = DateTime.Now
                };
                db.NhanViens.Add(nhanVien);
                await db.SaveChangesAsync();
            }
            if (vaiTro != "KhachHang" && nhanVien == null)
                return Loi(viewName, "Hồ sơ nhân viên chưa được khởi tạo. Vui lòng liên hệ chủ shop.", tenDangNhap, returnUrl);
            if (nhanVien != null && !LaDangLam(nhanVien.TrangThai))
                return Loi(viewName, "Tài khoản nhân viên hiện không còn hoạt động.", tenDangNhap, returnUrl);

            if (ketQua == PasswordVerificationResult.SuccessRehashNeeded)
            {
                taiKhoan.MatKhauHash = passwordHasher.HashPassword(taiKhoan, matKhau);
                await db.SaveChangesAsync();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, taiKhoan.TaiKhoanId.ToString()),
                new Claim(ClaimTypes.Name, khachHang?.HoTen ?? nhanVien?.HoTen ?? taiKhoan.TenDangNhap),
                new Claim(ClaimTypes.Role, vaiTro)
            };
            if (khachHang != null)
                claims.Add(new Claim("KhachHangId", khachHang.KhachHangId.ToString()));
            if (nhanVien != null)
                claims.Add(new Claim("NhanVienId", nhanVien.NhanVienId.ToString()));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var properties = new AuthenticationProperties { IsPersistent = ghiNho };
            if (ghiNho)
                properties.ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity), properties);
            cache.Remove(key);

            // Chỉ quay lại đường dẫn cũ khi nó phù hợp với vai trò vừa đăng nhập
            // (tránh đưa khách vào /TongQuan hoặc đưa nhân viên về trang khách).
            var laNoiBo = vaiTro == "QuanTri" || vaiTro == "BanHang" || vaiTro == "Kho" || vaiTro == "QuanLyKho";
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                var duongDanNoiBo = returnUrl.StartsWith("/NoiBo", StringComparison.OrdinalIgnoreCase);
                var duongDanCu = returnUrl.StartsWith("/TongQuan", StringComparison.OrdinalIgnoreCase)
                              || returnUrl.StartsWith("/CongVao", StringComparison.OrdinalIgnoreCase)
                              || returnUrl.StartsWith("/DangNhap", StringComparison.OrdinalIgnoreCase);
                if (!duongDanCu && duongDanNoiBo == laNoiBo)
                    return Redirect(returnUrl);
            }
            return TrangChuTheoVaiTro(vaiTro);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangXuat()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "CongVao");
        }
    }
}
