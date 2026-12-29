param(
    [switch]$NoLaunch
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$logPath = Join-Path $root 'install-log.txt'
$log = New-Object System.Collections.Generic.List[string]
try {
    $principal = New-Object Security.Principal.WindowsPrincipal([Security.Principal.WindowsIdentity]::GetCurrent())
    if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
        throw 'Setup must run elevated.'
    }
    $installDir = Join-Path $env:LOCALAPPDATA 'Programs\RedlineControl'
    $exe = Join-Path $installDir 'RedlineControl.exe'
    $launcher = Join-Path $installDir 'RedlineLauncher.exe'
    $sourceDir = Join-Path $root 'dist\RedlineControl'
    if (Test-Path (Join-Path $sourceDir 'RedlineControl.exe')) {
        Get-Process -Name 'RedlineControl' -ErrorAction SilentlyContinue | Stop-Process -Force
        # PresentMon is started by REDLINE for the in-game FPS counter; force-killing
        # REDLINE can leave it running, so stop it explicitly before replacing files.
        Get-Process -Name 'PresentMon' -ErrorAction SilentlyContinue | Stop-Process -Force
        Start-Sleep -Milliseconds 500
        New-Item -ItemType Directory -Force -Path $installDir | Out-Null
        Copy-Item (Join-Path $sourceDir '*') $installDir -Recurse -Force
        $log.Add("Build deployed from $sourceDir")
    }
    if (-not (Test-Path $exe)) { throw "RedlineControl.exe not found at $exe. Deploy the build first." }
    $log.Add("Install dir: $installDir")

    # Undo the temporary AIDA64 shared-memory experiment (original INI is backed up in vendor).
    $aidaIni = 'C:\Program Files\FinalWire\AIDA64 Extreme\aida64.ini'
    $aidaBackup = Join-Path $root 'vendor\aida-backup\aida64.ini.bak'
    if ((Test-Path $aidaBackup) -and (Test-Path $aidaIni) -and -not (Get-Process -Name 'aida64' -ErrorAction SilentlyContinue)) {
        Copy-Item $aidaBackup $aidaIni -Force
        $log.Add('AIDA64 INI restored from backup.')
    }

    $user = [Security.Principal.WindowsIdentity]::GetCurrent().Name
    $dataDir = Join-Path $env:LOCALAPPDATA 'RedlineControl'
    New-Item -ItemType Directory -Force -Path $dataDir | Out-Null
    $xmlPath = Join-Path $dataDir 'RedlineControl.task.xml'
    $xml = @"
<?xml version="1.0" encoding="UTF-16"?>
<Task version="1.2" xmlns="http://schemas.microsoft.com/windows/2004/02/mit/task">
  <RegistrationInfo><Description>REDLINE Control - hardware monitoring and PC control panel for the small 1600x900 display.</Description></RegistrationInfo>
  <Triggers><LogonTrigger><Enabled>true</Enabled><UserId>$user</UserId><Delay>PT8S</Delay></LogonTrigger></Triggers>
  <Principals><Principal id="Author"><UserId>$user</UserId><LogonType>InteractiveToken</LogonType><RunLevel>HighestAvailable</RunLevel></Principal></Principals>
  <Settings><MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy><DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries><StopIfGoingOnBatteries>false</StopIfGoingOnBatteries><AllowHardTerminate>true</AllowHardTerminate><StartWhenAvailable>true</StartWhenAvailable><RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable><AllowStartOnDemand>true</AllowStartOnDemand><Enabled>true</Enabled><Hidden>false</Hidden><RunOnlyIfIdle>false</RunOnlyIfIdle><WakeToRun>false</WakeToRun><ExecutionTimeLimit>PT0S</ExecutionTimeLimit><Priority>7</Priority></Settings>
  <Actions Context="Author"><Exec><Command>$exe</Command><Arguments>--autostart</Arguments><WorkingDirectory>$installDir</WorkingDirectory></Exec></Actions>
</Task>
"@
    [IO.File]::WriteAllText($xmlPath, $xml, [Text.Encoding]::Unicode)
    $create = & schtasks.exe /Create /TN 'Redline Control' /XML $xmlPath /F 2>&1
    if ($LASTEXITCODE -ne 0) { throw ('schtasks create failed: ' + ($create -join ' ')) }
    $log.Add('Scheduled task registered: Redline Control (logon, highest available).')

    # Enable the task in case it existed but was disabled.
    & schtasks.exe /Change /TN 'Redline Control' /ENABLE 2>&1 | Out-Null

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
        $sc.Description = 'REDLINE Control - monitoring and PC control for the small 1600x900 display'
        $sc.Save()
        $log.Add("Shortcut: $lnk")
    }

    if (-not $NoLaunch) {
        $run = & schtasks.exe /Run /TN 'Redline Control' 2>&1
        if ($LASTEXITCODE -ne 0) { throw ('schtasks run failed: ' + ($run -join ' ')) }
        $log.Add('Task started.')
    }
    $log.Add('OK')
    [IO.File]::WriteAllLines($logPath, $log, [Text.Encoding]::UTF8)
} catch {
    $log.Add('ERROR: ' + $_.Exception.Message)
    [IO.File]::WriteAllLines($logPath, $log, [Text.Encoding]::UTF8)
    exit 1
}
