using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace RedlineLauncher
{
    internal static class Launcher
    {
        [STAThread]
        private static int Main()
        {
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("schtasks.exe", "/Run /TN \"Redline Control\"");
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                using (Process p = Process.Start(psi))
                {
                    p.StandardOutput.ReadToEnd();
                    p.StandardError.ReadToEnd();
                    if (p.WaitForExit(5000) && p.ExitCode == 0) return 0;
                }
            }
            catch { }
            try
            {
                string exe = Path.Combine(dir, "RedlineControl.exe");
                if (!File.Exists(exe))
                {
                    MessageBox.Show("Не найден RedlineControl.exe рядом с лаунчером.", "REDLINE Control", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return 1;
                }
                ProcessStartInfo psi = new ProcessStartInfo(exe);
                psi.UseShellExecute = true;
                psi.Verb = "runas";
                psi.WorkingDirectory = dir;
                Process.Start(psi);
                return 0;
            }
            catch (System.ComponentModel.Win32Exception)
            {
                return 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось запустить REDLINE Control:\n\n" + ex.Message, "REDLINE Control", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }
        }
    }
}
