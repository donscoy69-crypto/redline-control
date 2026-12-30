using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace RedlineControl
{
    /// <summary>
    /// PresentMon opens a Windows ETW trace session named by --session_name.
    /// Killing PresentMon does not stop that session, and leaked sessions count
    /// against the Windows ETW session limit. Once the limit is reached every
    /// new PresentMon start fails with ERROR_NO_SYSTEM_RESOURCES (1450), so the
    /// FPS counter stays empty. These helpers stop only our own sessions.
    /// </summary>
    internal static class PresentMonSessions
    {
        public const string SessionName = "RedlineControl-FPS";
        private const string Prefix = "RedlineControl-";
        private static readonly Regex NamePattern = new Regex(
            @"RedlineControl-[A-Za-z0-9_-]+", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        /// <summary>Returns all active ETW sessions that belong to REDLINE.</summary>
        public static string[] GetActive()
        {
            List<string> result = new List<string>();
            try
            {
                string output = RunLogman("query -ets");
                HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (Match match in NamePattern.Matches(output))
                {
                    if (seen.Add(match.Value)) result.Add(match.Value);
                }
            }
            catch { }
            return result.ToArray();
        }

        /// <summary>Stops every leftover REDLINE ETW session (including old versions).</summary>
        public static void StopAll()
        {
            foreach (string name in GetActive()) Stop(name);
        }

        /// <summary>Stops a single REDLINE ETW session, ignoring sessions that are already gone.</summary>
        public static void Stop(string name)
        {
            if (string.IsNullOrEmpty(name) ||
                !name.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase)) return;
            try { RunLogman("stop \"" + name + "\" -ets"); }
            catch { }
        }

        private static string RunLogman(string arguments)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "logman.exe";
            psi.Arguments = arguments;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            // Only ASCII session names are parsed, so the OEM-localized logman text
            // around them does not matter.
            psi.StandardOutputEncoding = Encoding.UTF8;
            psi.StandardErrorEncoding = Encoding.UTF8;
            using (Process p = new Process())
            {
                p.StartInfo = psi;
                if (!p.Start()) return "";
                string output = p.StandardOutput.ReadToEnd();
                string error = p.StandardError.ReadToEnd();
                if (!p.WaitForExit(4000))
                {
                    try { p.Kill(); } catch { }
                }
                return output + "\r\n" + error;
            }
        }
    }
}
