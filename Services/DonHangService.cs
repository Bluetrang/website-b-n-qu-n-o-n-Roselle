using System.Data;
using Microsoft.EntityFrameworkCore;
using QuanLyBanQuanAo.Models;
using QuanLyBanQuanAo.ViewModels;
namespace QuanLyBanQuanAo.Services;

// Quy tắc chuyển trạng thái dùng chung cho quản lý đơn hàng và bàn giao vận chuyển.
// Trạng thái hoàn tất ghi là "HoanThanh" để khớp với website khách hàng (trang theo dõi đơn của khách).
public class DonHangService
{
    private readonly QuanLyBanQuanAoContext db;
    public DonHangService(QuanLyBanQuanAoContext context)=>db=context;
    public async Task<(int Status,string? Error)> CapNhatTrangThai(string maDon,StatusInput input,int nhanVienId)
    {
        await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var order=await db.DonHangs.Include(o=>o.ChiTietDonHangs).ThenInclude(l=>l.BienThe).Include(o=>o.ThanhToans).SingleOrDefaultAsync(o=>o.MaDonHang==maDon);
        if(order==null)return (404,"Không tìm thấy đơn hàng.");
        var next=input.Status switch {"Đã xác nhận"=>"DaXacNhan","Đã hủy"=>"DaHuy","Đang giao"=>"DangGiao","Hoàn thành"=>"HoanThanh",_=>""};
        bool daXacNhan=order.TrangThaiDonHang=="DaXacNhan"||order.TrangThaiDonHang=="DangChuanBi"||order.TrangThaiDonHang=="DangDongGoi";
        var valid=(order.TrangThaiDonHang=="ChoXacNhan"&&(next=="DaXacNhan"||next=="DaHuy"))
            ||(daXacNhan&&next=="DangGiao")
            ||(order.TrangThaiDonHang=="DangGiao"&&next=="HoanThanh");
        if(!valid)return (409,"Trạng thái đơn đã thay đổi hoặc bước chuyển không hợp lệ.");
        if(next=="DangGiao") {
            if(string.IsNullOrWhiteSpace(input.Carrier)||string.IsNullOrWhiteSpace(input.Tracking)||input.Carrier.Length>80||input.Tracking.Length>100)
                return (400,"Nhập đơn vị vận chuyển và mã vận đơn hợp lệ.");
            var note=$"Vận chuyển: {input.Carrier.Trim()} | Mã vận đơn: {input.Tracking.Trim()}";
            // Giữ ghi chú đơn hàng có sẵn; không ghi đè khi bàn giao.
            var merged=string.IsNullOrWhiteSpace(order.GhiChu)?note:order.GhiChu+"\n"+note;
            if(merged.Length>500)return (400,"Ghi chú đơn hàng và thông tin vận chuyển vượt quá 500 ký tự.");
            order.GhiChu=merged;
        }
        if(next=="DaHuy")foreach(var line in order.ChiTietDonHangs)line.BienThe.SoLuongTon+=line.SoLuong;
        if(next=="HoanThanh"&&order.PhuongThucThanhToan=="COD") {
            // Giao thành công với đơn thu tiền mặt: ghi nhận đã thu tiền.
            order.TrangThaiThanhToan="DaThanhToan";
            foreach(var tt in order.ThanhToans.Where(x=>x.TrangThai!="ThanhCong")){tt.TrangThai="ThanhCong";tt.ThoiGianThanhToan=DateTime.Now;}
        }
        order.TrangThaiDonHang=next;order.NhanVienXuLyId=nhanVienId;
        await db.SaveChangesAsync();await tx.CommitAsync();return (200,null);
    }

    // Nhân viên xác nhận đã nhận tiền với đơn chuyển khoản / MoMo.
    public async Task<(int Status,string? Error)> XacNhanThanhToan(int donHangId,int nhanVienId)
    {
        await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var order=await db.DonHangs.Include(o=>o.ThanhToans).SingleOrDefaultAsync(o=>o.DonHangId==donHangId);
        if(order==null)return (404,"Không tìm thấy đơn hàng.");
        if(order.TrangThaiDonHang=="DaHuy")return (409,"Đơn đã hủy, không thể xác nhận thanh toán.");
        if(order.TrangThaiThanhToan=="DaThanhToan")return (409,"Đơn này đã được xác nhận thanh toán.");
        order.TrangThaiThanhToan="DaThanhToan";
        foreach(var tt in order.ThanhToans.Where(x=>x.TrangThai!="ThanhCong")){tt.TrangThai="ThanhCong";tt.ThoiGianThanhToan=DateTime.Now;}
        order.NhanVienXuLyId=nhanVienId;
        await db.SaveChangesAsync();await tx.CommitAsync();return (200,null);
    }
}
