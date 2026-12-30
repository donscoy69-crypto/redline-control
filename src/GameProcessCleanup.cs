using System;
using System.Diagnostics;
using System.Management;

namespace RedlineControl
{
    public partial class MainWindow
    {
        /// <summary>
        /// Remove leftover PresentMon helpers that were started by a previous REDLINE
        /// session and survived an abnormal shutdown. Only our own helpers are touched:
        /// their command line contains the "RedlineControl-" session prefix.
        /// </summary>
        private void CleanupOrphanPresentMon()
        {
            if (_previewMode) return;
            try
            {
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(
                    "SELECT ProcessId, CommandLine FROM Win32_Process WHERE Name = 'PresentMon.exe'"))
                {
                    foreach (ManagementObject mo in searcher.Get())
                    {
                        try
                        {
                            string cmd = (mo["CommandLine"] ?? "").ToString();
                            if (cmd.IndexOf("RedlineControl-", StringComparison.OrdinalIgnoreCase) < 0) continue;
                            int pid;
                            if (!int.TryParse((mo["ProcessId"] ?? "0").ToString(), out pid) || pid <= 0) continue;
                            try { Process.GetProcessById(pid).Kill(); } catch { }
                        }
                        catch { }
                    }
                }
            }
            catch { }
            try { PresentMonSessions.StopAll(); } catch { }
        }
    }
}
