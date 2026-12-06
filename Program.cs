using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;
using QuanLyBanQuanAo.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<QuanLyBanQuanAoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Thông tin tài khoản nhận tiền (sửa trong thanhtoan.json)
builder.Configuration.AddJsonFile("thanhtoan.json", optional: true, reloadOnChange: true);
builder.Services.Configure<CauHinhThanhToan>(builder.Configuration.GetSection("ThanhToan"));

// Đăng nhập bằng cookie. Khách hàng và nhân viên/chủ shop dùng chung cookie nhưng khác vai trò.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/DangNhap/Index";
        options.AccessDeniedPath = "/DangNhap/TuChoi";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
        // Chưa đăng nhập: khu quản lý (/NoiBo) chuyển tới cổng Nhân viên, còn lại tới cổng Khách hàng.
        options.Events.OnRedirectToLogin = ctx =>
        {
            if (ctx.Request.Path.StartsWithSegments("/api"))
            {
                ctx.Response.StatusCode = 401;
                return Task.CompletedTask;
            }
            var dich = ctx.Request.Path.StartsWithSegments("/NoiBo") ? "/DangNhap/NhanVien" : "/DangNhap/Index";
            var quayLai = ctx.Request.Path.Value + ctx.Request.QueryString.Value;
            ctx.Response.Redirect(dich + "?returnUrl=" + Uri.EscapeDataString(quayLai));
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = ctx =>
        {
            if (ctx.Request.Path.StartsWithSegments("/api"))
                ctx.Response.StatusCode = 403;
            else
                ctx.Response.Redirect(ctx.RedirectUri);
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddMemoryCache();
builder.Services.AddAntiforgery(o => o.HeaderName = "X-CSRF-TOKEN");
builder.Services.AddScoped<DonHangService>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Tự bổ sung phần còn thiếu của database (bảng kiểm kê, vai trò) và tạo tài khoản mẫu khi đang phát triển.
using (var scope = app.Services.CreateScope())
{
    try
    {
        await DatabaseSetup.EnsureAsync(scope.ServiceProvider.GetRequiredService<QuanLyBanQuanAoContext>(),
            app.Environment.IsDevelopment(), app.Logger);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Roselle: không thể khởi tạo dữ liệu nội bộ. Kiểm tra kết nối SQL Server.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Đường dẫn cũ /TongQuan (từ web nhân viên cũ): đưa về đúng giao diện theo vai trò.
app.MapGet("/TongQuan", (HttpContext ctx) =>
{
    var noiBo = ctx.User.IsInRole("QuanTri") || ctx.User.IsInRole("BanHang") || ctx.User.IsInRole("Kho");
    return Results.Redirect(noiBo ? "/NoiBo/TongQuan" : "/Home/Index");
});

// Khu quản lý của nhân viên / chủ shop: /NoiBo/...
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=TongQuan}/{action=Index}/{id?}");

// Mở web ra là trang chọn cổng đăng nhập.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=CongVao}/{action=Index}/{id?}");

app.Run();
