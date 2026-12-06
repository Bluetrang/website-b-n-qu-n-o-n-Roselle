using Microsoft.EntityFrameworkCore;
namespace QuanLyBanQuanAo.Models;
public partial class QuanLyBanQuanAoContext
{
    public DbSet<KiemKe> KiemKes => Set<KiemKe>();
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder) => modelBuilder.Entity<KiemKe>().ToTable("RoselleKiemKe");
}
