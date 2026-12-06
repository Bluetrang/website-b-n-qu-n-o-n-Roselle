
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;

namespace QuanLyBanQuanAo.Controllers
{
    public class SanPhamController : Controller
    {
        private readonly QuanLyBanQuanAoContext db;

        public SanPhamController(QuanLyBanQuanAoContext context)
        {
            db = context;
        }

        // Danh sách sản phẩm
        public IActionResult Index(
            string? tuKhoa,
            int? danhMucId,
            string? sapXep)
        {
            var sanPhams = db.SanPhams
                .AsNoTracking()
                .Include(sp => sp.DanhMuc)
                .Include(sp => sp.BienTheSanPhams)
                    .ThenInclude(bt => bt.KichCo)
                .Include(sp => sp.BienTheSanPhams)
                    .ThenInclude(bt => bt.MauSac)
                .AsQueryable();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();

                sanPhams = sanPhams.Where(sp =>
                    sp.TenSanPham.Contains(tuKhoa));
            }
            if (danhMucId.HasValue)
            {
                sanPhams = sanPhams.Where(sp =>
                    sp.DanhMucId == danhMucId.Value);
            }
            sanPhams = sanPhams.Where(sp => sp.TrangThai == "DangBan" || sp.TrangThai == "HoatDong");

            switch (sapXep)
            {
                case "giaTang":
                    sanPhams = sanPhams.OrderBy(sp => sp.GiaNiemYet);
                    break;

                case "giaGiam":
                    sanPhams = sanPhams.OrderByDescending(sp => sp.GiaNiemYet);
                    break;

                case "moiNhat":
                    sanPhams = sanPhams.OrderByDescending(sp => sp.NgayTao);
                    break;

                default:
                    sanPhams = sanPhams.OrderByDescending(sp => sp.NgayTao);
                    break;
            }

            ViewBag.TuKhoa = tuKhoa;
            ViewBag.DanhMucId = danhMucId;
            ViewBag.SapXep = sapXep;

            // Danh mục dùng cho bộ lọc
            ViewBag.DanhMucs = db.DanhMucs
                .AsNoTracking()
                .Where(dm => dm.TrangThai == true)
                .OrderBy(dm => dm.TenDanhMuc)
                .ToList();

            return View(sanPhams.ToList());
        }

        // Chi tiết sản phẩm: GET /SanPham/ChiTiet/{id}
        public IActionResult ChiTiet(int id)
        {
            var sanPham = db.SanPhams
                .AsNoTracking()
                .Include(sp => sp.DanhMuc)
                .Include(sp => sp.BienTheSanPhams)
                    .ThenInclude(bt => bt.KichCo)
                .Include(sp => sp.BienTheSanPhams)
                    .ThenInclude(bt => bt.MauSac)
                .FirstOrDefault(sp =>
                    sp.SanPhamId == id &&
                    (sp.TrangThai == "HoatDong" || sp.TrangThai == "DangBan"));

            if (sanPham == null)
            {
                return NotFound();
            }

            // Số lượng đã bán: chỉ tính các đơn đã hoàn thành
            ViewBag.DaBan = db.ChiTietDonHangs
                .Where(c => c.BienThe.SanPhamId == id && c.DonHang.TrangThaiDonHang == "HoanThanh")
                .Sum(c => (int?)c.SoLuong) ?? 0;

            // Điểm đánh giá trung bình
            var soSao = db.DanhGiaSanPhams
                .Where(d => d.SanPhamId == id)
                .Select(d => (int)d.SoSao)
                .ToList();
            ViewBag.SoDanhGia = soSao.Count;
            ViewBag.SoSaoTrungBinh = soSao.Count > 0 ? soSao.Average() : 0d;

            return View(sanPham);
        }
    }
}
