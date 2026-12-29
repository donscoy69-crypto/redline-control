using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace RedlineControl
{
    public class AppSettings
    {
        public bool Topmost = true;
        public bool AlertsEnabled = true;
        public double CpuWarn = 80.0;
        public double GpuWarn = 80.0;
        public bool GameAutoEnter = true;
        public bool GameDoNotDisturb = true;
        public bool DesktopThemeEnabled = true;
        public bool WallpaperBackdrop = true;
        public string OverviewStyle = "compact";

        private static string Dir
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RedlineControl"); }
        }

        public static string FilePath
        {
            get { return Path.Combine(Dir, "settings.ini"); }
        }

        public static AppSettings Load()
        {
            AppSettings s = new AppSettings();
            try
            {
                if (!File.Exists(FilePath)) return s;
                foreach (string raw in File.ReadAllLines(FilePath, Encoding.UTF8))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal)) continue;
                    int idx = line.IndexOf('=');
                    if (idx <= 0) continue;
                    string key = line.Substring(0, idx).Trim();
                    string value = line.Substring(idx + 1).Trim();
                    double d;
                    if (key == "Topmost") s.Topmost = value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (key == "AlertsEnabled") s.AlertsEnabled = value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (key == "GameAutoEnter") s.GameAutoEnter = value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (key == "GameDoNotDisturb") s.GameDoNotDisturb = value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (key == "DesktopThemeEnabled") s.DesktopThemeEnabled = value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (key == "WallpaperBackdrop") s.WallpaperBackdrop = value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (key == "OverviewStyle") s.OverviewStyle = (value == "minimal" || value == "dense" || value == "hero") ? value : "compact";
                    else if (key == "CpuWarn" && double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out d)) s.CpuWarn = TelemetryService.Clamp(d, 50, 100);
                    else if (key == "GpuWarn" && double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out d)) s.GpuWarn = TelemetryService.Clamp(d, 50, 100);
                }
            }
            catch { }
            return s;
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Dir);
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("# REDLINE Control — пользовательские настройки");
                sb.AppendLine("Topmost=" + (Topmost ? "1" : "0"));
                sb.AppendLine("AlertsEnabled=" + (AlertsEnabled ? "1" : "0"));
                sb.AppendLine("GameAutoEnter=" + (GameAutoEnter ? "1" : "0"));
                sb.AppendLine("GameDoNotDisturb=" + (GameDoNotDisturb ? "1" : "0"));
                sb.AppendLine("DesktopThemeEnabled=" + (DesktopThemeEnabled ? "1" : "0"));
                sb.AppendLine("WallpaperBackdrop=" + (WallpaperBackdrop ? "1" : "0"));
                sb.AppendLine("OverviewStyle=" + (OverviewStyle == "minimal" || OverviewStyle == "dense" || OverviewStyle == "hero" ? OverviewStyle : "compact"));
                sb.AppendLine("CpuWarn=" + CpuWarn.ToString("0.#", CultureInfo.InvariantCulture));
                sb.AppendLine("GpuWarn=" + GpuWarn.ToString("0.#", CultureInfo.InvariantCulture));
                File.WriteAllText(FilePath, sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }
    }

    public class AudioInfo
    {
        public bool Available;
        public double Volume;
        public bool Muted;
        public string Error = "";
    }

    public static class AudioControl
    {
        private const int CLSCTX_ALL = 23;

        private enum EDataFlow { eRender = 0, eCapture = 1, eAll = 2 }
        private enum ERole { eConsole = 0, eMultimedia = 1, eCommunications = 2 }

        [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
        private class MMDeviceEnumeratorComObject { }

        [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceEnumerator
        {
            [PreserveSig] int EnumAudioEndpoints(EDataFlow dataFlow, uint dwStateMask, out IntPtr ppDevices);
            [PreserveSig] int GetDefaultAudioEndpoint(EDataFlow dataFlow, ERole role, out IMMDevice ppEndpoint);
            [PreserveSig] int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string pwstrId, out IMMDevice ppDevice);
            [PreserveSig] int RegisterEndpointNotificationCallback(IntPtr pClient);
            [PreserveSig] int UnregisterEndpointNotificationCallback(IntPtr pClient);
        }

        [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDevice
        {
            [PreserveSig] int Activate(ref Guid iid, uint dwClsCtx, IntPtr pActivationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
        }

        [ComImport, Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioEndpointVolume
        {
            [PreserveSig] int RegisterControlChangeNotify(IntPtr pNotify);
            [PreserveSig] int UnregisterControlChangeNotify(IntPtr pNotify);
            [PreserveSig] int GetChannelCount(out uint pnChannelCount);
            [PreserveSig] int SetMasterVolumeLevel(float fLevelDB, ref Guid pguidEventContext);
            [PreserveSig] int SetMasterVolumeLevelScalar(float fLevel, ref Guid pguidEventContext);
            [PreserveSig] int GetMasterVolumeLevel(out float pfLevelDB);
            [PreserveSig] int GetMasterVolumeLevelScalar(out float pfLevel);
            [PreserveSig] int SetChannelVolumeLevel(uint nChannel, float fLevelDB, ref Guid pguidEventContext);
            [PreserveSig] int SetChannelVolumeLevelScalar(uint nChannel, float fLevel, ref Guid pguidEventContext);
            [PreserveSig] int GetChannelVolumeLevel(uint nChannel, out float pfLevelDB);
            [PreserveSig] int GetChannelVolumeLevelScalar(uint nChannel, out float pfLevel);
            [PreserveSig] int SetMute([MarshalAs(UnmanagedType.Bool)] bool bMute, ref Guid pguidEventContext);
            [PreserveSig] int GetMute([MarshalAs(UnmanagedType.Bool)] out bool pbMute);
        }

        private static bool Open(out IAudioEndpointVolume volume, out IMMDevice device, out IMMDeviceEnumerator enumerator)
        {
            volume = null;
            device = null;
            enumerator = null;
            object com = null;
            try
            {
                com = new MMDeviceEnumeratorComObject();
                enumerator = (IMMDeviceEnumerator)com;
                IMMDevice dev;
                int hr = enumerator.GetDefaultAudioEndpoint(EDataFlow.eRender, ERole.eMultimedia, out dev);
                if (hr != 0 || dev == null) return false;
                device = dev;
                Guid iid = typeof(IAudioEndpointVolume).GUID;
                object obj;
                hr = device.Activate(ref iid, CLSCTX_ALL, IntPtr.Zero, out obj);
                if (hr != 0 || obj == null) return false;
                volume = (IAudioEndpointVolume)obj;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static void Close(IAudioEndpointVolume volume, IMMDevice device, IMMDeviceEnumerator enumerator)
        {
            try { if (volume != null && Marshal.IsComObject(volume)) Marshal.ReleaseComObject(volume); } catch { }
            try { if (device != null && Marshal.IsComObject(device)) Marshal.ReleaseComObject(device); } catch { }
            try { if (enumerator != null && Marshal.IsComObject(enumerator)) Marshal.ReleaseComObject(enumerator); } catch { }
        }

        public static AudioInfo GetInfo()
        {
            AudioInfo info = new AudioInfo();
            IAudioEndpointVolume volume;
            IMMDevice device;
            IMMDeviceEnumerator enumerator;
            if (!Open(out volume, out device, out enumerator))
            {
                info.Error = "Аудиоустройство воспроизведения не найдено";
                Close(volume, device, enumerator);
                return info;
            }
            try
            {
                float scalar;
                bool muted;
                int hr = volume.GetMasterVolumeLevelScalar(out scalar);
                int hr2 = volume.GetMute(out muted);
                if (hr == 0 && hr2 == 0)
                {
                    info.Available = true;
                    info.Volume = TelemetryService.Clamp(scalar * 100.0, 0, 100);
                    info.Muted = muted;
                }
            }
            catch { }
            finally { Close(volume, device, enumerator); }
            return info;
        }

        public static bool SetVolume(double percent)
        {
            IAudioEndpointVolume volume;
            IMMDevice device;
            IMMDeviceEnumerator enumerator;
            if (!Open(out volume, out device, out enumerator))
            {
                Close(volume, device, enumerator);
                return false;
            }
            try
            {
                Guid ctx = Guid.Empty;
                float scalar = (float)(TelemetryService.Clamp(percent, 0, 100) / 100.0);
                return volume.SetMasterVolumeLevelScalar(scalar, ref ctx) == 0;
            }
            catch { return false; }
            finally { Close(volume, device, enumerator); }
        }

        public static bool SetMuted(bool muted)
        {
            IAudioEndpointVolume volume;
            IMMDevice device;
            IMMDeviceEnumerator enumerator;
            if (!Open(out volume, out device, out enumerator))
            {
                Close(volume, device, enumerator);
                return false;
            }
            try
            {
                Guid ctx = Guid.Empty;
                return volume.SetMute(muted, ref ctx) == 0;
            }
            catch { return false; }
            finally { Close(volume, device, enumerator); }
        }
    }

    public class PowerPlanInfo
    {
        public string Guid = "";
        public string Name = "";
        public bool Active;
    }

    public static class PowerPlanService
    {
        public const string Balanced = "381b4222-f694-41f0-9685-ff5bb260df2e";
        public const string HighPerformance = "8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c";
        public const string PowerSaver = "a1841308-3541-4fab-bc81-f71556f20b4a";
        public const string Ultimate = "e9a42b02-d5df-448d-aa00-03f14749eb61";

        private static string RunHiddenCapture(string file, string args)
        {
            ProcessStartInfo psi = new ProcessStartInfo(file, args);
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            try { psi.StandardOutputEncoding = Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage); } catch { }
            try { psi.StandardErrorEncoding = psi.StandardOutputEncoding; } catch { }
            using (Process p = Process.Start(psi))
            {
                string text = p.StandardOutput.ReadToEnd();
                string err = p.StandardError.ReadToEnd();
                p.WaitForExit(4000);
                if (string.IsNullOrEmpty(text)) return err;
                return text;
            }
        }

        public static string FriendlyName(string guid, string fallback)
        {
            string g = (guid ?? "").ToLowerInvariant();
            if (g == Balanced) return "Сбалансированная";
            if (g == HighPerformance) return "Высокая производительность";
            if (g == PowerSaver) return "Экономия энергии";
            if (g == Ultimate) return "Максимальная производительность";
            return string.IsNullOrWhiteSpace(fallback) ? guid : fallback.Trim();
        }

        public static List<PowerPlanInfo> List(out string error)
        {
            error = "";
            List<PowerPlanInfo> plans = new List<PowerPlanInfo>();
            try
            {
                string text = RunHiddenCapture("powercfg.exe", "/list");
                Regex re = new Regex(@"(?:GUID схемы питания:|Power Scheme GUID:)\s*([0-9a-fA-F\-]{36})\s*\((.+?)\)\s*(\*)?", RegexOptions.IgnoreCase);
                foreach (Match m in re.Matches(text))
                {
                    PowerPlanInfo p = new PowerPlanInfo();
                    p.Guid = m.Groups[1].Value.ToLowerInvariant();
                    p.Name = FriendlyName(p.Guid, m.Groups[2].Value);
                    p.Active = m.Groups[3].Success;
                    plans.Add(p);
                }
                if (plans.Count == 0) error = "Планы питания не найдены";
            }
            catch (Exception ex)
            {
                error = ex.GetBaseException().Message;
            }
            return plans;
        }

        public static bool SetActive(string guid, out string error)
        {
            error = "";
            try
            {
                string text = RunHiddenCapture("powercfg.exe", "/setactive " + guid);
                return text.IndexOf("error", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("ошиб", StringComparison.OrdinalIgnoreCase) < 0;
            }
            catch (Exception ex)
            {
                error = ex.GetBaseException().Message;
                return false;
            }
        }
    }

    public static class ToolsLauncher
    {
        public static bool Launch(string key, out string error)
        {
            error = "";
            try
            {
                ProcessStartInfo psi;
                if (key == "taskmgr") psi = new ProcessStartInfo("taskmgr.exe");
                else if (key == "explorer") psi = new ProcessStartInfo("explorer.exe", "shell:MyComputerFolder");
                else if (key == "terminal") psi = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe"), "-NoLogo");
                else if (key == "notepad") psi = new ProcessStartInfo("notepad.exe");
                else if (key == "calc") psi = new ProcessStartInfo("calc.exe");
                else if (key == "settings") psi = new ProcessStartInfo("ms-settings:about");
                else if (key == "devmgmt") psi = new ProcessStartInfo("mmc.exe", "devmgmt.msc");
                else if (key == "control") psi = new ProcessStartInfo("control.exe");
                else if (key == "msinfo") psi = new ProcessStartInfo("msinfo32.exe");
                else if (key == "cleanmgr") psi = new ProcessStartInfo("cleanmgr.exe");
                else if (key == "diskmgmt") psi = new ProcessStartInfo("mmc.exe", "diskmgmt.msc");
                else if (key == "networkConnections") psi = new ProcessStartInfo("control.exe", "ncpa.cpl");
                else { error = "Неизвестный инструмент"; return false; }
                psi.UseShellExecute = true;
                Process.Start(psi);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.GetBaseException().Message;
                return false;
            }
        }
    }

    public static class PowerActions
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool LockWorkStation();

        [DllImport("powrprof.dll", SetLastError = true)]
        private static extern bool SetSuspendState(bool hibernate, bool forceCritical, bool disableWakeEvent);

        public static bool Lock(out string error)
        {
            error = "";
            bool ok = LockWorkStation();
            if (!ok) error = "Windows не разрешила заблокировать сеанс";
            return ok;
        }

        public static bool Sleep(out string error)
        {
            error = "";
            bool ok = SetSuspendState(false, false, false);
            if (!ok) error = "Windows не разрешила перевести ПК в сон";
            return ok;
        }

        public static bool Shutdown(string mode, out string error)
        {
            error = "";
            try
            {
                string args;
                if (mode == "restart") args = "/r /t 0";
                else if (mode == "shutdown") args = "/s /t 0";
                else if (mode == "logoff") args = "/l";
                else { error = "Неизвестное действие"; return false; }
                ProcessStartInfo psi = new ProcessStartInfo("shutdown.exe", args);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                Process.Start(psi);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.GetBaseException().Message;
                return false;
            }
        }
    }

    public static class WakeLockService
    {
        private const uint ES_CONTINUOUS = 0x80000000;
        private const uint ES_SYSTEM_REQUIRED = 0x00000001;
        private const uint ES_DISPLAY_REQUIRED = 0x00000002;
        private static bool _active;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint SetThreadExecutionState(uint esFlags);

        public static bool Active { get { return _active; } }

        public static bool Set(bool active)
        {
            try
            {
                uint result = SetThreadExecutionState(ES_CONTINUOUS | (active ? (ES_SYSTEM_REQUIRED | ES_DISPLAY_REQUIRED) : 0));
                _active = active && result != 0;
                return _active == active;
            }
            catch { return false; }
        }
    }

    public static class AutostartService
    {
        public const string TaskName = "Redline Control";

        private static string RunHidden(string file, string args)
        {
            ProcessStartInfo psi = new ProcessStartInfo(file, args);
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            using (Process p = Process.Start(psi))
            {
                string text = p.StandardOutput.ReadToEnd();
                string err = p.StandardError.ReadToEnd();
                p.WaitForExit(5000);
                return text + "\n" + err;
            }
        }

        public static bool IsInstalled()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("schtasks.exe", "/Query /TN \"" + TaskName + "\"");
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                using (Process p = Process.Start(psi))
                {
                    p.StandardOutput.ReadToEnd();
                    p.StandardError.ReadToEnd();
                    p.WaitForExit(4000);
                    return p.ExitCode == 0;
                }
            }
            catch { return false; }
        }

        public static bool IsEnabled()
        {
            try
            {
                string xml = RunHidden("schtasks.exe", "/Query /TN \"" + TaskName + "\" /XML");
                if (xml.IndexOf("<Task", StringComparison.OrdinalIgnoreCase) < 0) return false;
                Match m = Regex.Match(xml, @"<Settings>[\s\S]*?<Enabled>\s*(true|false)\s*</Enabled>", RegexOptions.IgnoreCase);
                if (m.Success) return m.Groups[1].Value.Equals("true", StringComparison.OrdinalIgnoreCase);
                return true;
            }
            catch { return false; }
        }

        public static bool Install(out string error)
        {
            error = "";
            try
            {
                string exe = System.Reflection.Assembly.GetExecutingAssembly().Location;
                string dir = Path.GetDirectoryName(exe);
                string dataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RedlineControl");
                Directory.CreateDirectory(dataDir);
                string xmlPath = Path.Combine(dataDir, "RedlineControl.task.xml");
                string user = Environment.UserDomainName + "\\" + Environment.UserName;
                string x = "<?xml version=\"1.0\" encoding=\"UTF-16\"?>\r\n" +
                    "<Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">\r\n" +
                    "  <RegistrationInfo><Description>REDLINE Control — панель мониторинга и управления ПК на малом дисплее 1600×900.</Description></RegistrationInfo>\r\n" +
                    "  <Triggers><LogonTrigger><Enabled>true</Enabled><UserId>" + SecurityElement.Escape(user) + "</UserId><Delay>PT8S</Delay></LogonTrigger></Triggers>\r\n" +
                    "  <Principals><Principal id=\"Author\"><UserId>" + SecurityElement.Escape(user) + "</UserId><LogonType>InteractiveToken</LogonType><RunLevel>HighestAvailable</RunLevel></Principal></Principals>\r\n" +
                    "  <Settings><MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy><DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries><StopIfGoingOnBatteries>false</StopIfGoingOnBatteries><AllowHardTerminate>true</AllowHardTerminate><StartWhenAvailable>true</StartWhenAvailable><RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable><AllowStartOnDemand>true</AllowStartOnDemand><Enabled>true</Enabled><Hidden>false</Hidden><RunOnlyIfIdle>false</RunOnlyIfIdle><WakeToRun>false</WakeToRun><ExecutionTimeLimit>PT0S</ExecutionTimeLimit><Priority>7</Priority></Settings>\r\n" +
                    "  <Actions Context=\"Author\"><Exec><Command>" + SecurityElement.Escape(exe) + "</Command><Arguments>--autostart</Arguments><WorkingDirectory>" + SecurityElement.Escape(dir) + "</WorkingDirectory></Exec></Actions>\r\n" +
                    "</Task>\r\n";
                File.WriteAllText(xmlPath, x, Encoding.Unicode);
                string result = RunHidden("schtasks.exe", "/Create /TN \"" + TaskName + "\" /XML \"" + xmlPath + "\" /F");
                if (!IsInstalled())
                {
                    error = "Не удалось зарегистрировать задачу автозапуска. " + result.Trim();
                    return false;
                }
                RunHidden("schtasks.exe", "/Change /TN \"" + TaskName + "\" /ENABLE");
                return true;
            }
            catch (Exception ex)
            {
                error = ex.GetBaseException().Message;
                return false;
            }
        }

        public static bool SetEnabled(bool enabled, out string error)
        {
            error = "";
            try
            {
                if (enabled)
                {
                    if (!IsInstalled()) return Install(out error);
                    RunHidden("schtasks.exe", "/Change /TN \"" + TaskName + "\" /ENABLE");
                }
                else
                {
                    if (IsInstalled()) RunHidden("schtasks.exe", "/Change /TN \"" + TaskName + "\" /DISABLE");
                }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.GetBaseException().Message;
                return false;
            }
        }
    }
}
