using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;

namespace QuanLyBanQuanAo.Controllers
{
    public class HomeController : Controller
    {
        private readonly QuanLyBanQuanAoContext db;

        public HomeController(QuanLyBanQuanAoContext context)
        {
            db = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.DanhMucs = await db.DanhMucs
                .AsNoTracking()
                .Where(d => d.TrangThai == true)
                .ToListAsync();
            var dsSanPham = await db.SanPhams
                .AsNoTracking()
                .Include(s => s.DanhMuc)
                .Include(s => s.BienTheSanPhams)
                    .ThenInclude(b => b.KichCo)
                .Include(s => s.BienTheSanPhams)
                    .ThenInclude(b => b.MauSac)
                .Where(s => s.TrangThai == "DangBan" || s.TrangThai == "HoatDong")
                .OrderByDescending(s => s.SanPhamId)
                .Take(24)
                .ToListAsync();

            return View(dsSanPham);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}