using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;
namespace QuanLyBanQuanAo.Services;

public static class DatabaseSetup
{
    public const string MatKhauMau = "Roselle123!";

    // Chạy mỗi lần khởi động web. Chỉ bổ sung phần còn thiếu, không xóa hay tạo lại database.
    public static async Task EnsureAsync(QuanLyBanQuanAoContext db, bool taoTaiKhoanMau, ILogger logger)
    {
        if (!await db.Database.CanConnectAsync())
        {
            logger.LogError("Roselle: KHÔNG kết nối được SQL Server. Kiểm tra ConnectionStrings:DefaultConnection trong appsettings.json (tên server, tên database).");
            return;
        }
        await db.Database.ExecuteSqlRawAsync(@"
IF OBJECT_ID(N'dbo.RoselleKiemKe',N'U') IS NULL
CREATE TABLE dbo.RoselleKiemKe (
 Id int IDENTITY PRIMARY KEY, BienTheId int NOT NULL REFERENCES dbo.BienTheSanPham(BienTheID),
 NhanVienId int NOT NULL REFERENCES dbo.NhanVien(NhanVienID), TonTruoc int NOT NULL CHECK(TonTruoc>=0),
 TonThucTe int NOT NULL CHECK(TonThucTe>=0), LyDo nvarchar(500) NOT NULL, NgayTao datetime2 NOT NULL);");

        // Vai trò chuẩn của database: QuanTri, BanHang, Kho, KhachHang (Kho cũng có thể tên QuanLyKho).
        foreach (var role in new[] { "QuanTri", "BanHang", "KhachHang" })
            if (!await db.VaiTros.AnyAsync(r => r.TenVaiTro == role)) db.VaiTros.Add(new VaiTro { TenVaiTro = role });
        if (!await db.VaiTros.AnyAsync(r => r.TenVaiTro == "Kho" || r.TenVaiTro == "QuanLyKho"))
            db.VaiTros.Add(new VaiTro { TenVaiTro = "Kho" });
        await db.SaveChangesAsync();

        if (!taoTaiKhoanMau) return;
        // Tài khoản mẫu chỉ dùng khi phát triển, để có thể đăng nhập ngay lần chạy đầu.
        bool coNhanVien = await db.NhanViens.AnyAsync(n => n.TaiKhoan.VaiTro.TenVaiTro == "BanHang" || n.TaiKhoan.VaiTro.TenVaiTro == "Kho" || n.TaiKhoan.VaiTro.TenVaiTro == "QuanLyKho");
        var mau = new List<(string Phone, string Email, string Name, string Role)>();
        mau.Add(("0900000000", "chu@roselle.vn", "Chủ cửa hàng", "QuanTri")); // luôn có 1 tài khoản chủ cửa hàng mẫu khi phát triển (bỏ qua nếu đã tồn tại)
        if (!coNhanVien)
        {
            mau.Add(("0912345678", "banhang@roselle.vn", "Minh Anh", "BanHang"));
            mau.Add(("0987654321", "kho@roselle.vn", "Hoàng Linh", "Kho"));
        }
        foreach (var (phone, email, name, role) in mau)
        {
            if (await db.TaiKhoans.AnyAsync(a => a.TenDangNhap == phone || a.Email == email)) continue;
            var vaiTro = await db.VaiTros.FirstAsync(r => r.TenVaiTro == role || (role == "Kho" && r.TenVaiTro == "QuanLyKho"));
            var account = new TaiKhoan { TenDangNhap = phone, Email = email, VaiTroId = vaiTro.VaiTroId, TrangThai = "HoatDong", NgayTao = DateTime.Now };
            account.MatKhauHash = new PasswordHasher<TaiKhoan>().HashPassword(account, MatKhauMau);
            account.NhanVien = new NhanVien { HoTen = name, SoDienThoai = phone, ChucVu = vaiTro.TenVaiTro, TrangThai = "DangLam", NgayVaoLam = DateTime.Now };
            db.TaiKhoans.Add(account);
            logger.LogInformation("Roselle: tài khoản mẫu {Role}: {Phone} / {Pass}", role, phone, MatKhauMau);
        }
        await db.SaveChangesAsync();
    }
}
