@echo off
rem Son kodu GitHub'dan çekip uygulamayı geliştirme modunda çalıştırır
cd /d "%~dp0"
git pull
if not exist "Lojistik.WPF\.env" (
  echo Lojistik.WPF\.env dosyasi yok. .env.example dosyasini kopyalayip doldurun.
  pause
  exit /b 1
)
dotnet run --project Lojistik.WPF
if errorlevel 1 pause
