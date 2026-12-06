@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo Dang xoa cac file khu quan ly bi chep nham vao thu muc goc...
for %%C in (TongQuan NoiBo NhanVien KiemKe NhapHang DuLieu HoaDon NhaCungCap TonKho GiaoHang DangKyNV DangNhapNV) do if exist "Controllers\%%CController.cs" del /q "Controllers\%%CController.cs"
for %%V in (TongQuan NhapHang KiemKe NhanVien TonKho GiaoHang NhaCungCap HoaDon DangNhapNV) do if exist "Views\%%V" rmdir /s /q "Views\%%V"
for %%F in (_RoselleLayout _BangDonHang _BangSanPham) do if exist "Views\Shared\%%F.cshtml" del /q "Views\Shared\%%F.cshtml"
if exist "ViewModels\DangNhapViewModel.cs" del /q "ViewModels\DangNhapViewModel.cs"
echo Xong. Bay gio mo Visual Studio, Rebuild Solution.
pause
