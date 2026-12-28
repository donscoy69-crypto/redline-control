using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;
using LibreHardwareMonitor.Hardware;

namespace RedlineControl
{
    public class DiskVolumeInfo
    {
        public string Letter = "";
        public string Label = "";
        public string FileSystem = "";
        public string Model = "";
        public string MediaType = "";
        public bool IsSystem;
        public long TotalBytes;
        public long FreeBytes;
        public double TotalGB;
        public double FreeGB;
        public double UsedGB;
        public double UsedPercent;
        public double TemperatureC = double.NaN;
        public double HealthPercent = double.NaN;
    }

    public class BoardTempInfo
    {
        public string Source = "";
        public string Name = "";
        public string DisplayName = "";
        public double Value;
    }

    public class FanInfo
    {
        public string Source = "";
        public string Name = "";
        public string DisplayName = "";
        public double Rpm = double.NaN;
        public double ControlPercent = double.NaN;
    }

    public class VoltageInfo
    {
        public string Source = "";
        public string Name = "";
        public double Value;
    }

    public class ProcessRow
    {
        public string Name = "";
        public string DisplayName = "";
        public int Pid;
        public double CpuPercent;
        public double MemoryMB;
    }

    public class NetworkAdapterInfo
    {
        public string Name = "";
        public string Description = "";
        public string Type = "";
        public string IPv4 = "";
        public string Mac = "";
        public string Gateway = "";
        public bool HasGateway;
        public double LinkGbps;
    }

    public class TelemetrySnapshot
    {
        public DateTime Time = DateTime.Now;

        // CPU
        public string CpuName = "";
        public int CpuCores;
        public int CpuThreads;
        public double CpuBaseMHz = 2893.0;
        public bool CpuTempAvailable;
        public double CpuTemp = double.NaN;
        public double CpuCoreAvg = double.NaN;
        public double CpuCoreMax = double.NaN;
        public double[] CoreTemps = new double[0];
        public double[] ThreadLoads = new double[0];
        public double CpuLoad;
        public double CpuClockMHz = double.NaN;
        public double CpuPowerW = double.NaN;
        public double CpuVoltageV = double.NaN;
        public double CpuFanRpm = double.NaN;
        public double CpuFanPercent = double.NaN;
        public string CpuFanLabel = "—";

        // GPU
        public bool GpuAvailable;
        public string GpuName = "";
        public string GpuVendor = "";
        public double GpuTemp = double.NaN;
        public double GpuHotspot = double.NaN;
        public double GpuLoad;
        public double GpuMemUsedMB = double.NaN;
        public double GpuMemTotalMB = double.NaN;
        public double GpuMemPercent = double.NaN;
        public double GpuFanPercent = double.NaN;
        public double GpuClockMHz = double.NaN;
        public double GpuMemClockMHz = double.NaN;
        public double GpuVoltageV = double.NaN;
        public double GpuPowerW = double.NaN;

        // RAM / commit
        public double RamTotalGB = double.NaN;
        public double RamUsedGB = double.NaN;
        public double RamFreeGB = double.NaN;
        public double RamPercent = double.NaN;
        public double CommitUsedGB = double.NaN;
        public double CommitTotalGB = double.NaN;
        public double CommitPercent = double.NaN;

        // Disks
        public double DiskReadBytesSec;
        public double DiskWriteBytesSec;
        public double DiskActivePercent;
        public List<DiskVolumeInfo> Disks = new List<DiskVolumeInfo>();

        // Network
        public string NetName = "";
        public string NetDescription = "";
        public string NetType = "";
        public string NetIPv4 = "—";
        public string NetMac = "—";
        public string NetGateway = "—";
        public string NetDns = "—";
        public double NetLinkGbps;
        public double NetDownBytesSec;
        public double NetUpBytesSec;
        public long NetTotalReceived;
        public long NetTotalSent;
        public List<NetworkAdapterInfo> NetworkAdapters = new List<NetworkAdapterInfo>();

        // System
        public string OsName = "";
        public string OsVersion = "";
        public string OsBuild = "";
        public string MachineName = "";
        public string UserName = "";
        public string BoardName = "";
        public string BiosVersion = "";
        public string GpuDriverVersion = "";
        public long UptimeSeconds;
        public int ProcessCount;
        public double AppMemoryMB;
        public bool IsElevated;
        public bool LhmReady;
        public string SensorSource = "—";
        public string SensorHint = "";

        public List<BoardTempInfo> BoardTemps = new List<BoardTempInfo>();
        public List<FanInfo> Fans = new List<FanInfo>();
        public List<VoltageInfo> Voltages = new List<VoltageInfo>();
        public List<ProcessRow> TopProcesses = new List<ProcessRow>();

        // History, 90 samples, oldest first
        public double[] HistCpuLoad = new double[0];
        public double[] HistGpuLoad = new double[0];
        public double[] HistRam = new double[0];
        public double[] HistCpuTemp = new double[0];
        public double[] HistGpuTemp = new double[0];
        public double[] HistCpuPower = new double[0];
        public double[] HistDiskRead = new double[0];
        public double[] HistDiskWrite = new double[0];
        public double[] HistNetDown = new double[0];
        public double[] HistNetUp = new double[0];

        // Session peaks
        public double PeakCpuTemp = double.NaN;
        public double PeakGpuTemp = double.NaN;
        public double PeakCpuLoad;
    }

    public class TelemetryService : IDisposable
    {
        public const int HistoryPoints = 90;

