@echo off
setlocal EnableExtensions

set "ROOT=%~dp0"
set "SLN=%ROOT%Lunpacker.sln"
set "SDK_PROJECT=%ROOT%csharp\src\Lunpacker\Lunpacker.csproj"
set "TOOL_PROJECT=%ROOT%csharp\tools\LunparkMaker\LunparkMaker.csproj"
set "TEST_PROJECT=%ROOT%csharp\tests\Lunpacker.Tests\Lunpacker.Tests.csproj"
set "DIST=%ROOT%dist"
set "SDK_OUT=%DIST%\sdk"
set "TOOLS_OUT=%DIST%\tools\LunparkMaker"
set "NUGET_OUT=%DIST%\nuget"
set "PACKAGE=%DIST%\Lunpacker-release.zip"

if /I "%~1"=="dist" goto dist
if /I "%~1"=="clean" goto clean
if /I "%~1"=="sdk" goto sdk
if /I "%~1"=="test" goto test
if /I "%~1"=="pack" goto pack
if /I "%~1"=="push" goto push

:menu
cls
echo ==========================================
echo Lunpacker Build Menu
echo ==========================================
echo.
echo 1. Build dist release package
echo 2. Clean build folders
echo 3. Build SDK release
echo 4. Run tests
echo 5. Create NuGet package
echo 6. Push NuGet package
echo 7. Exit
echo.
set /p "CHOICE=Select: "

if "%CHOICE%"=="1" goto dist
if "%CHOICE%"=="2" goto clean
if "%CHOICE%"=="3" goto sdk
if "%CHOICE%"=="4" goto test
if "%CHOICE%"=="5" goto pack
if "%CHOICE%"=="6" goto push
if "%CHOICE%"=="7" goto end
goto menu

:sdk
call :require_dotnet || goto fail
echo.
echo [SDK] Building complete Release SDK...
dotnet build "%SDK_PROJECT%" -c Release -v minimal
if errorlevel 1 goto fail
echo.
echo [SDK] Result:
echo "%ROOT%csharp\src\Lunpacker\bin\Release\net8.0\Lunpacker.dll"
goto success

:test
call :require_dotnet || goto fail
echo.
echo [TEST] Running SDK tests...
dotnet run --project "%TEST_PROJECT%" -c Release
if errorlevel 1 goto fail
goto success

:pack
call :require_dotnet || goto fail
echo.
echo [NUGET] Creating NuGet package...
if not exist "%NUGET_OUT%" mkdir "%NUGET_OUT%"
dotnet pack "%SDK_PROJECT%" -c Release -o "%NUGET_OUT%"
if errorlevel 1 goto fail
echo.
echo [NUGET] Package output:
echo "%NUGET_OUT%"
goto success

:push
call :require_dotnet || goto fail
echo.
if "%NUGET_API_KEY%"=="" (
    echo Set NUGET_API_KEY before pushing.
    echo Example:
    echo set NUGET_API_KEY=your_api_key_here
    goto fail
)
if not exist "%NUGET_OUT%\*.nupkg" (
    echo No .nupkg found. Running pack first...
    call :pack_no_pause || goto fail
)
echo [NUGET] Pushing package to nuget.org...
dotnet nuget push "%NUGET_OUT%\*.nupkg" --api-key "%NUGET_API_KEY%" --source "https://api.nuget.org/v3/index.json" --skip-duplicate
if errorlevel 1 goto fail
goto success

:dist
call :require_dotnet || goto fail
echo.
echo [DIST] Cleaning old dist folder...
if exist "%DIST%" rmdir /s /q "%DIST%"
mkdir "%SDK_OUT%"
mkdir "%TOOLS_OUT%"
mkdir "%NUGET_OUT%"

echo.
echo [DIST] Building solution in Release...
dotnet build "%SLN%" -c Release -m:1 -v minimal
if errorlevel 1 goto fail

echo.
echo [DIST] Running tests...
dotnet run --project "%TEST_PROJECT%" -c Release
if errorlevel 1 goto fail

echo.
echo [DIST] Creating NuGet package...
dotnet pack "%SDK_PROJECT%" -c Release -o "%NUGET_OUT%" --no-build
if errorlevel 1 goto fail

echo.
echo [DIST] Publishing Lunpark Maker...
dotnet publish "%TOOL_PROJECT%" -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o "%TOOLS_OUT%"
if errorlevel 1 goto fail

echo.
echo [DIST] Copying SDK files...
copy /y "%ROOT%csharp\src\Lunpacker\bin\Release\net8.0\Lunpacker.dll" "%SDK_OUT%\" >nul
copy /y "%ROOT%csharp\src\Lunpacker\bin\Release\net8.0\Lunpacker.pdb" "%SDK_OUT%\" >nul 2>nul
copy /y "%SDK_PROJECT%" "%SDK_OUT%\" >nul

echo.
echo [DIST] Copying documentation and samples...
xcopy "%ROOT%docs" "%DIST%\docs\" /E /I /Y >nul
xcopy "%ROOT%samples" "%DIST%\samples\" /E /I /Y >nul
copy /y "%ROOT%README.md" "%DIST%\" >nul

echo.
echo [DIST] Creating release zip...
if exist "%PACKAGE%" del /f /q "%PACKAGE%"
powershell -NoProfile -ExecutionPolicy Bypass -Command "Compress-Archive -Path '%DIST%\sdk','%DIST%\tools','%DIST%\docs','%DIST%\samples','%DIST%\nuget','%DIST%\README.md' -DestinationPath '%PACKAGE%' -Force"
if errorlevel 1 goto fail

echo.
echo [DIST] Done.
echo Dist folder:
echo "%DIST%"
echo Release package:
echo "%PACKAGE%"
goto success

:pack_no_pause
if not exist "%NUGET_OUT%" mkdir "%NUGET_OUT%"
dotnet pack "%SDK_PROJECT%" -c Release -o "%NUGET_OUT%"
exit /b %errorlevel%

:clean
echo.
echo [CLEAN] Removing all build folders...
if exist "%DIST%" rmdir /s /q "%DIST%"
if exist "%ROOT%publish" rmdir /s /q "%ROOT%publish"

for /d /r "%ROOT%csharp" %%D in (bin obj) do (
    if exist "%%D" (
        echo Removing "%%D"
        rmdir /s /q "%%D"
    )
)

echo.
echo [CLEAN] Done.
goto success

:require_dotnet
where dotnet >nul 2>nul
if errorlevel 1 (
    echo dotnet was not found. Install the .NET SDK first.
    exit /b 1
)
exit /b 0

:success
echo.
echo Operation completed.
goto pause_end

:fail
echo.
echo Operation failed.
goto pause_end

:pause_end
if "%~1"=="" pause
goto end

:end
endlocal
