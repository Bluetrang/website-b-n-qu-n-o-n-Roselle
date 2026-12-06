using System.ComponentModel.DataAnnotations;
namespace QuanLyBanQuanAo.Models;
public class KiemKe
{
    public int Id { get; set; }
    public int BienTheId { get; set; }
    public int NhanVienId { get; set; }
    public int TonTruoc { get; set; }
    public int TonThucTe { get; set; }
    [MaxLength(500)] public string LyDo { get; set; } = "";
    public DateTime NgayTao { get; set; }
}
