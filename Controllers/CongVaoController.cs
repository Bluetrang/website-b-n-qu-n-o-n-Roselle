using Microsoft.AspNetCore.Mvc;

namespace QuanLyBanQuanAo.Controllers
{
    // Trang đầu tiên khi mở web: chọn cổng đăng nhập (Khách hàng / Nhân viên / Chủ shop).
    public class CongVaoController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            // Luôn hiện trang chọn cổng để có thể đổi sang vai trò khác.
            return View();
        }
    }
}