        private readonly object _sync = new object();
        private Thread _worker;
        private volatile bool _stopping;
        private readonly AutoResetEvent _wake = new AutoResetEvent(false);
        private readonly List<double> _histCpuLoad = new List<double>();
        private readonly List<double> _histGpuLoad = new List<double>();
        private readonly List<double> _histRam = new List<double>();
        private readonly List<double> _histCpuTemp = new List<double>();
        private readonly List<double> _histGpuTemp = new List<double>();
        private readonly List<double> _histCpuPower = new List<double>();
        private readonly List<double> _histDiskRead = new List<double>();
        private readonly List<double> _histDiskWrite = new List<double>();
        private readonly List<double> _histNetDown = new List<double>();
        private readonly List<double> _histNetUp = new List<double>();
        private Computer _computer;
        private bool _lhmReady;
        private string _lhmError = "";
        private int _tick;
        private string _cpuName = "";
        private int _cpuCores;
        private int _cpuThreads;
        private double _cpuBaseMHz = 2893.0;
        private string _boardName = "";
        private string _osName = "Windows";
        private string _osVersion = "";
        private string _osBuild = "";
        private string _biosVersion = "";
        private string _gpuDriverVersion = "";
        private readonly string _machineName = Environment.MachineName;
        private readonly string _userName = Environment.UserName;
        private readonly bool _isElevated = new System.Security.Principal.WindowsPrincipal(System.Security.Principal.WindowsIdentity.GetCurrent()).IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
        private string _lastNetId = "";
        private long _lastRx;
        private long _lastTx;
        private DateTime _lastNetTime;
        private Dictionary<int, long> _lastProcCpu = new Dictionary<int, long>();
        private DateTime _lastProcTime;
        private int _lastProcessCount;
        private List<ProcessRow> _topProcesses = new List<ProcessRow>();
        private PerformanceCounter _diskReadCounter;
        private PerformanceCounter _diskWriteCounter;
        private PerformanceCounter _diskTimeCounter;
        private bool _diskCountersReady;
        private double _peakCpuTemp = double.NaN;
        private double _peakGpuTemp = double.NaN;
        private double _peakCpuLoad;
        private volatile int _intervalMs = 1000;

        public event Action<TelemetrySnapshot> SnapshotUpdated;

        public bool IsElevated { get { return _isElevated; } }

        public void Start()
        {
            if (_worker != null) return;
            _stopping = false;
            _worker = new Thread(WorkerLoop);
            _worker.IsBackground = true;
            _worker.Name = "RedlineTelemetry";
            _worker.Priority = ThreadPriority.BelowNormal;
            _worker.Start();
        }

        public void Stop()
        {
            _stopping = true;
            _wake.Set();
            Thread t = _worker;
            if (t != null && t.IsAlive) t.Join(2500);
            _worker = null;
        }

        public void Dispose()
        {
            Stop();
            try
            {
                if (_computer != null) _computer.Close();
            }
            catch { }
            if (_diskReadCounter != null) _diskReadCounter.Dispose();
            if (_diskWriteCounter != null) _diskWriteCounter.Dispose();
            if (_diskTimeCounter != null) _diskTimeCounter.Dispose();
            _wake.Close();
        }

        private void WorkerLoop()
        {
            Initialize();
            while (!_stopping)
            {
                Stopwatch sw = Stopwatch.StartNew();
                TelemetrySnapshot snapshot = null;
                try
                {
                    snapshot = Collect();
                }
                catch (Exception ex)
                {
                    _lhmError = ex.GetBaseException().Message;
                    try { snapshot = CollectNativeFallback(); } catch { }
                }
                if (snapshot != null && !_stopping)
                {
                    Action<TelemetrySnapshot> handler = SnapshotUpdated;
                    if (handler != null)
                    {
                        try { handler(snapshot); } catch { }
                    }
                }
                _tick++;
                int sleep = _intervalMs - (int)sw.ElapsedMilliseconds;
                if (sleep < 120) sleep = 120;
                _wake.WaitOne(sleep);
            }
            try
            {
                if (_computer != null) _computer.Close();
            }
            catch { }
        }

        private void Initialize()
        {
            ReadStaticInfo();
            try
            {
                _computer = new Computer();
                _computer.IsCpuEnabled = true;
                _computer.IsGpuEnabled = true;
                _computer.IsMotherboardEnabled = true;
                _computer.IsMemoryEnabled = true;
                _computer.IsStorageEnabled = true;
                _computer.IsNetworkEnabled = false;
                _computer.IsControllerEnabled = false;
                _computer.IsPsuEnabled = false;
                _computer.Open();
                _lhmReady = true;
            }
            catch (Exception ex)
            {
                _lhmReady = false;
                _lhmError = ex.GetBaseException().Message;
            }
            try
            {
                _diskReadCounter = new PerformanceCounter("PhysicalDisk", "Disk Read Bytes/sec", "_Total", true);
                _diskWriteCounter = new PerformanceCounter("PhysicalDisk", "Disk Write Bytes/sec", "_Total", true);
                _diskTimeCounter = new PerformanceCounter("PhysicalDisk", "% Disk Time", "_Total", true);
                _diskReadCounter.NextValue();
                _diskWriteCounter.NextValue();
                _diskTimeCounter.NextValue();
                _diskCountersReady = true;
            }
            catch
            {
                _diskCountersReady = false;
            }
        }

