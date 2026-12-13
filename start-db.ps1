# Підготовка бази даних перед запуском сайту.
# Запуск: у PowerShell у папці проєкту виконати  .\start-db.ps1
# Що робить:
#   1) закриває завислі копії сервера LocalDB;
#   2) запускає LocalDB (MSSQLLocalDB);
#   3) якщо файли бази є, але сервер про них "забув" - знову підключає базу.

$instance = 'MSSQLLocalDB'
$dbName   = 'ClinicRegistryDb'
$mdf      = Join-Path $env:USERPROFILE "$dbName.mdf"
$ldf      = Join-Path $env:USERPROFILE "${dbName}_log.ldf"

Write-Host '1) Зупиняю старі копії LocalDB...'
sqllocaldb stop $instance -k 2>$null | Out-Null
Get-Process sqlservr -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Seconds 2

Write-Host '2) Запускаю LocalDB...'
sqllocaldb start $instance
if ($LASTEXITCODE -ne 0) { Write-Host 'Не вдалося запустити LocalDB. Перезавантажте комп''ютер і спробуйте ще раз.' -ForegroundColor Red; exit 1 }

Write-Host '3) Перевіряю базу...'
$exists = sqlcmd -S "(localdb)\$instance" -E -h -1 -W -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM sys.databases WHERE name = '$dbName'"
if ("$exists".Trim() -eq '1') {
    Write-Host "   База $dbName вже підключена." -ForegroundColor Green
}
elseif ((Test-Path $mdf) -and (Test-Path $ldf)) {
    sqlcmd -S "(localdb)\$instance" -E -b -Q "CREATE DATABASE [$dbName] ON (FILENAME = N'$mdf'), (FILENAME = N'$ldf') FOR ATTACH"
    if ($LASTEXITCODE -eq 0) { Write-Host "   Базу $dbName знову підключено з файлів." -ForegroundColor Green }
    else { Write-Host '   Не вдалося підключити файли бази. Див. розділ "Якщо щось пішло не так" у ЗАПУСК.md' -ForegroundColor Red; exit 1 }
}
else {
    Write-Host '   Бази ще немає - сайт сам створить її під час першого запуску.' -ForegroundColor Yellow
}

Write-Host 'Готово. Тепер запускайте сайт у Visual Studio (кнопка https) або командою: dotnet run --project ClinicRegistry --launch-profile https' -ForegroundColor Cyan
