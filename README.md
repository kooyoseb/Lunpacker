# Lunpacker

Lunpacker is a language-pack SDK for encrypted `.Lunpark` files.

https://www.nuget.org/packages/Lunpacker/0.1.0

Current layout:

```text
Lunpacker/
  csharp/
    src/Lunpacker/           C# SDK
    examples/ConsoleSample/  console usage sample
    tools/LunparkMaker/      English GUI exporter for .Lunpark files
    tests/Lunpacker.Tests/   lightweight test app
  cpp/                       reserved for the future C++ SDK
  docs/
  samples/
```

## C# quick start

```csharp
using Lunpacker;

var slot = Lunpark.Lood("path/to/file.Lunpark");

Console.WriteLine(Lun.T("lun:1:ko_kr:3234"));
window.Text = Lun.T("lun:1:ko_kr:3234");
```

`.Lunpark` files are not plain JSON. The GUI/exporter should write an encrypted Lunpark file:

```csharp
Lunpark.PackJsonFile("ko_kr.lunpark.json", "ko_kr.Lunpark");
```

If you do not want to use a slot number directly, use `ltn`:

```csharp
Lunpark.Lood("path/to/file.Lunpark");
window.Text = "lun:ltn:ko_kr:3234".Lun();
```

## Load from an app-selected file

```csharp
var selectedPath = openFileDialog.FileName;
var slot = Lunpark.Lood(selectedPath);
label.Text = Lun.T($"lun:{slot}:ko_kr:3234");
```

## Single exe / embedded pack loading

Use the `Pak` load functions when the `.Lunpark` data is included inside the application:

```csharp
using var stream = typeof(App).Assembly.GetManifestResourceStream("MyApp.Assets.ko_kr.Lunpark");
Lunpark.PakLood(stream!);
```

or:

```csharp
Lunpark.PakLoodResource(typeof(App).Assembly, "MyApp.Assets.ko_kr.Lunpark");
```

## Build

```powershell
dotnet build C:\path\to\Lunpacker\Lunpacker.sln
dotnet run --project C:\path\to\Lunpacker\csharp\examples\ConsoleSample\ConsoleSample.csproj
dotnet run --project C:\path\to\Lunpacker\csharp\tests\Lunpacker.Tests\Lunpacker.Tests.csproj
```

Or use the Windows build menu:

```bat
build.bat
```

Command shortcuts:

```bat
build.bat dist
build.bat clean
build.bat sdk
build.bat test
build.bat pack
build.bat push
```

`build.bat dist` creates:

- `dist\sdk\Lunpacker.dll`
- `dist\tools\LunparkMaker\LunparkMaker.exe`
- `dist\docs`
- `dist\samples`
- `dist\nuget\Lunpacker.0.1.0.nupkg`
- `dist\Lunpacker-release.zip`

## Lunpark Maker

Run the English GUI tool:

```powershell
dotnet run --project C:\path\to\Lunpacker\csharp\tools\LunparkMaker\LunparkMaker.csproj
```

The tool can:

- create translation rows by `Locale`, `Text ID`, and `Text`
- open and save editable Lunpark JSON
- export encrypted `.Lunpark` files

## NuGet package

Create the local NuGet package:

```bat
build.bat pack
```

Package output:

```text
dist\nuget\Lunpacker.0.1.0.nupkg
```

Publish to NuGet.org:

```bat
set NUGET_API_KEY=your_api_key_here
build.bat push
```

Direct command:

```powershell
dotnet nuget push "dist\nuget\Lunpacker.0.1.0.nupkg" --api-key "your_api_key_here" --source "https://api.nuget.org/v3/index.json" --skip-duplicate
```

