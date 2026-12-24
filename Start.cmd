@echo off
setlocal
cd /d "%~dp0" || exit /b 1
echo Training Center - local development
rem Keep previous test runs in the original database.
set "ConnectionStrings__Default=Host=localhost;Port=5432;Database=TrainingCenterDemo;Username=postgres"
echo Using TrainingCenterDemo. Automated tests are off.
echo Leave the API and Angular windows open while using the site.
powershell.exe -NoProfile -Command "if ((Get-NetTCPConnection -State Listen -LocalPort 5000,4200 -ErrorAction SilentlyContinue)) { Write-Host 'Stop the old API or Angular server on ports 5000 / 4200 first.'; exit 1 }; exit 0"
if errorlevel 1 goto failed
cd training-center-client
if not exist node_modules\.bin\ng.cmd call npm install --no-fund --no-audit
if errorlevel 1 goto failed
cd ..\TrainingCenter.Api
if not exist ..\.tools\dotnet-ef.exe dotnet tool install dotnet-ef --tool-path ..\.tools --version "10.0.*"
if errorlevel 1 goto failed
dotnet build
if errorlevel 1 goto failed
if not exist Migrations\TrainingCenterDbContextModelSnapshot.cs ..\.tools\dotnet-ef.exe migrations add InitialCreate
if errorlevel 1 goto failed
powershell.exe -NoProfile -Command "$ErrorActionPreference='Stop'; $password=Read-Host 'Local postgres password' -AsSecureString; $env:TRAINING_DB_PASSWORD=[System.Net.NetworkCredential]::new('', $password).Password; & '..\.tools\dotnet-ef.exe' database update; if($LASTEXITCODE){exit 1}; Start-Process -FilePath 'dotnet.exe' -ArgumentList 'run --no-build --launch-profile TrainingCenter.Api' -WorkingDirectory (Get-Location).Path; exit 0"
if errorlevel 1 goto failed
cd ..\training-center-client
start "Training Center UI" cmd /k npm start -- --open
echo Open http://localhost:4200
exit /b 0
:failed
echo Check the first error above.
pause
exit /b 1
