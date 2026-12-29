using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace RedlineControl
{
    public static class PreviewRunner
    {
        public static int Run(string outputDir, bool compact, bool publicPreview)
        {
            try
            {
                Directory.CreateDirectory(outputDir);
                Application app = new Application();
                app.ShutdownMode = ShutdownMode.OnExplicitShutdown;
                app.DispatcherUnhandledException += delegate(object s, DispatcherUnhandledExceptionEventArgs e)
                {
                    Program.LogError("PREVIEW", e.Exception);
                    e.Handled = true;
                };
                MainWindow window = new MainWindow(true, compact, publicPreview);
                window.Loaded += delegate
                {
                    DispatcherTimer starter = new DispatcherTimer();
                    starter.Interval = TimeSpan.FromMilliseconds(500);
                    starter.Tick += delegate
                    {
                        starter.Stop();
                CaptureAll(window, outputDir, publicPreview);
                    };
                    starter.Start();
                };
                window.Show();
                app.Run();
                return 0;
            }
            catch (Exception ex)
            {
                Program.LogError("PREVIEW-START", ex);
                try { File.WriteAllText(Path.Combine(outputDir, "preview-error.txt"), ex.ToString(), Encoding.UTF8); } catch { }
                return 1;
            }
        }

        private static async void CaptureAll(MainWindow window, string outputDir, bool publicPreview)
        {
            try
            {
                for (int i = 0; i < 8; i++)
                {
                    await Task.Delay(800);
                    if (window.CurrentSnapshot != null) break;
                }
                await Task.Delay(16000);
                string[] pages = new string[] { "overview", "cooling", "system", "storage", "network", "control" };
                string[] files = new string[] { "01-overview.png", "02-cooling.png", "03-system.png", "04-storage.png", "05-network.png", "06-control.png" };
                for (int i = 0; i < pages.Length; i++)
                {
                    window.PreviewNavigate(pages[i]);
                    await Task.Delay(650);
                    window.RenderToPng(Path.Combine(outputDir, files[i]));
                    if (pages[i] == "network" && !publicPreview)
                    {
                        window.PreviewRunNetworkDiagnostics();
                        await Task.Delay(6500);
                        window.RenderToPng(Path.Combine(outputDir, "05b-network-ping.png"));
                    }
                }
                window.PreviewToggleGameHud();
                await Task.Delay(700);
                window.RenderToPng(Path.Combine(outputDir, "09-game-hud.png"));
                window.PreviewToggleGameHud();
                await Task.Delay(300);
                window.PreviewNavigate("control");
                await Task.Delay(400);
                window.PreviewOpenSettings();
                await Task.Delay(400);
                window.RenderToPng(Path.Combine(outputDir, "07-settings.png"));
                window.PreviewCloseModal();
                await Task.Delay(250);
                window.PreviewConfirmPower("shutdown");
                await Task.Delay(350);
                window.RenderToPng(Path.Combine(outputDir, "08-confirm-shutdown.png"));
                window.PreviewCloseModal();
                TelemetrySnapshot s = window.CurrentSnapshot;
                if (s != null)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("time=" + s.Time.ToString("yyyy-MM-dd HH:mm:ss"));
                    sb.AppendLine("source=" + s.SensorSource);
                    sb.AppendLine("cpu=" + s.CpuName);
                    sb.AppendLine("cpu_temp=" + s.CpuTemp.ToString("0.0", Palette.Ru) + " peak=" + s.PeakCpuTemp.ToString("0.0", Palette.Ru));
                    sb.AppendLine("cpu_load=" + s.CpuLoad.ToString("0.0", Palette.Ru));
                    sb.AppendLine("cpu_clock_mhz=" + s.CpuClockMHz.ToString("0", Palette.Ru));
                    sb.AppendLine("cpu_power_w=" + s.CpuPowerW.ToString("0.00", Palette.Ru));
                    sb.AppendLine("cpu_fan_rpm=" + s.CpuFanRpm.ToString("0", Palette.Ru));
                    sb.AppendLine("cpu_cores=" + s.CpuCores + " threads=" + s.CpuThreads);
                    sb.AppendLine("gpu=" + s.GpuName);
                    sb.AppendLine("gpu_temp=" + s.GpuTemp.ToString("0.0", Palette.Ru) + " hotspot=" + s.GpuHotspot.ToString("0.0", Palette.Ru));
                    sb.AppendLine("gpu_load=" + s.GpuLoad.ToString("0.0", Palette.Ru));
                    sb.AppendLine("gpu_vram_mb=" + s.GpuMemUsedMB.ToString("0", Palette.Ru) + "/" + s.GpuMemTotalMB.ToString("0", Palette.Ru));
                    sb.AppendLine("gpu_fan_percent=" + s.GpuFanPercent.ToString("0", Palette.Ru));
                    sb.AppendLine("ram_used_gb=" + s.RamUsedGB.ToString("0.0", Palette.Ru) + " total=" + s.RamTotalGB.ToString("0.0", Palette.Ru));
                    sb.AppendLine("uptime=" + Ui.FormatUptime(s.UptimeSeconds));
                    sb.AppendLine("network=" + s.NetName + " ip=" + s.NetIPv4 + " gw=" + s.NetGateway + " mac=" + s.NetMac + " speed_gbps=" + s.NetLinkGbps.ToString("0.##", Palette.Ru));
                    sb.AppendLine("processes=" + s.ProcessCount);
                    sb.AppendLine("board_temps=" + s.BoardTemps.Count + " fans=" + s.Fans.Count + " voltages=" + s.Voltages.Count);
                    foreach (DiskVolumeInfo d in s.Disks)
                        sb.AppendLine(string.Format(Palette.Ru, "disk {0}: {1} | {2} | {3:0.0}/{4:0.0} GB ({5:0}%) | temp {6} | health {7}", d.Letter, d.Label, d.Model, d.UsedGB, d.TotalGB, d.UsedPercent, Ui.FormatTemp(d.TemperatureC), double.IsNaN(d.HealthPercent) ? "n/a" : d.HealthPercent.ToString("0", Palette.Ru) + "%"));
                    sb.AppendLine("audio_volume=" + (window.AudioInfoForPreview != null && window.AudioInfoForPreview.Available ? window.AudioInfoForPreview.Volume.ToString("0", Palette.Ru) + "%" : "unavailable"));
                    sb.AppendLine("plans=" + window.PlanCountForPreview);
                    File.WriteAllText(Path.Combine(outputDir, "telemetry.txt"), sb.ToString(), Encoding.UTF8);
                }
                File.WriteAllText(Path.Combine(outputDir, "snapshot-ok.txt"), "OK " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), Encoding.UTF8);
                window.Close();
                Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
                Program.LogError("PREVIEW-CAPTURE", ex);
                try { File.WriteAllText(Path.Combine(outputDir, "preview-error.txt"), ex.ToString(), Encoding.UTF8); } catch { }
                try { window.Close(); Application.Current.Shutdown(); } catch { }
            }
        }
    }
}
