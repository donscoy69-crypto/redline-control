param(
    [switch]$NoLaunch
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$principal = New-Object Security.Principal.WindowsPrincipal([Security.Principal.WindowsIdentity]::GetCurrent())
if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    throw 'Run this script from an elevated PowerShell window.'
}
$sourceDir = Join-Path $root 'dist\RedlineControl'
if (!(Test-Path (Join-Path $sourceDir 'RedlineControl.exe'))) {
    throw 'Build the project first: powershell -ExecutionPolicy Bypass -File .\build.ps1'
}
$installDir = Join-Path $env:LOCALAPPDATA 'Programs\RedlineControl'
Get-Process -Name 'RedlineControl' -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 500
New-Item -ItemType Directory -Force -Path $installDir | Out-Null
Copy-Item (Join-Path $sourceDir '*') $installDir -Recurse -Force
$exe = Join-Path $installDir 'RedlineControl.exe'
$launcher = Join-Path $installDir 'RedlineLauncher.exe'
$dataDir = Join-Path $env:LOCALAPPDATA 'RedlineControl'
New-Item -ItemType Directory -Force -Path $dataDir | Out-Null

# Optional logon autostart with the highest available privileges (no UAC prompt at logon).
$user = [Security.Principal.WindowsIdentity]::GetCurrent().Name
$xmlPath = Join-Path $dataDir 'RedlineControl.task.xml'
$xml = @"
<?xml version="1.0" encoding="UTF-16"?>
<Task version="1.2" xmlns="http://schemas.microsoft.com/windows/2004/02/mit/task">
  <RegistrationInfo><Description>REDLINE Control - hardware monitoring and PC control panel.</Description></RegistrationInfo>
  <Triggers><LogonTrigger><Enabled>true</Enabled><UserId>$user</UserId><Delay>PT8S</Delay></LogonTrigger></Triggers>
  <Principals><Principal id="Author"><UserId>$user</UserId><LogonType>InteractiveToken</LogonType><RunLevel>HighestAvailable</RunLevel></Principal></Principals>
  <Settings><MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy><DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries><StopIfGoingOnBatteries>false</StopIfGoingOnBatteries><AllowHardTerminate>true</AllowHardTerminate><StartWhenAvailable>true</StartWhenAvailable><RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable><AllowStartOnDemand>true</AllowStartOnDemand><Enabled>true</Enabled><Hidden>false</Hidden><RunOnlyIfIdle>false</RunOnlyIfIdle><WakeToRun>false</WakeToRun><ExecutionTimeLimit>PT0S</ExecutionTimeLimit><Priority>7</Priority></Settings>
  <Actions Context="Author"><Exec><Command>$exe</Command><Arguments>--autostart</Arguments><WorkingDirectory>$installDir</WorkingDirectory></Exec></Actions>
</Task>
"@
[IO.File]::WriteAllText($xmlPath, $xml, [Text.Encoding]::Unicode)
$create = & schtasks.exe /Create /TN 'Redline Control' /XML $xmlPath /F 2>&1
if ($LASTEXITCODE -ne 0) { throw ('schtasks create failed: ' + ($create -join ' ')) }
& schtasks.exe /Change /TN 'Redline Control' /ENABLE 2>&1 | Out-Null
Write-Host 'Scheduled task registered: Redline Control (logon, highest available).'

$wsh = New-Object -ComObject WScript.Shell
$shortcuts = @(
    (Join-Path ([Environment]::GetFolderPath('Desktop')) 'REDLINE Control.lnk'),
    (Join-Path ([Environment]::GetFolderPath('Programs')) 'REDLINE Control.lnk')
)
foreach ($lnk in $shortcuts) {
    $dir = Split-Path -Parent $lnk
    if (-not (Test-Path $dir)) { continue }
    $sc = $wsh.CreateShortcut($lnk)
    $sc.TargetPath = $launcher
    $sc.WorkingDirectory = $installDir
    $sc.IconLocation = ($exe + ',0')
    $sc.Description = 'REDLINE Control - hardware monitoring and PC control center'
    $sc.Save()
    Write-Host "Shortcut: $lnk"
}
Write-Host "Installed to: $installDir"
if (-not $NoLaunch) {
    & schtasks.exe /Run /TN 'Redline Control' 2>&1 | Out-Null
    Write-Host 'REDLINE Control started.'
}
