using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;

namespace RedlineControl
{
    public static class SelfTestRunner
    {
        public static int Run(string outputPath)
        {
            List<string> lines = new List<string>();
            int pass = 0, fail = 0;
            Action<string, bool, string> check = delegate(string name, bool ok, string detail)
            {
                if (ok) pass++; else fail++;
                lines.Add((ok ? "[PASS] " : "[FAIL] ") + name + " — " + detail);
            };
            try
            {
                lines.Add("REDLINE Control self-test · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                lines.Add("admin=" + new System.Security.Principal.WindowsPrincipal(System.Security.Principal.WindowsIdentity.GetCurrent()).IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator));

                // Audio: change, verify, restore.
                AudioInfo before = AudioControl.GetInfo();
                if (!before.Available)
                {
                    check("audio", false, "default playback device unavailable: " + before.Error);
                }
                else
                {
                    double target = before.Volume > 50 ? before.Volume - 7 : before.Volume + 7;
                    bool setOk = AudioControl.SetVolume(target);
                    AudioInfo after = AudioControl.GetInfo();
                    bool volOk = setOk && after.Available && Math.Abs(after.Volume - target) <= 0.6;
                    check("audio volume change", volOk, string.Format(Palette.Ru, "{0:0}% -> {1:0}% -> {2:0}%", before.Volume, target, after.Volume));
                    bool muteOk = AudioControl.SetMuted(!before.Muted);
                    AudioInfo mutedInfo = AudioControl.GetInfo();
                    bool muteVerified = muteOk && mutedInfo.Available && mutedInfo.Muted == !before.Muted;
                    check("audio mute toggle", muteVerified, "muted after toggle=" + mutedInfo.Muted.ToString());
                    AudioControl.SetMuted(before.Muted);
                    AudioControl.SetVolume(before.Volume);
                    AudioInfo restored = AudioControl.GetInfo();
                    check("audio restored", restored.Available && Math.Abs(restored.Volume - before.Volume) <= 0.6 && restored.Muted == before.Muted, string.Format(Palette.Ru, "volume={0:0}% muted={1}", restored.Volume, restored.Muted));
                }

                // Power plans: switch for a moment and restore the original scheme.
                string planErr;
                List<PowerPlanInfo> plans = PowerPlanService.List(out planErr);
                check("power plans enumerated", plans.Count > 0, plans.Count + " plans, error='" + planErr + "'");
                if (plans.Count > 0)
                {
                    PowerPlanInfo active = plans.FirstOrDefault(p => p.Active);
                    if (active == null) active = plans[0];
                    PowerPlanInfo target = plans.FirstOrDefault(p => p.Guid == PowerPlanService.HighPerformance && p.Guid != active.Guid);
                    if (target == null) target = plans.FirstOrDefault(p => p.Guid != active.Guid);
                    if (target == null)
                    {
                        check("power plan switch", false, "only one plan available");
                    }
                    else
                    {
                        string err;
                        bool okSet = PowerPlanService.SetActive(target.Guid, out err);
                        List<PowerPlanInfo> afterList = PowerPlanService.List(out err);
                        PowerPlanInfo afterActive = afterList.FirstOrDefault(p => p.Active);
                        check("power plan switch", okSet && afterActive != null && afterActive.Guid == target.Guid, (active.Name ?? "?") + " -> " + target.Name + " -> " + (afterActive != null ? afterActive.Name : "?"));
                        PowerPlanService.SetActive(active.Guid, out err);
                        List<PowerPlanInfo> restoredList = PowerPlanService.List(out err);
                        PowerPlanInfo restoredActive = restoredList.FirstOrDefault(p => p.Active);
                        check("power plan restored", restoredActive != null && restoredActive.Guid == active.Guid, restoredActive != null ? restoredActive.Name : "unknown");
                    }
                }

                // Wake lock.
                bool wlOn = WakeLockService.Set(true);
                bool wlOnState = WakeLockService.Active;
                bool wlOff = WakeLockService.Set(false);
                check("keep-awake toggle", wlOn && wlOnState && wlOff && !WakeLockService.Active, "on=" + wlOnState + " off=" + WakeLockService.Active);

                // Autostart task state (does not modify it).
                bool taskInstalled = AutostartService.IsInstalled();
                bool taskEnabled = taskInstalled && AutostartService.IsEnabled();
                check("autostart task", taskInstalled && taskEnabled, "installed=" + taskInstalled + " enabled=" + taskEnabled);

                // Tool paths.
                string sys = Environment.SystemDirectory;
                string[] required = new string[] { "taskmgr.exe", "explorer.exe", "powershell.exe", "notepad.exe", "calc.exe", "control.exe", "mmc.exe", "msinfo32.exe", "cleanmgr.exe", "devmgmt.msc", "diskmgmt.msc" };
                List<string> missing = new List<string>();
                foreach (string f in required)
                {
                    string p = (f == "explorer.exe") ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe") : (f == "powershell.exe" ? Path.Combine(sys, @"WindowsPowerShell\v1.0\powershell.exe") : Path.Combine(sys, f));
                    if (!File.Exists(p)) missing.Add(f);
                }
                check("tools present", missing.Count == 0, missing.Count == 0 ? "all tool targets found" : "missing: " + string.Join(", ", missing.ToArray()));

                // Network ping, independent check.
                string gateway = "—";
                try
                {
                    foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                    {
                        if (ni.OperationalStatus != OperationalStatus.Up) continue;
                        foreach (GatewayIPAddressInformation g in ni.GetIPProperties().GatewayAddresses)
                        {
                            if (g.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork) { gateway = g.Address.ToString(); break; }
                        }
                        if (gateway != "—") break;
                    }
                }
                catch { }
                bool gwOk = PingOnce(gateway);
                bool inetOk = PingOnce("1.1.1.1");
                check("ping gateway", gwOk, gateway);
                lines.Add("[INFO] ping 1.1.1.1 reachable=" + inetOk);

                // Live sensor check.
                bool sensorOk = false;
                float cpuTemp = 0;
                LibreHardwareMonitor.Hardware.Computer c = null;
                try
                {
                    c = new LibreHardwareMonitor.Hardware.Computer();
                    c.IsCpuEnabled = true; c.IsGpuEnabled = true; c.IsMotherboardEnabled = true; c.IsStorageEnabled = true;
                    c.Open();
                    System.Threading.Thread.Sleep(900);
                    foreach (LibreHardwareMonitor.Hardware.IHardware hw in c.Hardware)
                    {
                        try { hw.Update(); } catch { }
                        if (hw.HardwareType == LibreHardwareMonitor.Hardware.HardwareType.Cpu)
                        {
                            foreach (LibreHardwareMonitor.Hardware.ISensor sen in hw.Sensors)
                                if (sen.SensorType == LibreHardwareMonitor.Hardware.SensorType.Temperature && sen.Name == "CPU Package" && sen.Value.HasValue) { cpuTemp = sen.Value.Value; sensorOk = cpuTemp > 0 && cpuTemp < 110; }
                        }
                    }
                }
                catch { }
                finally { try { if (c != null) c.Close(); } catch { } }
                check("LibreHardwareMonitor CPU temperature", sensorOk, string.Format(Palette.Ru, "CPU Package = {0:0}°C", cpuTemp));
            }
            catch (Exception ex)
            {
                lines.Add("[ERROR] " + ex.ToString());
                fail++;
            }
            lines.Add("SUMMARY pass=" + pass + " fail=" + fail);
            try
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RedlineControl");
                Directory.CreateDirectory(dir);
                File.WriteAllLines(Path.Combine(dir, "selftest.txt"), lines, Encoding.UTF8);
                if (!string.IsNullOrEmpty(outputPath)) File.WriteAllLines(outputPath, lines, Encoding.UTF8);
            }
            catch { }
            return fail == 0 ? 0 : 1;
        }

        private static bool PingOnce(string host)
        {
            if (string.IsNullOrEmpty(host) || host == "—") return false;
            try
            {
                using (Ping ping = new Ping())
                {
                    PingReply reply = ping.Send(host, 1500);
                    return reply != null && reply.Status == IPStatus.Success;
                }
            }
            catch { return false; }
        }
    }
}
