using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Forms = System.Windows.Forms;

namespace RedlineControl
{
    public class GameSessionInfo
    {
        public string Name = "";
        public string ProcessName = "";
        public string ExePath = "";
        public int Pid;
        public DateTime StartedAt = DateTime.MinValue;
        public string Source = "";
        public bool IsManual;
    }

    public class GameSessionSummary
    {
        public string Name = "";
        public int Pid;
        public double DurationSeconds;
        public double AvgFps = double.NaN;
        public double MinFps = double.NaN;
        public double MaxFps = double.NaN;
        public double AvgPing = double.NaN;
        public double MinPing = double.NaN;
        public double MaxPing = double.NaN;
    }

    public static class GameFinder
    {
        private static readonly Dictionary<string, string> KnownGames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "tanki.exe", "Мир танков" },
            { "korabli.exe", "Мир кораблей" },
            { "cs2.exe", "Counter-Strike 2" },
            { "dota2.exe", "Dota 2" },
            { "eurotrucks2.exe", "Euro Truck Simulator 2" },
            { "forzahorizon5.exe", "Forza Horizon 5" },
            { "pathofexilesteam.exe", "Path of Exile 2" },
            { "pathofexile_x64steam.exe", "Path of Exile 2" },
            { "pathofexile2.exe", "Path of Exile 2" },
            { "wotblitz.exe", "World of Tanks Blitz" },
            { "acodyssey.exe", "Assassin's Creed Odyssey" },
            { "civilizationvi.exe", "Civilization VI" },
            { "civilizationvi_dx12.exe", "Civilization VI" },
            { "tslgame.exe", "PUBG: Battlegrounds" },
            { "valorant-win64-shipping.exe", "VALORANT" },
            { "league of legends.exe", "League of Legends" },
            { "r5apex.exe", "Apex Legends" },
            { "r5apex_dx12.exe", "Apex Legends" },
            { "overwatch.exe", "Overwatch 2" },
            { "fortniteclient-win64-shipping.exe", "Fortnite" },
            { "gta5.exe", "Grand Theft Auto V" },
            { "gta5_enhanced.exe", "Grand Theft Auto V Enhanced" },
            { "minecraft.windows.exe", "Minecraft" },
            { "robloxplayerbeta.exe", "Roblox" },
            { "aces.exe", "War Thunder" },
            { "cyberpunk2077.exe", "Cyberpunk 2077" },
            { "eldenring.exe", "Elden Ring" },
            { "rocketleague.exe", "Rocket League" },
            { "destiny2.exe", "Destiny 2" },
            { "escapefromtarkov.exe", "Escape from Tarkov" },
            { "rainbowsix.exe", "Rainbow Six Siege" },
            { "rainbowsix_vulkan.exe", "Rainbow Six Siege" },
            { "warframe.x64.exe", "Warframe" },
            { "worldoftanks.exe", "World of Tanks" },
            { "worldofwarships.exe", "World of Warships" },
            { "skyrimse.exe", "The Elder Scrolls V: Skyrim" },
            { "starfield.exe", "Starfield" },
            { "hogwartslegacy.exe", "Hogwarts Legacy" },
            { "helldivers2.exe", "HELLDIVERS 2" },
            { "blackmythwukong.exe", "Black Myth: Wukong" },
            { "tldgame.exe", "The Long Dark" },
            { "control_dx12.exe", "Control" },
            { "wow.exe", "World of Warcraft" },
            { "wowclassic.exe", "World of Warcraft Classic" },
            { "guildwars2-64.exe", "Guild Wars 2" },
            { "witcher3.exe", "The Witcher 3" },
            { "metroexodus.exe", "Metro Exodus" },
            { "r6s.exe", "Rainbow Six Siege" },
        };

        private static readonly HashSet<string> ExcludedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "redlinecontrol.exe", "redlinelauncher.exe", "steam.exe", "steamservice.exe", "steamwebhelper.exe",
            "steamerrorreporter.exe", "gameoverlayui.exe", "gamemanagerservice.exe", "gamemanagerservice32.exe",
            "lgc_api.exe", "gamecheck.exe", "lestaerrormonitor.exe", "cef_browser_process.exe", "cef_subprocess.exe",
            "obs64.exe", "obs32.exe", "obs-browser-page.exe", "unitycrashhandler64.exe", "unitycrashhandler32.exe",
            "crashreportclient.exe", "easyanticheat_eos_setup.exe", "easyanticheat.exe", "beservice.exe",
            "vcredist_x64.exe", "vcredist_x86.exe", "dxsetup.exe", "redisthelper.exe", "unins000.exe", "uninstall.exe",
            "setup.exe", "installer.exe", "launcher.exe", "updater.exe", "gamecenter.exe", "gamecenteruiservice.exe",
            "gcstart.exe", "wgc.exe", "wgc_server.exe", "riotclientservices.exe", "leagueclient.exe",
            "epicgameslauncher.exe", "epicwebhelper.exe", "eosoverlayrenderer.exe", "overlay.exe", "discord.exe",
            "chrome.exe", "msedge.exe", "firefox.exe", "opera.exe", "brave.exe", "vivaldi.exe", "vlc.exe",
            "wmplayer.exe", "mpc-hc64.exe", "mpv.exe", "potplayer.exe", "powerpnt.exe", "explorer.exe", "dwm.exe",
            "applicationframehost.exe", "lockapp.exe", "shellexperiencehost.exe", "startmenuexperiencehost.exe",
            "taskmgr.exe", "regedit.exe", "cmd.exe", "powershell.exe", "pwsh.exe", "conhost.exe", "notepad.exe",
            "mstsc.exe", "zoom.exe", "teams.exe", "slack.exe", "outlook.exe", "winword.exe", "excel.exe",
            "code.exe", "devenv.exe", "javaw.exe", "java.exe",
            "nvidia app", "nvidia share", "nvidia overlay", "nvidia web helper", "nvidia shadowplay",
            "nvidia broadcast", "nvidia broadcast ui", "nvidia broadcast helper", "nvcontainer",
            "nvdisplay.container", "nvsphelper64", "nvsphelper32", "nvidia share.exe", "nvidia app.exe"
        };

        private static readonly string[] PathPatterns = new string[]
        {
            @"\steamapps\common\", @"\steamapps\common\steamworks shared\", @"\epic games\", @"\epicgames\",
            @"\riot games\", @"\battle.net\games\", @"\gog galaxy\games\", @"\ubisoft game launcher\games\",
            @"\ea games\", @"\origin games\", @"\xboxgames\", @"\games\korabli\", @"\games\tanki\",
            @"\world of tanks\", @"\world_of_tanks\", @"\world of warships\", @"\world_of_warships\"
        };

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(uint desiredAccess, bool inheritHandle, int processId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool QueryFullProcessImageName(IntPtr hProcess, uint flags, StringBuilder exeName, ref uint size);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr handle);

        private const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;

        private sealed class Candidate
        {
            public GameSessionInfo Info;
            public int Priority;
            public long Area;
            public long WorkingSet;
        }

        public static GameSessionInfo Detect(GameSessionInfo current)
        {
            Process[] procs;
            try { procs = Process.GetProcesses(); }
            catch { return null; }

            int ownPid = Process.GetCurrentProcess().Id;
            List<Candidate> candidates = new List<Candidate>();
            foreach (Process p in procs)
            {
                if (p.Id == ownPid) continue;
                string name = "";
                string path = "";
                try { name = (p.ProcessName ?? "").ToLowerInvariant(); } catch { }
                if (string.IsNullOrEmpty(name)) continue;
                if (ExcludedNames.Contains(name)) continue;
                path = GetProcessPath(p);

                int priority = 0;
                string source = "";
                if (IsKnown(name))
                {
                    priority = 3;
                    source = "known";
                }
                else if (!string.IsNullOrEmpty(path) && IsGamePath(path, name) && HasVisibleWindow(p))
                {
                    priority = 2;
                    source = "path";
                }
                else if (IsFullscreenUnknown(p, path))
                {
                    priority = 1;
                    source = "fullscreen";
                }
                if (priority == 0) continue;

                long ws = 0;
                try { ws = p.WorkingSet64; } catch { }
                long area = WindowArea(p);
                Candidate c = new Candidate();
                c.Info = new GameSessionInfo();
                c.Info.Pid = p.Id;
                c.Info.ProcessName = string.IsNullOrEmpty(p.ProcessName) ? name : p.ProcessName;
                c.Info.ExePath = path;
                c.Info.Source = source;
                c.Info.Name = FriendlyName(name, path);
                c.Info.StartedAt = (current != null && current.Pid == p.Id) ? current.StartedAt : DateTime.UtcNow;
                c.Priority = priority;
                c.Area = area;
                c.WorkingSet = ws;
                candidates.Add(c);
            }

            if (candidates.Count == 0) return null;
            Candidate best = null;
            foreach (Candidate c in candidates)
            {
                if (current != null && current.Pid == c.Info.Pid) { best = c; break; }
                if (best == null) { best = c; continue; }
                if (c.Priority > best.Priority) { best = c; continue; }
                if (c.Priority == best.Priority && c.Area > best.Area) { best = c; continue; }
                if (c.Priority == best.Priority && c.Area == best.Area && c.WorkingSet > best.WorkingSet) { best = c; }
            }
            if (best == null) return null;
            if (best.Info.StartedAt == DateTime.MinValue) best.Info.StartedAt = DateTime.UtcNow;
            return best.Info;
        }

        private static bool IsKnown(string name)
        {
            return KnownGames.ContainsKey(name) || KnownGames.ContainsKey(name + ".exe");
        }

        private static string FriendlyName(string name, string path)
        {
            string known;
            if (KnownGames.TryGetValue(name, out known)) return known;
            if (KnownGames.TryGetValue(name + ".exe", out known)) return known;
            if (!string.IsNullOrEmpty(path))
            {
                try
                {
                    FileVersionInfo fv = FileVersionInfo.GetVersionInfo(path);
                    if (!string.IsNullOrWhiteSpace(fv.ProductName) &&
                        fv.ProductName.IndexOf("Microsoft", StringComparison.OrdinalIgnoreCase) < 0 &&
                        fv.ProductName.IndexOf("Windows", StringComparison.OrdinalIgnoreCase) < 0)
                        return fv.ProductName;
                    if (!string.IsNullOrWhiteSpace(fv.FileDescription))
                        return fv.FileDescription;
                }
                catch { }
            }
            return BeautifyName(name);
        }

        private static string BeautifyName(string name)
        {
            if (string.IsNullOrEmpty(name)) return "Игра";
            string baseName = name;
            int dot = baseName.LastIndexOf('.');
            if (dot > 0) baseName = baseName.Substring(0, dot);
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < baseName.Length; i++)
            {
                char ch = baseName[i];
                if (i > 0 && char.IsUpper(ch) && char.IsLower(baseName[i - 1])) sb.Append(' ');
                sb.Append(ch);
            }
            string result = sb.ToString().Trim();
            if (result.Length == 0) result = baseName;
            if (result.Length > 1 && result[0] >= 'a' && result[0] <= 'z')
                result = char.ToUpper(result[0], CultureInfo.InvariantCulture) + result.Substring(1);
            return result;
        }

        private static bool IsGamePath(string path, string name)
        {
            string lp = path.ToLowerInvariant();
            bool matched = false;
            foreach (string pat in PathPatterns)
            {
                if (lp.Contains(pat)) { matched = true; break; }
            }
            if (!matched) return false;
            if (name.StartsWith("steam") || name.StartsWith("obs")) return false;
            if (name.StartsWith("unitycrash") || name.StartsWith("crashreport")) return false;
            return true;
        }

        private static string GetProcessPath(Process p)
        {
            try
            {
                IntPtr handle = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, false, p.Id);
                if (handle == IntPtr.Zero) return "";
                try
                {
                    StringBuilder sb = new StringBuilder(1024);
                    uint size = (uint)sb.Capacity;
                    if (QueryFullProcessImageName(handle, 0, sb, ref size))
                        return sb.ToString();
                }
                finally
                {
                    CloseHandle(handle);
                }
            }
            catch { }
            return "";
        }

        private static bool HasVisibleWindow(Process p)
        {
            try
            {
                if (p.MainWindowHandle == IntPtr.Zero) return false;
                return IsWindowVisible(p.MainWindowHandle) && !IsIconic(p.MainWindowHandle);
            }
            catch { return false; }
        }

        private static long WindowArea(Process p)
        {
            try
            {
                RECT r;
                if (p.MainWindowHandle == IntPtr.Zero) return 0;
                if (!GetWindowRect(p.MainWindowHandle, out r)) return 0;
                return Math.Max(0L, (long)(r.Right - r.Left)) * Math.Max(0L, (long)(r.Bottom - r.Top));
            }
            catch { return 0; }
        }

        private static bool IsFullscreenUnknown(Process p, string path)
        {
            try
            {
                if (p.MainWindowHandle == IntPtr.Zero) return false;
                if (!IsWindowVisible(p.MainWindowHandle) || IsIconic(p.MainWindowHandle)) return false;
                if (string.IsNullOrEmpty(path)) return false;
                string lp = path.ToLowerInvariant();
                if (lp.StartsWith(@"c:\windows\")) return false;
                if (lp.Contains(@"\windowsapps\")) return false;
                if (lp.Contains(@"\nvidia corporation\")) return false;
                if (lp.Contains(@"\nvidia\") || lp.Contains(@"\nvidiaapp\")) return false;
                RECT r;
                if (!GetWindowRect(p.MainWindowHandle, out r)) return false;
                int w = r.Right - r.Left;
                int h = r.Bottom - r.Top;
                if (w <= 0 || h <= 0) return false;
                foreach (Forms.Screen screen in Forms.Screen.AllScreens)
                {
                    if (w >= screen.Bounds.Width * 0.94 && h >= screen.Bounds.Height * 0.94)
                    {
                        if (r.Left <= screen.Bounds.Left + 8 && r.Top <= screen.Bounds.Top + 8) return true;
                    }
                }
            }
            catch { }
            return false;
        }
    }

    public sealed class GameMetricsService : IDisposable
    {
        public const int HistoryPoints = 90;

        private readonly object _sync = new object();
        private Thread _watchThread;
        private volatile bool _running;
        private volatile bool _disposed;
        private volatile GameSessionInfo _activeGame;
        private volatile bool _manualPreview;
        private string _gateway = "—";

        private readonly List<double> _fpsHistory = new List<double>();
        private readonly List<double> _pingHistory = new List<double>();
        private readonly Dictionary<string, Queue<long>> _frameTimes = new Dictionary<string, Queue<long>>();
        private string[] _pmHeader;
        private int _pmSwapChainIndex = -1;
        private int _pmPidIndex = -1;

        private double _fpsSum;
        private double _fpsMin = double.PositiveInfinity;
        private double _fpsMax;
        private long _fpsCount;
        private double _pingSum;
        private double _pingMin = double.PositiveInfinity;
        private double _pingMax;
        private long _pingCount;

        private Process _presentMon;
        private string _presentMonSession;
        private DateTime _presentMonStarted = DateTime.MinValue;
        private DateTime _lastPresentRow = DateTime.MinValue;
        private int _presentMonRestartCount;
        private DateTime _lastPingAt = DateTime.MinValue;
        private DateTime _lastHistoryAt = DateTime.MinValue;

        private double _latestFps = double.NaN;
        private double _latestPingMs = double.NaN;
        private volatile string _pingTarget = "";
        private volatile string _presentMonStatus = "";

        public event Action<GameSessionInfo> GameStarted;
        public event Action<GameSessionInfo, GameSessionSummary> GameExited;

        public GameSessionInfo ActiveGame { get { return _activeGame; } }
        public bool ManualPreview { get { return _manualPreview; } }
        public double LatestFps { get { return _latestFps; } }
        public double LatestPingMs { get { return _latestPingMs; } }
        public string PingTarget { get { return _pingTarget; } }
        public string PresentMonStatus { get { return _presentMonStatus; } }

        public void Start()
        {
            if (_watchThread != null) return;
            _running = true;
            _watchThread = new Thread(WatchLoop);
            _watchThread.IsBackground = true;
            _watchThread.Name = "RedlineGameWatch";
            _watchThread.Start();
        }

        public void Stop()
        {
            _running = false;
            Thread t = _watchThread;
            if (t != null && t.IsAlive) t.Join(1500);
            _watchThread = null;
            StopPresentMon();
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Stop();
        }

        public void SetGateway(string gateway)
        {
            if (!string.IsNullOrEmpty(gateway) && gateway != "—") _gateway = gateway;
        }

        public void SetManualPreview(bool on)
        {
            _manualPreview = on;
            if (!on && _activeGame == null) _latestFps = double.NaN;
        }

        public void GetHistorySnapshots(out double[] fps, out double[] ping)
        {
            lock (_sync)
            {
                fps = _fpsHistory.ToArray();
                ping = _pingHistory.ToArray();
            }
        }

        public GameSessionSummary BuildCurrentSummary()
        {
            GameSessionSummary s = new GameSessionSummary();
            GameSessionInfo g = _activeGame;
            if (g == null) return s;
            s.Name = g.Name;
            s.Pid = g.Pid;
            s.DurationSeconds = (DateTime.UtcNow - g.StartedAt).TotalSeconds;
            lock (_sync)
            {
                if (_fpsCount > 0) { s.AvgFps = _fpsSum / _fpsCount; s.MinFps = _fpsMin; s.MaxFps = _fpsMax; }
                if (_pingCount > 0) { s.AvgPing = _pingSum / _pingCount; s.MinPing = _pingMin; s.MaxPing = _pingMax; }
            }
            return s;
        }

        private void WatchLoop()
        {
            while (_running)
            {
                DateTime now = DateTime.UtcNow;
                try
                {
                    GameSessionInfo detected = GameFinder.Detect(_activeGame);
                    bool changed = (detected == null) != (_activeGame == null);
                    if (!changed && detected != null && _activeGame != null && detected.Pid != _activeGame.Pid) changed = true;
                    if (changed)
                    {
                        if (_activeGame != null)
                        {
                            GameSessionSummary summary = BuildCurrentSummary();
                            StopPresentMon();
                            GameSessionInfo exited = _activeGame;
                            _activeGame = null;
                            Action<GameSessionInfo, GameSessionSummary> exitedHandler = GameExited;
                            if (exitedHandler != null) exitedHandler(exited, summary);
                        }
                        _activeGame = detected;
                        if (detected != null)
                        {
                            BeginSession(detected);
                            StartPresentMon(detected);
                            Action<GameSessionInfo> startedHandler = GameStarted;
                            if (startedHandler != null) startedHandler(detected);
                        }
                    }

                    if (_activeGame != null || _manualPreview)
                    {
                        if (now - _lastPingAt >= TimeSpan.FromSeconds(2.0)) PingOnce();
                        if (_activeGame != null) MaybeRestartPresentMon(now);
                        if (now - _lastHistoryAt >= TimeSpan.FromSeconds(1.0)) SampleHistory(now);
                    }
                }
                catch { }
                Thread.Sleep(1000);
            }
            try
            {
                if (_activeGame != null)
                {
                    GameSessionSummary summary = BuildCurrentSummary();
                    GameSessionInfo exited = _activeGame;
                    StopPresentMon();
                    Action<GameSessionInfo, GameSessionSummary> h = GameExited;
                    if (h != null) h(exited, summary);
                }
            }
            catch { }
        }

        private void BeginSession(GameSessionInfo game)
        {
            lock (_sync)
            {
                _fpsHistory.Clear();
                _pingHistory.Clear();
                _frameTimes.Clear();
                _pmHeader = null;
                _pmSwapChainIndex = -1;
                _pmPidIndex = -1;
                _fpsSum = 0;
                _fpsMin = double.PositiveInfinity;
                _fpsMax = 0;
                _fpsCount = 0;
                _pingSum = 0;
                _pingMin = double.PositiveInfinity;
                _pingMax = 0;
                _pingCount = 0;
            }
            _latestFps = double.NaN;
            _latestPingMs = double.NaN;
            _pingTarget = "";
            _lastPingAt = DateTime.MinValue;
            _lastHistoryAt = DateTime.MinValue;
            _presentMonRestartCount = 0;
            _presentMonStarted = DateTime.MinValue;
            _lastPresentRow = DateTime.MinValue;
            if (game.StartedAt == DateTime.MinValue) game.StartedAt = DateTime.UtcNow;
        }

        private void SampleHistory(DateTime now)
        {
            _lastHistoryAt = now;
            double fps = ComputeCurrentFps(now);
            _latestFps = fps;
            if (!double.IsNaN(fps))
            {
                lock (_sync)
                {
                    _fpsHistory.Add(fps);
                    if (_fpsHistory.Count > HistoryPoints) _fpsHistory.RemoveAt(0);
                    _fpsSum += fps;
                    _fpsCount++;
                    if (fps < _fpsMin) _fpsMin = fps;
                    if (fps > _fpsMax) _fpsMax = fps;
                }
            }
            else
            {
                lock (_sync)
                {
                    _fpsHistory.Add(double.NaN);
                    if (_fpsHistory.Count > HistoryPoints) _fpsHistory.RemoveAt(0);
                }
            }
        }

        private double ComputeCurrentFps(DateTime now)
        {
            long threshold = now.Ticks - TimeSpan.TicksPerSecond;
            int best = 0;
            lock (_sync)
            {
                foreach (KeyValuePair<string, Queue<long>> kv in _frameTimes)
                {
                    Queue<long> q = kv.Value;
                    while (q.Count > 0 && q.Peek() < threshold) q.Dequeue();
                    if (q.Count > best) best = q.Count;
                }
            }
            return best > 0 ? (double)best : double.NaN;
        }

        private void PingOnce()
        {
            _lastPingAt = DateTime.UtcNow;
            string target = "1.1.1.1";
            double ms = PingHost(target, 1100);
            string used = target;
            if (double.IsNaN(ms) && _gateway != "—" && _gateway != target)
            {
                target = _gateway;
                ms = PingHost(target, 1100);
                used = target;
            }
            _latestPingMs = ms;
            _pingTarget = used;
            lock (_sync)
            {
                _pingHistory.Add(ms);
                if (_pingHistory.Count > HistoryPoints) _pingHistory.RemoveAt(0);
                if (!double.IsNaN(ms))
                {
                    _pingSum += ms;
                    _pingCount++;
                    if (ms < _pingMin) _pingMin = ms;
                    if (ms > _pingMax) _pingMax = ms;
                }
            }
        }

        private static double PingHost(string host, int timeoutMs)
        {
            if (string.IsNullOrEmpty(host) || host == "—") return double.NaN;
            try
            {
                using (Ping ping = new Ping())
                {
                    PingReply reply = ping.Send(host, timeoutMs);
                    if (reply != null && reply.Status == IPStatus.Success) return reply.RoundtripTime;
                }
            }
            catch { }
            return double.NaN;
        }

        private void StartPresentMon(GameSessionInfo game)
        {
            StopPresentMon();
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PresentMon.exe");
            if (!File.Exists(path))
            {
                _presentMonStatus = "PresentMon не найден";
                return;
            }
            try
            {
                string sessionName = PresentMonSessions.SessionName;
                string args = "--process_name " + Quote(ExeName(game.ProcessName))
                    + " --output_stdout --no_console_stats --exclude_dropped --terminate_on_proc_exit"
                    + " --session_name " + sessionName + " --stop_existing_session";
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = path;
                psi.Arguments = args;
                psi.WorkingDirectory = Path.GetDirectoryName(path);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = Encoding.UTF8;
                psi.StandardErrorEncoding = Encoding.UTF8;
                Process p = new Process();
                p.StartInfo = psi;
                p.OutputDataReceived += OnPresentMonOutput;
                p.ErrorDataReceived += OnPresentMonError;
                if (!p.Start()) throw new InvalidOperationException("Не удалось запустить PresentMon");
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();
                _presentMon = p;
                _presentMonSession = sessionName;
                _presentMonStarted = DateTime.UtcNow;
                _lastPresentRow = DateTime.MinValue;
                _presentMonRestartCount = 0;
                _presentMonStatus = "Идёт запуск PresentMon…";
            }
            catch (Exception ex)
            {
                _presentMonStatus = "Ошибка PresentMon";
                try { Program.LogError("PRESENTMON", ex); } catch { }
            }
        }

        private void MaybeRestartPresentMon(DateTime now)
        {
            if (_presentMon == null || _activeGame == null) return;
            if (_presentMonRestartCount > 0) return;
            if (_presentMonStarted == DateTime.MinValue) return;
            bool hasRows = _lastPresentRow != DateTime.MinValue;
            if (hasRows) return;
            if ((now - _presentMonStarted).TotalSeconds < 6) return;
            _presentMonRestartCount = 1;
            _presentMonStatus = "Повторный запуск…";
            GameSessionInfo g = _activeGame;
            StopPresentMon();
            PresentMonSessions.StopAll();
            StartPresentMonByProcessName(g);
        }

        private void StartPresentMonByProcessName(GameSessionInfo game)
        {
            StopPresentMon();
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PresentMon.exe");
            if (!File.Exists(path)) return;
            try
            {
                string processName = ExeName(game.ProcessName);
                string sessionName = PresentMonSessions.SessionName;
                string args = "--process_name " + Quote(processName)
                    + " --output_stdout --no_console_stats --exclude_dropped --terminate_on_proc_exit"
                    + " --session_name " + sessionName + " --stop_existing_session";
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = path;
                psi.Arguments = args;
                psi.WorkingDirectory = Path.GetDirectoryName(path);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = Encoding.UTF8;
                psi.StandardErrorEncoding = Encoding.UTF8;
                Process p = new Process();
                p.StartInfo = psi;
                p.OutputDataReceived += OnPresentMonOutput;
                p.ErrorDataReceived += OnPresentMonError;
                if (!p.Start()) return;
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();
                _presentMon = p;
                _presentMonSession = sessionName;
                _presentMonStarted = DateTime.UtcNow;
                _lastPresentRow = DateTime.MinValue;
                _presentMonStatus = "Идёт запуск PresentMon…";
            }
            catch { }
        }

        private static string ExeName(string processName)
        {
            string name = Path.GetFileNameWithoutExtension(processName ?? "");
            if (string.IsNullOrEmpty(name)) name = processName ?? "";
            if (!name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) name += ".exe";
            return name;
        }

        private static string Quote(string value)
        {
            if (value.IndexOfAny(new char[] { ' ', '\t', '"' }) >= 0)
                return "\"" + value.Replace("\"", "\\\"") + "\"";
            return value;
        }

        private void StopPresentMon()
        {
            Process p = _presentMon;
            _presentMon = null;
            string sessionName = _presentMonSession;
            _presentMonSession = null;
            if (p != null)
            {
                try { if (!p.HasExited) p.Kill(); } catch { }
                try { if (!p.HasExited) p.WaitForExit(800); } catch { }
                try { p.Dispose(); } catch { }
            }
            if (!string.IsNullOrEmpty(sessionName)) PresentMonSessions.Stop(sessionName);
            lock (_sync)
            {
                _frameTimes.Clear();
                _pmHeader = null;
                _pmSwapChainIndex = -1;
                _pmPidIndex = -1;
            }
            _presentMonStatus = "";
        }

        private void OnPresentMonOutput(object sender, DataReceivedEventArgs e)
        {
            if (_disposed || e.Data == null) return;
            HandlePresentMonLine(e.Data);
        }

        private void OnPresentMonError(object sender, DataReceivedEventArgs e)
        {
            if (e.Data == null) return;
            string line = e.Data.Trim();
            if (line.Length == 0) return;
            if (line.IndexOf("access denied", StringComparison.OrdinalIgnoreCase) >= 0)
                _presentMonStatus = "Нужны права администратора";
            else if (line.IndexOf("1450", StringComparison.Ordinal) >= 0)
                _presentMonStatus = "ETW-сессия занята";
            else if (line.IndexOf("error", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     line.IndexOf("failed", StringComparison.OrdinalIgnoreCase) >= 0)
                _presentMonStatus = "Ошибка PresentMon";
        }

        private void HandlePresentMonLine(string line)
        {
            try
            {
                string trimmed = line.Trim();
                if (trimmed.Length == 0) return;
                if (_pmHeader == null)
                {
                    if (trimmed.StartsWith("Application", StringComparison.OrdinalIgnoreCase) ||
                        trimmed.IndexOf("ProcessID", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        _pmHeader = SplitCsv(trimmed);
                        for (int i = 0; i < _pmHeader.Length; i++)
                        {
                            string h = _pmHeader[i].Trim();
                            if (string.Equals(h, "SwapChainAddress", StringComparison.OrdinalIgnoreCase)) _pmSwapChainIndex = i;
                            if (string.Equals(h, "ProcessID", StringComparison.OrdinalIgnoreCase)) _pmPidIndex = i;
                        }
                    }
                    return;
                }
                string[] cols = SplitCsv(trimmed);
                if (cols.Length <= _pmSwapChainIndex && cols.Length <= _pmPidIndex) return;
                string key = "all";
                if (_pmSwapChainIndex >= 0 && cols.Length > _pmSwapChainIndex)
                    key = cols[_pmSwapChainIndex].Trim();
                if (string.IsNullOrEmpty(key)) key = "all";
                long nowTicks = DateTime.UtcNow.Ticks;
                lock (_sync)
                {
                    Queue<long> q;
                    if (!_frameTimes.TryGetValue(key, out q)) { q = new Queue<long>(); _frameTimes[key] = q; }
                    q.Enqueue(nowTicks);
                }
                _lastPresentRow = DateTime.UtcNow;
                _presentMonStatus = "Идёт сбор FPS";
            }
            catch { }
        }

        private static string[] SplitCsv(string line)
        {
            List<string> parts = new List<string>();
            bool inQuotes = false;
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; }
                    else inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    parts.Add(sb.ToString());
                    sb.Length = 0;
                }
                else sb.Append(c);
            }
            parts.Add(sb.ToString());
            return parts.ToArray();
        }
    }
}
