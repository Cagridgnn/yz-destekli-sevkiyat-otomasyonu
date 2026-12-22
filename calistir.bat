@echo off
rem Son kodu GitHub'dan çekip uygulamayı geliştirme modunda çalıştırır
cd /d "%~dp0"
git pull
if not exist "Lojistik.WinForms\.env" (
  echo Lojistik.WinForms\.env dosyasi yok. .env.example dosyasini kopyalayip doldurun.
  pause
  exit /b 1
)
dotnet run --project Lojistik.WinForms
if errorlevel 1 pause
