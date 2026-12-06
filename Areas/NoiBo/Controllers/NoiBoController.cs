using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;
using QuanLyBanQuanAo.Helpers;
namespace QuanLyBanQuanAo.Areas.NoiBo.Controllers;

// Chỉ chứa thành phần dùng chung; nghiệp vụ nằm trong controller của từng chức năng.
[Authorize]
[Area("NoiBo")]
public abstract class NoiBoController : Controller
{
    protected readonly QuanLyBanQuanAoContext db;
    protected NoiBoController(QuanLyBanQuanAoContext context) => db = context;
    protected int StaffId => int.Parse(User.FindFirstValue("NhanVienId")!);
    protected static string Date(DateTime value) => value.ToString("dd/MM/yyyy");
    protected static string Label(string value) => RoselleUi.TrangThai(value);
    protected IQueryable<BienTheSanPham> BienTheQuery() => db.BienTheSanPhams.AsNoTracking()
        .Include(v=>v.SanPham).ThenInclude(p=>p.DanhMuc).Include(v=>v.KichCo).Include(v=>v.MauSac);
    protected bool ThanhCong(IActionResult result) => result is OkResult or OkObjectResult;
    protected string Loi(IActionResult result)
    {
        if (result is ObjectResult obj && obj.Value != null) {
            var json=JsonSerializer.SerializeToElement(obj.Value);
            if(json.TryGetProperty("message",out var message)) return message.GetString()??"Dữ liệu không hợp lệ.";
        }
        return "Không thể lưu. Vui lòng kiểm tra thông tin và thử lại.";
    }
}
