@echo off
cd /d "%~dp0"
where dotnet >nul 2>nul
if errorlevel 1 (
  echo Instale o SDK .NET 10 antes de executar.
  pause
  exit /b 1
)
echo Atividade 2 - Computacao Grafica
echo 1 - Circulo
echo 2 - Primitivas geometricas
echo 3 - Sr. Palito
echo 4 - Spline Bezier
echo 5 - Joystick
choice /C 12345 /N /M "Escolha o exercicio: "
set "exercicio=%errorlevel%"
if %exercicio% GTR 5 exit /b 1
dotnet run --project "Unidade2\CG_N2_%exercicio%\CG_N2_%exercicio%.csproj"
pause
