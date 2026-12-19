$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$outDir = Join-Path $root "dist"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$exe = Join-Path $outDir "DDJ-SX-Rekordbox-Setup.exe"
$icon = Join-Path $root "src\app.ico"
$iconArg = @()
if (Test-Path $icon) {
    $iconArg = @("/win32icon:$icon")
}
& $csc /nologo /target:winexe /optimize+ /win32manifest:"$root\src\app.manifest" @iconArg /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:$exe "$root\src\Program.cs"
if ($LASTEXITCODE -ne 0) { throw "Compile failed" }
Get-Item $exe | Select-Object FullName, Length
