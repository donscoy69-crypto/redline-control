$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$lib = Join-Path $root 'vendor\packages\lhm-0.9.6\lib'
if (Test-Path (Join-Path $lib 'LibreHardwareMonitorLib.dll')) {
    Write-Host 'LibreHardwareMonitor dependencies are already present.'
    exit 0
}
$url = 'https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/releases/download/v0.9.6/LibreHardwareMonitor.zip'
$expected = '086D9F1B5A99E643EDC2CFAAAC16051685B551E4C5AC0B32A57C58C0E529C001'
$downloads = Join-Path $root 'vendor\downloads'
New-Item -ItemType Directory -Force -Path $downloads, $lib | Out-Null
$zip = Join-Path $downloads 'LibreHardwareMonitor-0.9.6.zip'
if (!(Test-Path $zip)) {
    Write-Host 'Downloading LibreHardwareMonitor 0.9.6...'
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    Invoke-WebRequest -Uri $url -OutFile $zip -UseBasicParsing
}
$actual = (Get-FileHash $zip -Algorithm SHA256).Hash
if ($actual -ne $expected) {
    Remove-Item $zip -Force -ErrorAction SilentlyContinue
    throw "SHA-256 mismatch for LibreHardwareMonitor.zip: $actual"
}
$tmp = Join-Path $env:TEMP ('redline-lhm-' + [Guid]::NewGuid().ToString('N'))
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::ExtractToDirectory($zip, $tmp)
$skip = @('Aga.Controls.dll', 'OxyPlot.dll', 'Microsoft.Win32.TaskScheduler.dll')
Get-ChildItem $tmp -Filter '*.dll' -File | Where-Object { $skip -notcontains $_.Name } | ForEach-Object {
    Copy-Item $_.FullName $lib -Force
}
Remove-Item $tmp -Recurse -Force
Write-Host ("LibreHardwareMonitor libraries ready: " + $lib)
