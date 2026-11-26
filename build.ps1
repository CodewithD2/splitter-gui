# Builds bin\SplitterGui.exe with Visual Studio's C# compiler against .NET Framework 4.8
# (built into Windows 10/11, so the exe needs nothing extra installed).
$ErrorActionPreference = 'Stop'
$fw  = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$vs  = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -property installationPath
$csc = Join-Path $vs 'MSBuild\Current\Bin\Roslyn\csc.exe'
$ico = "$PSScriptRoot\assets\splitter.ico"
New-Item -ItemType Directory -Force "$PSScriptRoot\bin" | Out-Null
& $csc -nologo -target:winexe -optimize+ -langversion:7.3 `
    "-out:$PSScriptRoot\bin\SplitterGui.exe" `
    "-win32icon:$ico" "-resource:$ico,SplitterGui.splitter.ico" `
    "-resource:$PSScriptRoot\assets\icon-512.png,SplitterGui.icon.png" `
    "-r:$fw\System.dll" "-r:$fw\System.Drawing.dll" "-r:$fw\System.Windows.Forms.dll" `
    "$PSScriptRoot\SplitterGui.cs"
if ($LASTEXITCODE -ne 0) { throw "build failed" }
"Built $PSScriptRoot\bin\SplitterGui.exe"