        private void ReadStaticInfo()
        {
            try
            {
                using (RegistryKey k = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0"))
                {
                    if (k != null)
                    {
                        object name = k.GetValue("ProcessorNameString");
                        if (name != null) _cpuName = name.ToString().Trim();
                        object mhz = k.GetValue("~MHz");
                        if (mhz != null) _cpuBaseMHz = Convert.ToDouble(mhz, CultureInfo.InvariantCulture);
                    }
                }
            }
            catch { }
            if (string.IsNullOrEmpty(_cpuName)) _cpuName = "Процессор";
            try
            {
                using (RegistryKey k = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\BIOS"))
                {
                    if (k != null)
                    {
                        object v = k.GetValue("BIOSVersion");
                        if (v != null) _biosVersion = v.ToString();
                    }
                }
            }
            catch { }
            try
            {
                using (RegistryKey k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    if (k != null)
                    {
                        object product = k.GetValue("ProductName");
                        object display = k.GetValue("DisplayVersion");
                        object build = k.GetValue("CurrentBuild");
                        object ubr = k.GetValue("UBR");
                        if (product != null) _osName = product.ToString();
                        if (display != null) _osVersion = display.ToString();
                        if (build != null) _osBuild = build.ToString();
                        if (ubr != null) _osBuild += "." + ubr.ToString();
                    }
                }
            }
            catch { }
            try
            {
                _gpuDriverVersion = GetGpuDriverVersion();
            }
            catch { }
            _cpuCores = 0;
            _cpuThreads = 0;
        }

        private static string GetGpuDriverVersion()
        {
            try
            {
                using (RegistryKey root = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}"))
                {
                    if (root == null) return "";
                    foreach (string keyName in root.GetSubKeyNames())
                    {
                        if (!Regex.IsMatch(keyName, @"^\d{4}$")) continue;
                        using (RegistryKey k = root.OpenSubKey(keyName))
                        {
                            if (k == null) continue;
                            object desc = k.GetValue("DriverDesc");
                            if (desc != null && desc.ToString().IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                object ver = k.GetValue("DriverVersion");
                                return ver == null ? "" : ver.ToString();
                            }
                        }
                    }
                }
            }
            catch { }
            return "";
        }

        private TelemetrySnapshot Collect()
        {
            TelemetrySnapshot s = new TelemetrySnapshot();
            s.Time = DateTime.Now;
            s.CpuName = _cpuName;
            s.CpuBaseMHz = _cpuBaseMHz;
            s.OsName = _osName;
            s.OsVersion = _osVersion;
            s.OsBuild = _osBuild;
            s.MachineName = _machineName;
            s.UserName = _userName;
            s.BiosVersion = _biosVersion;
            s.GpuDriverVersion = _gpuDriverVersion;
            s.IsElevated = _isElevated;
            s.LhmReady = _lhmReady;
            s.UptimeSeconds = (long)(GetTickCount64() / 1000UL);
            try
            {
                using (Process me = Process.GetCurrentProcess())
                {
                    s.AppMemoryMB = me.WorkingSet64 / 1048576.0;
                }
            }
            catch { }

            List<StorageReading> storage = new List<StorageReading>();
            bool memoryFromLhm = false;
            double memUsedGB = double.NaN, memAvailGB = double.NaN, memLoad = double.NaN;
            double virtUsedGB = double.NaN, virtAvailGB = double.NaN, virtLoad = double.NaN;
            bool gotCpu = false;

            if (_lhmReady && _computer != null)
            {
                try
                {
                    foreach (IHardware hw in _computer.Hardware)
                    {
                        try { hw.Update(); } catch { }
                        if (hw.HardwareType == HardwareType.Cpu)
                        {
                            gotCpu = true;
                            ReadCpu(hw, s);
                        }
                        else if (hw.HardwareType == HardwareType.Motherboard)
                        {
                            ReadBoard(hw, s);
                        }
                        else if (hw.HardwareType == HardwareType.Memory)
                        {
                            ReadMemory(hw, ref memUsedGB, ref memAvailGB, ref memLoad, ref virtUsedGB, ref virtAvailGB, ref virtLoad, ref memoryFromLhm);
                        }
                        else if (hw.HardwareType == HardwareType.GpuNvidia || hw.HardwareType == HardwareType.GpuAmd || hw.HardwareType == HardwareType.GpuIntel)
                        {
                            if (!s.GpuAvailable || (s.GpuVendor == "Intel" && hw.HardwareType != HardwareType.GpuIntel))
                                ReadGpu(hw, s);
                        }
                        else if (hw.HardwareType == HardwareType.Storage)
                        {
                            ReadStorage(hw, storage);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _lhmError = ex.GetBaseException().Message;
                }
            }

            if (!gotCpu || s.CpuThreads == 0)
            {
                // Fallback: CPU is unavailable, but the rest of the dashboard still works.
                s.CpuCores = Math.Max(1, Environment.ProcessorCount / 2);
                s.CpuThreads = Environment.ProcessorCount;
            }
            if (s.CpuTempAvailable)
            {
                if (double.IsNaN(_peakCpuTemp) || s.CpuTemp > _peakCpuTemp) _peakCpuTemp = s.CpuTemp;
            }
            if (!double.IsNaN(s.GpuTemp))
            {
                if (double.IsNaN(_peakGpuTemp) || s.GpuTemp > _peakGpuTemp) _peakGpuTemp = s.GpuTemp;
            }
            if (s.CpuLoad > _peakCpuLoad) _peakCpuLoad = s.CpuLoad;
            s.PeakCpuTemp = _peakCpuTemp;
            s.PeakGpuTemp = _peakGpuTemp;
            s.PeakCpuLoad = _peakCpuLoad;

            if (memoryFromLhm && !double.IsNaN(memUsedGB) && !double.IsNaN(memAvailGB))
            {
                s.RamUsedGB = memUsedGB;
                s.RamFreeGB = memAvailGB;
                s.RamTotalGB = memUsedGB + memAvailGB;
                s.RamPercent = !double.IsNaN(memLoad) ? memLoad : (s.RamTotalGB > 0 ? s.RamUsedGB / s.RamTotalGB * 100.0 : 0);
                if (!double.IsNaN(virtUsedGB) && !double.IsNaN(virtAvailGB))
                {
                    s.CommitUsedGB = virtUsedGB;
                    s.CommitTotalGB = virtUsedGB + virtAvailGB;
                    s.CommitPercent = !double.IsNaN(virtLoad) ? virtLoad : s.CommitUsedGB / s.CommitTotalGB * 100.0;
                }
            }
            else
            {
                MEMORYSTATUSEX m = new MEMORYSTATUSEX();
                if (GlobalMemoryStatusEx(m))
                {
                    s.RamTotalGB = m.ullTotalPhys / 1073741824.0;
                    s.RamFreeGB = m.ullAvailPhys / 1073741824.0;
                    s.RamUsedGB = (m.ullTotalPhys - m.ullAvailPhys) / 1073741824.0;
                    s.RamPercent = s.RamTotalGB > 0 ? s.RamUsedGB / s.RamTotalGB * 100.0 : 0;
                    s.CommitTotalGB = m.ullTotalPageFile / 1073741824.0;
                    s.CommitUsedGB = (m.ullTotalPageFile - m.ullAvailPageFile) / 1073741824.0;
                    s.CommitPercent = s.CommitTotalGB > 0 ? s.CommitUsedGB / s.CommitTotalGB * 100.0 : 0;
                }
            }

            PopulateDisks(s, storage);
            ReadDiskPerformance(s);
            ReadNetwork(s, s.Time);
            SampleProcesses(s, s.Time);

            // Energy source labels. Fan labels use the physical header names reported by Super I/O.
            if (!string.IsNullOrEmpty(_boardName)) s.BoardName = _boardName;
            s.CpuCores = _cpuCores > 0 ? _cpuCores : s.CpuCores;
            s.CpuThreads = _cpuThreads > 0 ? _cpuThreads : s.CpuThreads;
            s.SensorSource = _lhmReady ? "LibreHardwareMonitor 0.9.6 · PawnIO 2.2.0" : "Системные счётчики Windows";
            if (!_lhmReady)
                s.SensorHint = "Датчики оборудования недоступны. Запустите REDLINE от имени администратора. " + _lhmError;
            else if (!s.CpuTempAvailable)
                s.SensorHint = "Температура CPU недоступна. Проверьте, что служба PawnIO установлена и работает.";
            else
                s.SensorHint = "";

            PushHistory(_histCpuLoad, s.CpuLoad);
            PushHistory(_histGpuLoad, s.GpuLoad);
            PushHistory(_histRam, s.RamPercent);
            PushHistory(_histCpuTemp, s.CpuTemp);
            PushHistory(_histGpuTemp, s.GpuTemp);
            PushHistory(_histCpuPower, s.CpuPowerW);
            PushHistory(_histDiskRead, s.DiskReadBytesSec);
            PushHistory(_histDiskWrite, s.DiskWriteBytesSec);
            PushHistory(_histNetDown, s.NetDownBytesSec);
            PushHistory(_histNetUp, s.NetUpBytesSec);
            s.HistCpuLoad = _histCpuLoad.ToArray();
            s.HistGpuLoad = _histGpuLoad.ToArray();
            s.HistRam = _histRam.ToArray();
            s.HistCpuTemp = _histCpuTemp.ToArray();
            s.HistGpuTemp = _histGpuTemp.ToArray();
            s.HistCpuPower = _histCpuPower.ToArray();
            s.HistDiskRead = _histDiskRead.ToArray();
            s.HistDiskWrite = _histDiskWrite.ToArray();
            s.HistNetDown = _histNetDown.ToArray();
            s.HistNetUp = _histNetUp.ToArray();
            return s;
        }

        private void ReadCpu(IHardware hw, TelemetrySnapshot s)
        {
            string name = hw.Name;
            if (!string.IsNullOrEmpty(name)) s.CpuName = name;
            Dictionary<int, double> threadLoads = new Dictionary<int, double>();
            Dictionary<int, double> coreTemps = new Dictionary<int, double>();
            Dictionary<int, double> coreClocks = new Dictionary<int, double>();
            double cpuLoad = double.NaN;
            double package = double.NaN, coreAvg = double.NaN, coreMax = double.NaN;
            double power = double.NaN, voltage = double.NaN;
            double clockSum = 0; int clockCount = 0;

            foreach (ISensor sensor in hw.Sensors)
            {
                if (!sensor.Value.HasValue) continue;
                double v = sensor.Value.Value;
                string n = sensor.Name;
                if (sensor.SensorType == SensorType.Load)
                {
                    Match tm = Regex.Match(n, @"^CPU Core #(\d+) Thread #(\d+)$");
                    if (tm.Success)
                    {
                        int core = int.Parse(tm.Groups[1].Value, CultureInfo.InvariantCulture);
                        int thread = int.Parse(tm.Groups[2].Value, CultureInfo.InvariantCulture);
                        threadLoads[(core - 1) * 4 + (thread - 1)] = v;
                    }
                    else if (n == "CPU Total") cpuLoad = v;
                }
                else if (sensor.SensorType == SensorType.Temperature)
                {
                    if (n == "CPU Package" || n == "CPU (Tctl/Tdie)" || n == "Tctl/Tdie") package = v;
                    else if (n == "Core Average" || n == "CPU Core Average") coreAvg = v;
                    else if (n == "Core Max") coreMax = v;
                    else
                    {
                        Match cm = Regex.Match(n, @"^CPU Core #(\d+)$");
                        if (cm.Success) coreTemps[int.Parse(cm.Groups[1].Value, CultureInfo.InvariantCulture) - 1] = v;
                    }
                }
                else if (sensor.SensorType == SensorType.Clock)
                {
                    Match km = Regex.Match(n, @"^CPU Core #(\d+)$");
                    if (km.Success)
                    {
                        int idx = int.Parse(km.Groups[1].Value, CultureInfo.InvariantCulture) - 1;
                        coreClocks[idx] = v;
                        clockSum += v; clockCount++;
                    }
                }
                else if (sensor.SensorType == SensorType.Power)
                {
                    if (n == "CPU Package" || n == "CPU Cores" && double.IsNaN(power)) power = v;
                }
                else if (sensor.SensorType == SensorType.Voltage)
                {
                    if (n == "CPU Core") voltage = v;
                }
            }
            if (double.IsNaN(cpuLoad))
            {
                double sum = 0; int cnt = 0;
                foreach (double v in threadLoads.Values) { sum += v; cnt++; }
                cpuLoad = cnt > 0 ? sum / cnt : 0;
            }
            if (double.IsNaN(package)) package = !double.IsNaN(coreMax) ? coreMax : (!double.IsNaN(coreAvg) ? coreAvg : double.NaN);
            if (double.IsNaN(coreMax) && coreTemps.Count > 0) coreMax = coreTemps.Values.Max();
            if (double.IsNaN(coreAvg) && coreTemps.Count > 0) coreAvg = coreTemps.Values.Average();

            s.CpuLoad = Clamp(cpuLoad, 0, 100);
            s.CpuCoreAvg = coreAvg;
            s.CpuCoreMax = coreMax;
            s.CpuTemp = package;
            s.CpuTempAvailable = !double.IsNaN(package) && package > 0;
            s.CpuPowerW = power > 0.01 ? power : (double.IsNaN(power) ? double.NaN : power);
            s.CpuVoltageV = voltage;
            s.CpuClockMHz = clockCount > 0 ? clockSum / clockCount : double.NaN;
            List<int> tKeys = threadLoads.Keys.ToList();
            tKeys.Sort();
            double[] loads = new double[tKeys.Count];
            for (int i = 0; i < tKeys.Count; i++) loads[i] = Clamp(threadLoads[tKeys[i]], 0, 100);
            s.ThreadLoads = loads;
            List<int> cKeys = coreTemps.Keys.ToList();
            cKeys.Sort();
            if (cKeys.Count > 0)
            {
                int max = cKeys[cKeys.Count - 1];
                double[] temps = new double[max + 1];
                for (int i = 0; i < temps.Length; i++) temps[i] = double.NaN;
                foreach (int k in cKeys) if (k >= 0 && k < temps.Length) temps[k] = coreTemps[k];
                s.CoreTemps = temps;
            }
            if (_cpuCores == 0 && cKeys.Count > 0) _cpuCores = cKeys[cKeys.Count - 1] + 1;
            if (_cpuThreads == 0 && tKeys.Count > 0) _cpuThreads = tKeys.Count;
            s.CpuCores = _cpuCores > 0 ? _cpuCores : 0;
            s.CpuThreads = _cpuThreads > 0 ? _cpuThreads : 0;
        }

        private void ReadBoard(IHardware hw, TelemetrySnapshot s)
        {
            if (!string.IsNullOrEmpty(hw.Name)) _boardName = hw.Name;
            s.BoardName = hw.Name;
            foreach (IHardware sub in hw.SubHardware)
            {
                try { sub.Update(); } catch { }
                if (sub.HardwareType != HardwareType.SuperIO) continue;
                Dictionary<int, double> fanRpm = new Dictionary<int, double>();
                Dictionary<int, double> fanControl = new Dictionary<int, double>();
                Dictionary<int, string> fanNames = new Dictionary<int, string>();
                List<FanInfo> fans = new List<FanInfo>();
                foreach (ISensor sensor in sub.Sensors)
                {
                    if (!sensor.Value.HasValue) continue;
                    double v = sensor.Value.Value;
                    string n = sensor.Name;
                    if (sensor.SensorType == SensorType.Fan)
                    {
                        int idx = ParseTrailingIndex(n);
                        fanRpm[idx] = v;
                        fanNames[idx] = n;
                    }
                    else if (sensor.SensorType == SensorType.Control)
                    {
                        int idx = ParseTrailingIndex(n);
                        fanControl[idx] = v;
                    }
                    else if (sensor.SensorType == SensorType.Temperature)
                    {
                        // Unconnected Super I/O inputs on this class of boards often report
                        // values right below 100 C or above. Ignore physically implausible ones.
                        if (v > 0 && v < 100)
                        {
                            BoardTempInfo bt = new BoardTempInfo();
                            bt.Source = sub.Name;
                            bt.Name = n;
                            bt.Value = v;
                            if (n == "CPU Core") bt.DisplayName = "CPU (Super I/O)";
                            else
                            {
                                int idx = ParseTrailingIndex(n);
                                bt.DisplayName = idx > 0 ? "Плата · датчик " + idx.ToString(CultureInfo.InvariantCulture) : n;
                            }
                            s.BoardTemps.Add(bt);
                        }
                    }
                    else if (sensor.SensorType == SensorType.Voltage)
                    {
                        if (n.StartsWith("+", StringComparison.Ordinal) || n == "CMOS Battery" || n == "CPU Termination" || n == "AVCC")
                        {
                            VoltageInfo vi = new VoltageInfo();
                            vi.Source = sub.Name;
                            vi.Name = n;
                            vi.Value = v;
                            s.Voltages.Add(vi);
                        }
                    }
                }
                List<int> keys = fanRpm.Keys.ToList();
                keys.Sort();
                foreach (int idx in keys)
                {
                    FanInfo fi = new FanInfo();
                    fi.Source = sub.Name;
                    fi.Name = idx > 0 ? "Fan #" + idx.ToString(CultureInfo.InvariantCulture) : (fanNames.ContainsKey(idx) ? fanNames[idx] : "Fan");
                    fi.Rpm = fanRpm[idx];
                    if (fanControl.ContainsKey(idx)) fi.ControlPercent = fanControl[idx];
                    fi.DisplayName = "Вентилятор №" + (idx > 0 ? idx.ToString(CultureInfo.InvariantCulture) : fi.Name);
                    s.Fans.Add(fi);
                }
                FanInfo best = null;
                foreach (FanInfo fi in s.Fans)
                {
                    if (fi.Rpm > 0 && (best == null || fi.Rpm > best.Rpm)) best = fi;
                }
                if (best != null)
                {
                    s.CpuFanRpm = best.Rpm;
                    s.CpuFanPercent = best.ControlPercent;
                    s.CpuFanLabel = best.DisplayName;
                }
            }
        }

        private static int ParseTrailingIndex(string name)
        {
            Match m = Regex.Match(name ?? "", @"#\s*(\d+)\s*$");
            if (m.Success)
            {
                int v;
                if (int.TryParse(m.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out v)) return v;
            }
            return 0;
        }

        private static void ReadMemory(IHardware hw, ref double used, ref double avail, ref double load, ref double virtUsed, ref double virtAvail, ref double virtLoad, ref bool fromLhm)
        {
            bool virtualMem = hw.Name.IndexOf("Virtual", StringComparison.OrdinalIgnoreCase) >= 0;
            foreach (ISensor sensor in hw.Sensors)
            {
                if (!sensor.Value.HasValue) continue;
                double v = sensor.Value.Value;
                if (sensor.SensorType == SensorType.Data)
                {
                    if (sensor.Name == "Memory Used")
                    {
                        if (virtualMem) virtUsed = v; else used = v;
                    }
                    else if (sensor.Name == "Memory Available")
                    {
                        if (virtualMem) virtAvail = v; else avail = v;
                    }
                }
                else if (sensor.SensorType == SensorType.Load && sensor.Name == "Memory")
                {
                    if (virtualMem) virtLoad = v; else load = v;
                }
            }
            if (!virtualMem && !double.IsNaN(used) && !double.IsNaN(avail)) fromLhm = true;
        }

        private void ReadGpu(IHardware hw, TelemetrySnapshot s)
        {
            if (s.GpuAvailable && s.GpuVendor != "Intel") return;
            s.GpuAvailable = true;
            s.GpuName = hw.Name;
            if (hw.HardwareType == HardwareType.GpuNvidia) s.GpuVendor = "NVIDIA";
            else if (hw.HardwareType == HardwareType.GpuAmd) s.GpuVendor = "AMD";
            else s.GpuVendor = "Intel";
            double memUsed = double.NaN, memTotal = double.NaN, d3dUsed = double.NaN, memLoad = double.NaN;
            foreach (ISensor sensor in hw.Sensors)
            {
                if (!sensor.Value.HasValue) continue;
                double v = sensor.Value.Value;
                string n = sensor.Name;
                if (sensor.SensorType == SensorType.Temperature)
                {
                    if (n == "GPU Core" || n == "GPU Temperature" || n == "GPU VR SoC") s.GpuTemp = v;
                    else if (n == "GPU Hot Spot" || n == "GPU VR Hotspot") s.GpuHotspot = v;
                }
                else if (sensor.SensorType == SensorType.Load)
                {
                    if (n == "GPU Core") s.GpuLoad = v;
                    else if (n == "GPU Memory") memLoad = v;
                }
                else if (sensor.SensorType == SensorType.SmallData)
                {
                    if (n == "GPU Memory Used") memUsed = v;
                    else if (n == "GPU Memory Total") memTotal = v;
                    else if (n == "D3D Dedicated Memory Used") d3dUsed = v;
                }
                else if (sensor.SensorType == SensorType.Fan)
                {
                    if (n == "GPU Fan") s.GpuFanPercent = v;
                }
                else if (sensor.SensorType == SensorType.Clock)
                {
                    if (n == "GPU Core") s.GpuClockMHz = v;
                    else if (n == "GPU Memory") s.GpuMemClockMHz = v;
                }
                else if (sensor.SensorType == SensorType.Voltage)
                {
                    if (n == "GPU Core Voltage") s.GpuVoltageV = v;
                }
                else if (sensor.SensorType == SensorType.Power)
                {
                    if (n == "GPU Power" || n == "GPU Package") s.GpuPowerW = v;
                }
            }
            if (double.IsNaN(memUsed) && !double.IsNaN(d3dUsed)) memUsed = d3dUsed;
            s.GpuMemUsedMB = memUsed;
            s.GpuMemTotalMB = memTotal;
            if (!double.IsNaN(memUsed) && !double.IsNaN(memTotal) && memTotal > 0) s.GpuMemPercent = memUsed / memTotal * 100.0;
            else if (!double.IsNaN(memLoad)) s.GpuMemPercent = memLoad;
        }

        private class StorageReading
        {
            public string Name = "";
            public double TotalGB = double.NaN;
            public double FreeGB = double.NaN;
            public double UsedPercent = double.NaN;
            public double TempC = double.NaN;
            public double HealthPercent = double.NaN;
        }

        private static void ReadStorage(IHardware hw, List<StorageReading> list)
        {
            StorageReading r = new StorageReading();
            r.Name = (hw.Name ?? "").Trim();
            double plain = double.NaN, composite = double.NaN, health = double.NaN, usedPercent = double.NaN, life = double.NaN;
            foreach (ISensor sensor in hw.Sensors)
            {
                if (!sensor.Value.HasValue) continue;
                double v = sensor.Value.Value;
                string n = sensor.Name;
                if (sensor.SensorType == SensorType.Temperature)
                {
                    if (n == "Temperature") plain = v;
                    else if (n == "Composite Temperature") composite = v;
                }
                else if (sensor.SensorType == SensorType.Level)
                {
                    if (n == "Life") life = v;
                    else if (n == "Percentage Used") health = 100.0 - v;
                }
                else if (sensor.SensorType == SensorType.Load && n == "Used Space")
                {
                    usedPercent = v;
                }
                else if (sensor.SensorType == SensorType.Data)
                {
                    if (n == "Total Space") r.TotalGB = v;
                    else if (n == "Free Space") r.FreeGB = v;
                }
            }
            r.TempC = !double.IsNaN(composite) ? composite : plain;
            r.HealthPercent = !double.IsNaN(life) ? life : health;
            r.UsedPercent = usedPercent;
            list.Add(r);
        }

        private void PopulateDisks(TelemetrySnapshot s, List<StorageReading> storage)
        {
            string systemRoot = Path.GetPathRoot(Environment.SystemDirectory) ?? "C:\\";
            try
            {
                DriveInfo[] drives = DriveInfo.GetDrives();
                foreach (DriveInfo d in drives)
                {
                    if (!d.IsReady) continue;
                    if (d.DriveType != DriveType.Fixed) continue;
                    DiskVolumeInfo v = new DiskVolumeInfo();
                    v.Letter = d.Name.TrimEnd('\\');
                    v.Label = string.IsNullOrWhiteSpace(d.VolumeLabel) ? (v.Letter.Equals(systemRoot.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase) ? "Системный диск" : "Локальный диск") : d.VolumeLabel;
                    v.FileSystem = d.DriveFormat;
                    v.TotalBytes = d.TotalSize;
                    v.FreeBytes = d.AvailableFreeSpace;
                    v.TotalGB = d.TotalSize / 1073741824.0;
                    v.FreeGB = d.AvailableFreeSpace / 1073741824.0;
                    v.UsedGB = (d.TotalSize - d.AvailableFreeSpace) / 1073741824.0;
                    v.UsedPercent = v.TotalGB > 0 ? v.UsedGB / v.TotalGB * 100.0 : 0;
                    v.IsSystem = v.Letter.Equals(systemRoot.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase);
                    StorageReading best = null;
                    double bestDiff = double.MaxValue;
                    foreach (StorageReading r in storage)
                    {
                        if (double.IsNaN(r.TotalGB) || r.TotalGB <= 0) continue;
                        double diff = Math.Abs(r.TotalGB * 1000000000.0 - d.TotalSize) / (double)d.TotalSize;
                        if (diff < bestDiff) { bestDiff = diff; best = r; }
                    }
                    if (best != null && bestDiff < 0.05)
                    {
                        v.Model = best.Name;
                        v.TemperatureC = best.TempC;
                        v.HealthPercent = best.HealthPercent;
                        string lower = best.Name.ToLowerInvariant();
                        if (lower.Contains("nvme") || lower.Contains("m.2") || lower.Contains("pcie")) v.MediaType = "NVMe SSD";
                        else if (lower.StartsWith("st") && !lower.Contains("ssd")) v.MediaType = "HDD";
                        else if (lower.Contains("ssd") || lower.Contains("team")) v.MediaType = "SSD";
                        else v.MediaType = "Накопитель";
                    }
                    else
                    {
                        v.Model = "Логический том";
                        v.MediaType = "Том";
                    }
                    s.Disks.Add(v);
                }
            }
            catch { }
            s.Disks = s.Disks.OrderBy(x => x.Letter, StringComparer.OrdinalIgnoreCase).ToList();
        }

        private void ReadDiskPerformance(TelemetrySnapshot s)
        {
            if (!_diskCountersReady) return;
            try
            {
                s.DiskReadBytesSec = Math.Max(0, _diskReadCounter.NextValue());
                s.DiskWriteBytesSec = Math.Max(0, _diskWriteCounter.NextValue());
                s.DiskActivePercent = Clamp(_diskTimeCounter.NextValue(), 0, 100);
            }
            catch { }
        }

        private void ReadNetwork(TelemetrySnapshot s, DateTime now)
        {
            List<NetworkAdapterInfo> list = new List<NetworkAdapterInfo>();
            NetworkInterface selected = null;
            NetworkAdapterInfo selectedInfo = null;
            try
            {
                foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback || ni.NetworkInterfaceType == NetworkInterfaceType.Tunnel) continue;
                    IPInterfaceProperties ip = null;
                    try { ip = ni.GetIPProperties(); } catch { }
                    string v4 = "";
                    string gateway = "";
                    string dns = "";
                    if (ip != null)
                    {
                        foreach (UnicastIPAddressInformation ua in ip.UnicastAddresses)
                        {
                            if (ua.Address.AddressFamily == AddressFamily.InterNetwork)
                            {
                                v4 = ua.Address.ToString();
                                break;
                            }
                        }
                        foreach (GatewayIPAddressInformation ga in ip.GatewayAddresses)
                        {
                            if (ga.Address.AddressFamily == AddressFamily.InterNetwork)
                            {
                                gateway = ga.Address.ToString();
                                break;
                            }
                        }
                        List<string> dnsList = new List<string>();
                        foreach (IPAddress a in ip.DnsAddresses)
                        {
                            if (a.AddressFamily == AddressFamily.InterNetwork) dnsList.Add(a.ToString());
                        }
                        dns = string.Join(", ", dnsList.ToArray());
                    }
                    string mac = "";
                    try
                    {
                        byte[] bytes = ni.GetPhysicalAddress().GetAddressBytes();
                        mac = string.Join(":", bytes.Select(b => b.ToString("X2", CultureInfo.InvariantCulture)).ToArray());
                    }
                    catch { }
                    NetworkAdapterInfo info = new NetworkAdapterInfo();
                    info.Name = ni.Name;
                    info.Description = ni.Description;
                    info.Type = NetworkTypeName(ni.NetworkInterfaceType);
                    info.IPv4 = string.IsNullOrEmpty(v4) ? "—" : v4;
                    info.Mac = string.IsNullOrEmpty(mac) ? "—" : mac;
                    info.Gateway = string.IsNullOrEmpty(gateway) ? "—" : gateway;
                    info.HasGateway = !string.IsNullOrEmpty(gateway);
                    info.LinkGbps = ni.Speed > 0 ? ni.Speed / 1000000000.0 : 0;
                    list.Add(info);
                    bool better = false;
                    if (selected == null) better = true;
                    else if (info.HasGateway && !selectedInfo.HasGateway) better = true;
                    else if (info.HasGateway == selectedInfo.HasGateway && !string.IsNullOrEmpty(v4) && selectedInfo.IPv4 == "—") better = true;
                    else if (info.HasGateway == selectedInfo.HasGateway && !string.IsNullOrEmpty(v4) && (ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet || ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211) && selected.NetworkInterfaceType != ni.NetworkInterfaceType) better = true;
                    if (better) { selected = ni; selectedInfo = info; }
                }
            }
            catch { }
            s.NetworkAdapters = list;
            if (selected == null || selectedInfo == null) return;
            s.NetName = selected.Name;
            s.NetDescription = selected.Description;
            s.NetType = selectedInfo.Type;
            s.NetIPv4 = selectedInfo.IPv4;
            s.NetMac = selectedInfo.Mac;
            s.NetGateway = selectedInfo.Gateway;
            s.NetLinkGbps = selectedInfo.LinkGbps;
            try
            {
                IPInterfaceProperties ip = selected.GetIPProperties();
                List<string> dnsList = new List<string>();
                foreach (IPAddress a in ip.DnsAddresses)
                {
                    if (a.AddressFamily == AddressFamily.InterNetwork) dnsList.Add(a.ToString());
                }
                s.NetDns = dnsList.Count > 0 ? string.Join(", ", dnsList.ToArray()) : "—";
            }
            catch { }
            try
            {
                IPv4InterfaceStatistics stats = selected.GetIPv4Statistics();
                long rx = stats.BytesReceived;
                long tx = stats.BytesSent;
                s.NetTotalReceived = rx;
                s.NetTotalSent = tx;
                if (_lastNetId == selected.Id && _lastNetTime != default(DateTime))
                {
                    double dt = (now - _lastNetTime).TotalSeconds;
                    if (dt > 0.05)
                    {
                        s.NetDownBytesSec = Math.Max(0, (rx - _lastRx) / dt);
                        s.NetUpBytesSec = Math.Max(0, (tx - _lastTx) / dt);
                    }
                }
                _lastNetId = selected.Id;
                _lastRx = rx;
                _lastTx = tx;
                _lastNetTime = now;
            }
            catch { }
        }

        private static string NetworkTypeName(NetworkInterfaceType type)
        {
            if (type == NetworkInterfaceType.Ethernet || type == NetworkInterfaceType.GigabitEthernet || type == NetworkInterfaceType.FastEthernetT || type == NetworkInterfaceType.FastEthernetFx) return "Ethernet";
            if (type == NetworkInterfaceType.Wireless80211) return "Wi-Fi";
            return type.ToString();
        }

        private void SampleProcesses(TelemetrySnapshot s, DateTime now)
        {
            if (_lastProcTime != default(DateTime) && (now - _lastProcTime).TotalSeconds < 1.5)
            {
                s.TopProcesses = new List<ProcessRow>(_topProcesses);
                s.ProcessCount = _lastProcessCount;
                return;
            }
            double elapsed = _lastProcTime == default(DateTime) ? 0 : (now - _lastProcTime).TotalSeconds;
            Dictionary<int, long> current = new Dictionary<int, long>();
            List<ProcessRow> rows = new List<ProcessRow>();
            int count = 0;
            Process[] procs = null;
            try { procs = Process.GetProcesses(); } catch { }
            if (procs != null)
            {
                count = procs.Length;
                foreach (Process p in procs)
                {
                    try
                    {
                        int pid = p.Id;
                        if (pid == 0) continue;
                        long cpu = 0;
                        try { cpu = p.TotalProcessorTime.Ticks; } catch { }
                        current[pid] = cpu;
                        ProcessRow row = new ProcessRow();
                        row.Pid = pid;
                        row.Name = p.ProcessName;
                        row.DisplayName = FriendlyProcessName(row.Name);
                        row.MemoryMB = p.WorkingSet64 / 1048576.0;
                        if (elapsed > 0.05 && _lastProcCpu.ContainsKey(pid))
                        {
                            long prev = _lastProcCpu[pid];
                            if (cpu >= prev)
                                row.CpuPercent = (cpu - prev) / (double)TimeSpan.TicksPerSecond / elapsed / Environment.ProcessorCount * 100.0;
                        }
                        rows.Add(row);
                    }
                    catch { }
                    finally { try { p.Dispose(); } catch { } }
                }
            }
            _lastProcCpu = current;
            _lastProcTime = now;
            _lastProcessCount = count;
            List<ProcessRow> top = rows.OrderByDescending(r => r.CpuPercent).ThenByDescending(r => r.MemoryMB).Take(12).ToList();
            _topProcesses = top;
            s.TopProcesses = new List<ProcessRow>(top);
            s.ProcessCount = count;
        }

        private static string FriendlyProcessName(string name)
        {
            if (string.IsNullOrEmpty(name)) return "—";
            string lower = name.ToLowerInvariant();
            switch (lower)
            {
                case "system": return "System";
                case "registry": return "Registry";
                case "explorer": return "Проводник";
                case "seelen-ui": return "Seelen UI";
                case "msedgewebview2": return "WebView2";
                case "dwm": return "DWM";
                case "deepseek harness": return "DeepSeek Harness";
                case "redlinecontrol": return "REDLINE Control";
                case "msmpeng": return "Defender";
                case "searchindexer": return "Search Indexer";
                case "audiodg": return "Audio Device Graph";
                case "taskhostw": return "Task Host";
            }
            return name;
        }

        private TelemetrySnapshot CollectNativeFallback()
        {
            TelemetrySnapshot s = new TelemetrySnapshot();
            s.Time = DateTime.Now;
            s.CpuName = _cpuName;
            s.CpuBaseMHz = _cpuBaseMHz;
            s.CpuCores = Math.Max(1, Environment.ProcessorCount / 2);
            s.CpuThreads = Environment.ProcessorCount;
            s.OsName = _osName;
            s.OsVersion = _osVersion;
            s.OsBuild = _osBuild;
            s.MachineName = _machineName;
            s.UserName = _userName;
            s.IsElevated = _isElevated;
            MEMORYSTATUSEX m = new MEMORYSTATUSEX();
            if (GlobalMemoryStatusEx(m))
            {
                s.RamTotalGB = m.ullTotalPhys / 1073741824.0;
                s.RamFreeGB = m.ullAvailPhys / 1073741824.0;
                s.RamUsedGB = (m.ullTotalPhys - m.ullAvailPhys) / 1073741824.0;
                s.RamPercent = s.RamTotalGB > 0 ? s.RamUsedGB / s.RamTotalGB * 100.0 : 0;
                s.CommitTotalGB = m.ullTotalPageFile / 1073741824.0;
                s.CommitUsedGB = m.ullTotalPageFile / 1073741824.0 - m.ullAvailPageFile / 1073741824.0;
                s.CommitPercent = s.CommitTotalGB > 0 ? s.CommitUsedGB / s.CommitTotalGB * 100.0 : 0;
            }
            s.SensorSource = "Системные счётчики Windows";
            s.SensorHint = "Датчики оборудования временно недоступны: " + _lhmError;
            s.UptimeSeconds = (long)(GetTickCount64() / 1000UL);
            s.LhmReady = false;
            PopulateDisks(s, new List<StorageReading>());
            ReadNetwork(s, s.Time);
            SampleProcesses(s, s.Time);
            PushHistory(_histCpuLoad, 0);
            PushHistory(_histGpuLoad, 0);
            PushHistory(_histRam, s.RamPercent);
            PushHistory(_histCpuTemp, double.NaN);
            PushHistory(_histGpuTemp, double.NaN);
            PushHistory(_histCpuPower, double.NaN);
            PushHistory(_histDiskRead, 0);
            PushHistory(_histDiskWrite, 0);
            PushHistory(_histNetDown, s.NetDownBytesSec);
            PushHistory(_histNetUp, s.NetUpBytesSec);
            s.HistCpuLoad = _histCpuLoad.ToArray();
            s.HistGpuLoad = _histGpuLoad.ToArray();
            s.HistRam = _histRam.ToArray();
            s.HistCpuTemp = _histCpuTemp.ToArray();
            s.HistGpuTemp = _histGpuTemp.ToArray();
            s.HistCpuPower = _histCpuPower.ToArray();
            s.HistDiskRead = _histDiskRead.ToArray();
            s.HistDiskWrite = _histDiskWrite.ToArray();
            s.HistNetDown = _histNetDown.ToArray();
            s.HistNetUp = _histNetUp.ToArray();
            return s;
        }

        private static void PushHistory(List<double> list, double value)
        {
            list.Add(value);
            while (list.Count > HistoryPoints) list.RemoveAt(0);
        }

        public static double Clamp(double v, double min, double max)
        {
            if (double.IsNaN(v)) return min;
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public class MEMORYSTATUSEX
        {
            public uint dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        [DllImport("kernel32.dll")]
        private static extern ulong GetTickCount64();
    }
}
