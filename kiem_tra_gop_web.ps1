# Kiem tra project sau khi gop web (chay trong thu muc goc project, noi co file .csproj)
# Ket qua hien tren man hinh va ghi vao ket_qua_kiem_tra.txt
$ErrorActionPreference = 'SilentlyContinue'
$root = (Get-Location).Path
$out = New-Object System.Collections.Generic.List[string]
function Say($t) { $out.Add($t); Write-Host $t }

Say "Thu muc dang kiem tra: $root"
$cs = Get-ChildItem -Path $root -Filter *.csproj -File
if (-not $cs) { Say "!! KHONG thay file .csproj o day. Hay chay script nay trong thu muc goc project (cung cho voi Program.cs)." }
else { Say ("File project: " + ($cs.Name -join ', ')) }

Say ""
Say "=== 1) FILE BAT BUOC (thieu file nao thi bao MISSING) ==="
$need = @(
 'Program.cs',
 'Controllers\CongVaoController.cs','Controllers\DangNhapController.cs','Controllers\DangKyNhanVienController.cs',
 'Models\KiemKe.cs','Models\StoreContext.cs',
 'Services\DonHangService.cs','Services\DatabaseSetup.cs',
 'Helpers\RoselleUi.cs','Helpers\VaiTroNoiBo.cs',
 'ViewModels\StatusInput.cs','ViewModels\CheckoutInput.cs','ViewModels\HoaDonRequest.cs','ViewModels\LapHoaDonViewModel.cs',
 'ViewModels\CountInput.cs','ViewModels\DongKiemKe.cs','ViewModels\KiemKeViewModel.cs','ViewModels\SupplierInput.cs',
 'ViewModels\ReceiptInput.cs','ViewModels\NhapHangViewModel.cs','ViewModels\DonHangViewModel.cs',
 'ViewModels\SanPhamViewModel.cs','ViewModels\TongQuanViewModel.cs','ViewModels\DoanhThuCot.cs','ViewModels\DangKyNhanVienViewModel.cs',
 'Areas\NoiBo\Controllers\NoiBoController.cs','Areas\NoiBo\Controllers\TongQuanController.cs',
 'Areas\NoiBo\Views\_ViewImports.cshtml','Areas\NoiBo\Views\_ViewStart.cshtml','Areas\NoiBo\Views\Shared\_RoselleLayout.cshtml',
 'Views\CongVao\Index.cshtml','Views\DangNhap\NhanVien.cshtml','Views\DangNhap\ChuShop.cshtml','Views\DangKyNhanVien\Index.cshtml',
 'wwwroot\roselle\design.css'
)
$miss = 0
foreach ($f in $need) { if (-not (Test-Path (Join-Path $root $f))) { Say "MISSING  $f"; $miss++ } }
if ($miss -eq 0) { Say "OK - du tat ca file bat buoc." }

Say ""
Say "=== 2) FILE THUA / CU CAN XOA (con dung namespace cu hoac ten cu) ==="
$files = Get-ChildItem -Path $root -Recurse -File -Include *.cs,*.cshtml | Where-Object { $_.FullName -notmatch '\\(bin|obj|\.vs|node_modules)\\' }
$bad = $files | Select-String -Pattern 'Website_b','DangKyNV','DangNhapViewModel','class DangKyViewModel' -List
if ($bad) { foreach ($b in $bad) { Say ("XOA/SUA  " + $b.Path.Replace($root + '\', '')) } } else { Say "OK - khong co file cu." }

Say ""
Say "=== 3) CAC CONTROLLER DANG CO ==="
Get-ChildItem -Path (Join-Path $root 'Controllers') -Filter *.cs | ForEach-Object { Say ("  Controllers\" + $_.Name) }
if (Test-Path (Join-Path $root 'Areas')) { Get-ChildItem -Path (Join-Path $root 'Areas') -Recurse -Filter *Controller.cs | ForEach-Object { Say ("  " + $_.FullName.Replace($root + '\', '')) } }

Say ""
Say "=== 4) KIEM TRA TRUNG TEN LOP (cung namespace) ==="
$seen = @{}
foreach ($f in ($files | Where-Object { $_.Extension -eq '.cs' })) {
  $t = Get-Content $f.FullName -Raw
  $ns = ([regex]::Match($t, 'namespace\s+([\w\.]+)')).Groups[1].Value
  foreach ($m in [regex]::Matches($t, '\b(?:class|record|enum)\s+(\w+)')) {
    $k = "$ns.$($m.Groups[1].Value)"
    if ($seen.ContainsKey($k) -and $seen[$k] -ne $f.FullName) {
      if ($t -match ('partial\s+class\s+' + $m.Groups[1].Value)) { continue }
      Say ("TRUNG  $k  =>  " + $seen[$k].Replace($root + '\', '') + "  va  " + $f.FullName.Replace($root + '\', ''))
    } else { $seen[$k] = $f.FullName }
  }
}
Say "(het)"
$out | Set-Content -Path (Join-Path $root 'ket_qua_kiem_tra.txt') -Encoding UTF8
Write-Host ""
Write-Host "Da ghi ket qua vao ket_qua_kiem_tra.txt"
