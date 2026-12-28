param(
    [switch]$LauncherOnly
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $root
$fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$csc = Join-Path $fx 'csc.exe'
if (!(Test-Path $csc)) { throw "Compiler not found: $csc" }
$gac = Join-Path $env:WINDIR 'Microsoft.NET\assembly'
$wpfFramework = Join-Path $gac 'GAC_MSIL\PresentationFramework\v4.0_4.0.0.0__31bf3856ad364e35\PresentationFramework.dll'
$wpfCore = Join-Path $gac 'GAC_64\PresentationCore\v4.0_4.0.0.0__31bf3856ad364e35\PresentationCore.dll'
$wpfBase = Join-Path $gac 'GAC_MSIL\WindowsBase\v4.0_4.0.0.0__31bf3856ad364e35\WindowsBase.dll'
$wpfXaml = Join-Path $gac 'GAC_MSIL\System.Xaml\v4.0_4.0.0.0__b77a5c561934e089\System.Xaml.dll'

$outDir = Join-Path $root 'dist\RedlineControl'
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$icon = Join-Path $root 'assets\redline.ico'
if (!(Test-Path $icon)) { throw "Icon not found: $icon. Run tools\make_icon.py." }
$libSrc = Join-Path $root 'vendor\packages\lhm-0.9.6\lib'
if (!(Test-Path (Join-Path $libSrc 'LibreHardwareMonitorLib.dll'))) {
    & (Join-Path $root 'scripts\fetch-deps.ps1')
}
Get-ChildItem $libSrc -Filter '*.dll' | ForEach-Object { Copy-Item $_.FullName $outDir -Force }

if (!$LauncherOnly) {
    $sources = Get-ChildItem (Join-Path $root 'src') -Filter '*.cs' | Where-Object { $_.Name -ne 'Launcher.cs' } | ForEach-Object { $_.FullName }
    $mainArgs = @(
        '/nologo', '/utf8output', '/target:winexe', '/platform:x64', '/optimize+', '/debug-', '/checked-',
        ('/win32manifest:' + (Join-Path $root 'app.manifest')),
        ('/win32icon:' + $icon),
        ('/out:' + (Join-Path $outDir 'RedlineControl.exe')),
        '/r:System.dll', '/r:System.Core.dll', '/r:System.Drawing.dll', '/r:System.Windows.Forms.dll',
        ('/r:' + $wpfFramework), ('/r:' + $wpfCore), ('/r:' + $wpfBase), ('/r:' + $wpfXaml),
        ('/r:' + (Join-Path $outDir 'LibreHardwareMonitorLib.dll'))
    ) + $sources
    Write-Host 'Compiling RedlineControl.exe...'
    & $csc @mainArgs
    if ($LASTEXITCODE -ne 0) { throw 'RedlineControl.exe compilation failed' }
    Copy-Item (Join-Path $root 'RedlineControl.exe.config') (Join-Path $outDir 'RedlineControl.exe.config') -Force
}

$launcherSrc = Join-Path $root 'src\Launcher.cs'
$launcherArgs = @(
    '/nologo', '/utf8output', '/target:winexe', '/platform:x64', '/optimize+', '/debug-',
    ('/win32icon:' + $icon),
    ('/out:' + (Join-Path $outDir 'RedlineLauncher.exe')),
    '/r:System.dll', '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll', $launcherSrc
)
Write-Host 'Compiling RedlineLauncher.exe...'
& $csc @launcherArgs
if ($LASTEXITCODE -ne 0) { throw 'RedlineLauncher.exe compilation failed' }

# Package docs and third-party license texts alongside the binaries.
foreach ($doc in 'README.md', 'LICENSE', 'THIRD-PARTY-NOTICES.md') {
    $src = Join-Path $root $doc
    if (Test-Path $src) { Copy-Item $src (Join-Path $outDir $doc) -Force }
}
$licOut = Join-Path $outDir 'licenses'
if (Test-Path $licOut) { Remove-Item $licOut -Recurse -Force }
New-Item -ItemType Directory -Force -Path $licOut | Out-Null
Get-ChildItem (Join-Path $root 'licenses') -File | ForEach-Object { Copy-Item $_.FullName $licOut -Force }

Write-Host ''
Write-Host 'Build OK:' (Join-Path $outDir 'RedlineControl.exe')
Get-ChildItem $outDir -Filter '*.exe' | Select-Object Name, Length, LastWriteTime
