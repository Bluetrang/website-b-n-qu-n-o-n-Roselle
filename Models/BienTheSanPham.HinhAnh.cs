namespace QuanLyBanQuanAo.Models
{
    // Bổ sung cột HinhAnh (ảnh theo màu) cho phân loại sản phẩm.
    // Cột này được tạo bởi file them_mau_sac_anh.sql
    public partial class BienTheSanPham
    {
        public string? HinhAnh { get; set; }
    }
}
