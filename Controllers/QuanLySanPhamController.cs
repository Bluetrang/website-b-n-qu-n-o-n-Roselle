using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;

namespace QuanLyBanQuanAo.Controllers
{
    [Authorize(Roles = "QuanTri,Kho,BanHang")]
    public class QuanLySanPhamController : Controller
    {
        private readonly QuanLyBanQuanAoContext db;
        private readonly IWebHostEnvironment env;

        public QuanLySanPhamController(QuanLyBanQuanAoContext context, IWebHostEnvironment environment)
        {
            db = context;
            env = environment;
        }

        public async Task<IActionResult> Index(string? tuKhoa, int? danhMucId)
        {
            var query = db.SanPhams
                .Include(s => s.DanhMuc)
                .Include(s => s.BienTheSanPhams)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                query = query.Where(s => s.TenSanPham.Contains(tuKhoa));
            }

            if (danhMucId.HasValue)
            {
                query = query.Where(s => s.DanhMucId == danhMucId.Value);
            }

            ViewBag.DanhMucs = await db.DanhMucs.Where(d => d.TrangThai == true).ToListAsync();
            return View(await query.OrderByDescending(s => s.SanPhamId).ToListAsync());
        }
        [HttpGet]
        public async Task<IActionResult> Them()
        {
            ViewBag.DanhMucId = new SelectList(await db.DanhMucs.Where(d => d.TrangThai == true).ToListAsync(), "DanhMucId", "TenDanhMuc");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Them(SanPham sanPham, IFormFile? fileAnh)
        {
            // Các trường này do hệ thống tự điền, không nhập trên form.
            ModelState.Remove(nameof(SanPham.DanhMuc));
            ModelState.Remove(nameof(SanPham.TrangThai));
            ModelState.Remove(nameof(SanPham.NgayTao));
            ModelState.Remove(nameof(SanPham.HinhAnhChinh));
            if (ModelState.IsValid)
            {
                if (fileAnh != null && fileAnh.Length > 0)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(fileAnh.FileName);
                    string uploadPath = Path.Combine(env.WebRootPath, "images");
                    if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                    string filePath = Path.Combine(uploadPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await fileAnh.CopyToAsync(stream);
                    }
                    sanPham.HinhAnhChinh = fileName;
                }

                sanPham.NgayTao = DateTime.Now;
                sanPham.TrangThai = "DangBan"; // Khớp chuẩn CSDL

                db.SanPhams.Add(sanPham);
                await db.SaveChangesAsync();

                TempData["ThongBao"] = "Thêm sản phẩm thành công! Hãy tạo thêm biến thể kích cỡ và màu sắc 🌸";
                return RedirectToAction(nameof(ThemBienThe), new { id = sanPham.SanPhamId });
            }

            ViewBag.DanhMucId = new SelectList(await db.DanhMucs.Where(d => d.TrangThai == true).ToListAsync(), "DanhMucId", "TenDanhMuc", sanPham.DanhMucId);
            return View(sanPham);
        }
        [HttpGet]
        public async Task<IActionResult> ThemBienThe(int id)
        {
            var sanPham = await db.SanPhams
                .Include(s => s.BienTheSanPhams)
                    .ThenInclude(b => b.KichCo)
                .Include(s => s.BienTheSanPhams)
                    .ThenInclude(b => b.MauSac)
                .FirstOrDefaultAsync(s => s.SanPhamId == id);

            if (sanPham == null) return NotFound();

            ViewBag.KichCoId = new SelectList(await db.KichCos.ToListAsync(), "KichCoId", "TenKichCo");
            ViewBag.MauSacId = new SelectList(await db.MauSacs.ToListAsync(), "MauSacId", "TenMau");
            return View(sanPham);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LuuBienThe(int sanPhamId, int kichCoId, int mauSacId, string sku, decimal giaBan, int soLuongTon)
        {
            var bienThe = new BienTheSanPham
            {
                SanPhamId = sanPhamId,
                KichCoId = kichCoId,
                MauSacId = mauSacId,
                Sku = sku.Trim(),
                GiaBan = giaBan,
                SoLuongTon = soLuongTon,
                MucCanhBaoTon = 5,
                TrangThai = true
            };

            db.BienTheSanPhams.Add(bienThe);
            await db.SaveChangesAsync();

            TempData["ThongBao"] = "Đã bổ sung biến thể mới thành công!";
            return RedirectToAction(nameof(ThemBienThe), new { id = sanPhamId });
        }
        // ---------- SỬA sản phẩm ----------
        [HttpGet]
        public async Task<IActionResult> Sua(int id)
        {
            var sp = await db.SanPhams.FindAsync(id);
            if (sp == null) return NotFound();
            ViewBag.DanhMucId = new SelectList(await db.DanhMucs.Where(d => d.TrangThai == true).ToListAsync(), "DanhMucId", "TenDanhMuc", sp.DanhMucId);
            return View(sp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sua(int id, SanPham model, IFormFile? fileAnh)
        {
            var sp = await db.SanPhams.FindAsync(id);
            if (sp == null) return NotFound();

            var ten = (model.TenSanPham ?? "").Trim();
            string? loi = null;
            if (ten.Length == 0) loi = "Vui lòng nhập tên sản phẩm.";
            else if (model.GiaNiemYet < 0) loi = "Giá niêm yết không hợp lệ.";
            else if (!await db.DanhMucs.AnyAsync(d => d.DanhMucId == model.DanhMucId)) loi = "Danh mục không tồn tại.";
            else if (fileAnh != null && fileAnh.Length > 0 && !(fileAnh.ContentType ?? "").StartsWith("image/")) loi = "Tệp tải lên phải là ảnh.";

            if (loi != null)
            {
                ViewBag.Loi = loi;
                model.SanPhamId = id;
                model.HinhAnhChinh = sp.HinhAnhChinh;
                ViewBag.DanhMucId = new SelectList(await db.DanhMucs.Where(d => d.TrangThai == true).ToListAsync(), "DanhMucId", "TenDanhMuc", model.DanhMucId);
                return View(model);
            }

            sp.TenSanPham = ten;
            sp.DanhMucId = model.DanhMucId;
            sp.GiaNiemYet = model.GiaNiemYet;
            sp.MoTa = model.MoTa;
            sp.HuongDanSize = model.HuongDanSize;

            if (fileAnh != null && fileAnh.Length > 0)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(fileAnh.FileName);
                string uploadPath = Path.Combine(env.WebRootPath, "images");
                if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);
                using (var stream = new FileStream(Path.Combine(uploadPath, fileName), FileMode.Create))
                {
                    await fileAnh.CopyToAsync(stream);
                }
                sp.HinhAnhChinh = fileName;
            }

            await db.SaveChangesAsync();
            TempData["ThongBao"] = "Đã cập nhật sản phẩm \"" + sp.TenSanPham + "\".";
            return RedirectToAction(nameof(Index));
        }

        // ---------- XÓA sản phẩm ----------
        // Sản phẩm đã có đơn hàng / phiếu nhập / kiểm kê thì không xóa hẳn (mất lịch sử) mà chuyển sang "Ngừng bán".
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var sp = await db.SanPhams.Include(s => s.BienTheSanPhams).FirstOrDefaultAsync(s => s.SanPhamId == id);
            if (sp == null) return NotFound();

            var bienTheIds = sp.BienTheSanPhams.Select(b => b.BienTheId).ToList();
            bool coLichSu =
                await db.ChiTietDonHangs.AnyAsync(c => bienTheIds.Contains(c.BienTheId)) ||
                await db.ChiTietPhieuNhaps.AnyAsync(c => bienTheIds.Contains(c.BienTheId)) ||
                await db.ChiTietFlashSales.AnyAsync(c => bienTheIds.Contains(c.BienTheId)) ||
                await db.KiemKes.AnyAsync(k => bienTheIds.Contains(k.BienTheId));

            if (coLichSu)
            {
                sp.TrangThai = "NgungBan";
                await db.SaveChangesAsync();
                TempData["ThongBao"] = "Sản phẩm \"" + sp.TenSanPham + "\" đã có đơn hàng hoặc phiếu nhập nên không thể xóa hẳn. Đã chuyển sang Ngừng bán.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                db.ChiTietGioHangs.RemoveRange(db.ChiTietGioHangs.Where(c => bienTheIds.Contains(c.BienTheId)));
                db.YeuThiches.RemoveRange(db.YeuThiches.Where(y => y.SanPhamId == id));
                db.DanhGiaSanPhams.RemoveRange(db.DanhGiaSanPhams.Where(d => d.SanPhamId == id));
                db.BienTheSanPhams.RemoveRange(sp.BienTheSanPhams);
                db.SanPhams.Remove(sp);
                await db.SaveChangesAsync();
                TempData["ThongBao"] = "Đã xóa sản phẩm \"" + sp.TenSanPham + "\".";
            }
            catch (DbUpdateException)
            {
                db.ChangeTracker.Clear();
                var again = await db.SanPhams.FindAsync(id);
                if (again != null) { again.TrangThai = "NgungBan"; await db.SaveChangesAsync(); }
                TempData["ThongBao"] = "Sản phẩm đang được dùng ở nơi khác nên không xóa hẳn được. Đã chuyển sang Ngừng bán.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiTrangThai(int id)
        {
            var sp = await db.SanPhams.FindAsync(id);
            if (sp != null)
            {
                sp.TrangThai = (sp.TrangThai == "DangBan" || sp.TrangThai == "HoatDong") ? "NgungBan" : "DangBan";
                await db.SaveChangesAsync();
                TempData["ThongBao"] = "Đã cập nhật trạng thái kinh doanh của sản phẩm.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}