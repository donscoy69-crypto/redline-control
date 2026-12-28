$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$exe = Join-Path $root 'dist\RedlineControl\RedlineControl.exe'
if (!(Test-Path $exe)) { throw "Build first: $exe not found." }
$out = Join-Path $root 'selftest-result.txt'
$p = Start-Process -FilePath $exe -ArgumentList @('--selftest', ('"' + $out + '"')) -WorkingDirectory (Split-Path -Parent $exe) -PassThru -Wait
if (Test-Path $out) { Get-Content $out -Encoding UTF8 }
else { Write-Host "Self-test finished with code $($p.ExitCode), but no result file was written. Run from an elevated PowerShell." }
exit $p.ExitCode
