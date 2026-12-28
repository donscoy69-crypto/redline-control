using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace RedlineControl
{
    public partial class MainWindow
    {
        private TextBlock _sysCpuSub;
        private TextBlock _sysCpuCores;
        private TextBlock _sysCpuBase;
        private TextBlock _sysCpuCur;
        private TextBlock _sysCpuVolt;
        private TextBlock _sysCpuPeakLoad;
        private TextBlock _sysCpuPeakTemp;
        private TextBlock _sysGpuSub;
        private TextBlock _sysGpuVendor;
        private TextBlock _sysGpuDriver;
        private TextBlock _sysGpuVram;
        private TextBlock _sysGpuClocks;
        private TextBlock _sysGpuPeak;
        private TextBlock _sysGpuPeakSession;
        private TextBlock _sysBoard;
        private TextBlock _sysBios;
        private TextBlock _sysOs;
        private TextBlock _sysBuild;
        private TextBlock _sysHost;
        private TextBlock _sysUser;
        private TextBlock _sysUptime;
        private StatePill _sysSrcLhm;
        private StatePill _sysSrcPawn;
        private StatePill _sysSrcNvml;
        private StatePill _sysSrcWin;
        private StatePill _sysSrcNet;
        private TextBlock _sysAppRights;
        private TextBlock _sysAppMemory;
        private StatePill _sysProcCount;
        private readonly List<ProcRowUi> _sysProcRows = new List<ProcRowUi>();

        private void BuildSystemPage()
        {
            Grid page = new Grid();
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(310) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(564) });

            Grid row1 = new Grid();
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(592) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(592) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border cpu = BuildSysCpuCard();
            row1.Children.Add(cpu);
            Border gpu = BuildSysGpuCard();
            Grid.SetColumn(gpu, 2);
            row1.Children.Add(gpu);
            Border platform = BuildSysPlatformCard();
            Grid.SetColumn(platform, 4);
            row1.Children.Add(platform);
            page.Children.Add(row1);

            Grid row2 = new Grid();
            row2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1248) });
            row2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            row2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border procs = BuildSysProcessesCard();
            row2.Children.Add(procs);
            Border sources = BuildSysSourcesCard();
            Grid.SetColumn(sources, 2);
            row2.Children.Add(sources);
            Grid.SetRow(row2, 2);
            page.Children.Add(row2);
            _pages["system"] = page;
        }

        private Border BuildInfoRow(string label, out TextBlock value, string initial, double height = 31.5, double valueSize = 12.6)
        {
            Border row = new Border();
            row.Height = height;
            row.BorderBrush = Palette.A(255, 255, 255, 8);
            row.BorderThickness = new Thickness(0, 0, 0, 1);
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            TextBlock l = Ui.Txt(label, 12.2, FontWeights.Normal, Palette.Muted);
            l.VerticalAlignment = VerticalAlignment.Center;
            g.Children.Add(l);
            value = Ui.Txt(initial, valueSize, FontWeights.SemiBold, Palette.Text, "Bahnschrift");
            value.HorizontalAlignment = HorizontalAlignment.Right;
            value.VerticalAlignment = VerticalAlignment.Center;
            value.TextTrimming = TextTrimming.CharacterEllipsis;
            value.MaxWidth = 380;
            Grid.SetColumn(value, 1);
            g.Children.Add(value);
            row.Child = g;
            return row;
        }

        private Border BuildSysCpuCard()
        {
            Border card = Ui.Card(Palette.AccentColor, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 12);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            inner.Children.Add(CreateCardHeader("system", Palette.AccentColor, "Процессор", "—", out _sysCpuSub));
            StackPanel list = new StackPanel();
            list.Margin = new Thickness(0, 6, 0, 0);
            Grid.SetRow(list, 1);
            TextBlock v;
            list.Children.Add(BuildInfoRow("Ядра / логические потоки", out v, "—"));
            _sysCpuCores = v;
            list.Children.Add(BuildInfoRow("Базовая частота", out v, "—"));
            _sysCpuBase = v;
            list.Children.Add(BuildInfoRow("Текущая частота", out v, "—"));
            _sysCpuCur = v;
            list.Children.Add(BuildInfoRow("Напряжение ядра", out v, "—"));
            _sysCpuVolt = v;
            list.Children.Add(BuildInfoRow("Пик загрузки за сеанс", out v, "—"));
            _sysCpuPeakLoad = v;
            list.Children.Add(BuildInfoRow("Пик температуры за сеанс", out v, "—", 31.5));
            _sysCpuPeakTemp = v;
            inner.Children.Add(list);
            card.Child = inner;
            return card;
        }

        private Border BuildSysGpuCard()
        {
            Border card = Ui.Card(Palette.AmberColor, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 12);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            inner.Children.Add(CreateCardHeader("gpu", Palette.AmberColor, "Видеокарта", "—", out _sysGpuSub));
            StackPanel list = new StackPanel();
            list.Margin = new Thickness(0, 6, 0, 0);
            Grid.SetRow(list, 1);
            TextBlock v;
            list.Children.Add(BuildInfoRow("Производитель", out v, "—"));
            _sysGpuVendor = v;
            list.Children.Add(BuildInfoRow("Версия драйвера", out v, "—"));
            _sysGpuDriver = v;
            list.Children.Add(BuildInfoRow("Видеопамять", out v, "—"));
            _sysGpuVram = v;
            list.Children.Add(BuildInfoRow("Частоты · ядро / память", out v, "—"));
            _sysGpuClocks = v;
            list.Children.Add(BuildInfoRow("Температура · ядро / hotspot", out v, "—"));
            _sysGpuPeak = v;
            list.Children.Add(BuildInfoRow("Максимум температуры за сеанс", out v, "—"));
            _sysGpuPeakSession = v;
            inner.Children.Add(list);
            card.Child = inner;
            return card;
        }

        private Border BuildSysPlatformCard()
        {
            Border card = Ui.Card(Palette.VioletColor, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 12);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("display", Palette.VioletColor, "Платформа и система", "Оборудование, ОС и сеанс", out sub));
            StackPanel list = new StackPanel();
            list.Margin = new Thickness(0, 8, 0, 0);
            Grid.SetRow(list, 1);
            TextBlock v;
            list.Children.Add(BuildInfoRow("Материнская плата", out v, "—", 33));
            _sysBoard = v;
            list.Children.Add(BuildInfoRow("BIOS", out v, "—", 33));
            _sysBios = v;
            list.Children.Add(BuildInfoRow("Операционная система", out v, "—", 33));
            _sysOs = v;
            list.Children.Add(BuildInfoRow("Сборка Windows", out v, "—", 33));
            _sysBuild = v;
            list.Children.Add(BuildInfoRow("Компьютер", out v, "—", 33));
            _sysHost = v;
            list.Children.Add(BuildInfoRow("Пользователь", out v, "—", 33));
            _sysUser = v;
            list.Children.Add(BuildInfoRow("Время работы", out v, "—", 33));
            _sysUptime = v;
            inner.Children.Add(list);
            card.Child = inner;
            return card;
        }

        private Border BuildSysProcessesCard()
        {
            Border card = Ui.Card(null, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 14);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            StackPanel right = new StackPanel();
            right.Orientation = Orientation.Horizontal;
            right.VerticalAlignment = VerticalAlignment.Center;
            _sysProcCount = new StatePill(10.8);
            _sysProcCount.Margin = new Thickness(0, 0, 10, 0);
            right.Children.Add(_sysProcCount);
            RButton tasks = Ui.Button("Диспетчер задач", "terminal", delegate { LaunchTool("taskmgr"); }, false, false, false, 34, 12);
            right.Children.Add(tasks);
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("activity", Palette.AccentColor, "Процессы и нагрузка", "—", out sub, right));
            _sysProcSubText = sub;
            Grid cols = new Grid();
            cols.Margin = new Thickness(48, 12, 0, 4);
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(72) });
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(204) });
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(112) });
            AddColumnTitle(cols, "ПРОЦЕСС", 0, HorizontalAlignment.Left);
            AddColumnTitle(cols, "PID", 1, HorizontalAlignment.Right);
            AddColumnTitle(cols, "ЗАГРУЗКА CPU", 2, HorizontalAlignment.Right);
            AddColumnTitle(cols, "ПАМЯТЬ", 3, HorizontalAlignment.Right);
            Grid.SetRow(cols, 1);
            inner.Children.Add(cols);
            StackPanel rows = new StackPanel();
            rows.Margin = new Thickness(0, 3, 0, 0);
            Grid.SetRow(rows, 2);
            for (int i = 0; i < 12; i++)
            {
                ProcRowUi ui = new ProcRowUi();
                Border row = new Border();
                row.BorderBrush = Palette.A(255, 255, 255, 9);
                row.BorderThickness = new Thickness(0, 0, 0, 1);
                row.Height = 31;
                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(32) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(72) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(204) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(112) });
                ui.Number = Ui.Txt((i + 1).ToString("00", Palette.Ru), 11, FontWeights.SemiBold, Palette.Dim, "Bahnschrift");
                ui.Number.VerticalAlignment = VerticalAlignment.Center;
                g.Children.Add(ui.Number);
                ui.Name = Ui.Txt("—", 12.6, FontWeights.SemiBold, Palette.Text);
                ui.Name.Margin = new Thickness(16, 0, 8, 0);
                ui.Name.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(ui.Name, 1);
                g.Children.Add(ui.Name);
                ui.Pid = Ui.Txt("—", 11.5, FontWeights.Normal, Palette.Dim, "Bahnschrift");
                ui.Pid.TextAlignment = TextAlignment.Right;
                ui.Pid.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(ui.Pid, 2);
                g.Children.Add(ui.Pid);
                Grid cpuCell = new Grid();
                cpuCell.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(104) });
                cpuCell.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                ui.CpuBar = new MeterBar();
                ui.CpuBar.Height = 5;
                ui.CpuBar.Margin = new Thickness(0, 0, 12, 0);
                ui.CpuBar.VerticalAlignment = VerticalAlignment.Center;
                ui.CpuBar.FillColor = Palette.AccentColor;
                cpuCell.Children.Add(ui.CpuBar);
                ui.Cpu = Ui.Txt("—", 11.8, FontWeights.SemiBold, Palette.Text, "Bahnschrift");
                ui.Cpu.TextAlignment = TextAlignment.Right;
                ui.Cpu.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(ui.Cpu, 1);
                cpuCell.Children.Add(ui.Cpu);
                Grid.SetColumn(cpuCell, 3);
                g.Children.Add(cpuCell);
                ui.Memory = Ui.Txt("—", 11.8, FontWeights.Normal, Palette.Muted, "Bahnschrift");
                ui.Memory.TextAlignment = TextAlignment.Right;
                ui.Memory.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(ui.Memory, 4);
                g.Children.Add(ui.Memory);
                row.Child = g;
                ui.Root = row;
                rows.Children.Add(row);
                _sysProcRows.Add(ui);
            }
            inner.Children.Add(rows);
            card.Child = inner;
            return card;
        }

        private TextBlock _sysProcSubText;

        private Border BuildSysSourcesCard()
        {
            Border card = Ui.Card(null, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 14);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("shield", Palette.GreenColor, "Источники данных", "Прозрачность мониторинга и состояние служб", out sub));
            StackPanel body = new StackPanel();
            body.Margin = new Thickness(0, 8, 0, 0);
            Grid.SetRow(body, 1);
            body.Children.Add(BuildSourceRow("activity", Palette.AccentColor, "LibreHardwareMonitor 0.9.6", "Датчики CPU, GPU, платы и накопителей", out _sysSrcLhm));
            body.Children.Add(BuildSourceRow("shield", Palette.VioletColor, "PawnIO 2.2.0", "Подписанный драйвер для MSR и Super I/O", out _sysSrcPawn));
            body.Children.Add(BuildSourceRow("gpu", Palette.AmberColor, "NVIDIA NVML через LHM", "Температура, VRAM, вентилятор и частоты GPU", out _sysSrcNvml));
            body.Children.Add(BuildSourceRow("storage", Palette.BlueColor, "Windows Performance Counters", "Дисковая активность и скорость ввода-вывода", out _sysSrcWin));
            body.Children.Add(BuildSourceRow("network", Palette.TealColor, "NetworkInterface · .NET", "Адаптеры, IP-адреса и сетевой трафик", out _sysSrcNet));
            body.Children.Add(Ui.Divider(15, 8, 6));
            TextBlock appLabel = Ui.Txt("ПРИЛОЖЕНИЕ", 9.6, FontWeights.SemiBold, Palette.Muted);
            appLabel.Margin = new Thickness(0, 2, 0, 5);
            body.Children.Add(appLabel);
            TextBlock v;
            body.Children.Add(BuildInfoRow("Версия REDLINE Control", out v, AppVersion, 28, 11.8));
            body.Children.Add(BuildInfoRow("Права процесса", out v, "—", 28, 11.8));
            _sysAppRights = v;
            body.Children.Add(BuildInfoRow("Память приложения", out v, "—", 28, 11.8));
            _sysAppMemory = v;
            body.Children.Add(BuildInfoRow("Интервал обновления", out v, "1 секунда", 28, 11.8));
            StackPanel buttons = new StackPanel();
            buttons.Orientation = Orientation.Horizontal;
            buttons.Margin = new Thickness(0, 10, 0, 0);
            RButton settings = Ui.Button("Настройки REDLINE", "settings", delegate { OpenSettings(); }, false, false, false, 36, 12);
            buttons.Children.Add(settings);
            RButton folder = Ui.Button("Папка настроек", "folder", delegate { OpenDataFolder(); }, false, false, true, 36, 12);
            folder.Margin = new Thickness(8, 0, 0, 0);
            buttons.Children.Add(folder);
            body.Children.Add(buttons);
            inner.Children.Add(body);
            card.Child = inner;
            return card;
        }

        private Border BuildSourceRow(string icon, Color color, string title, string subtitle, out StatePill pill)
        {
            Border row = new Border();
            row.Height = 46;
            row.BorderBrush = Palette.A(255, 255, 255, 8);
            row.BorderThickness = new Thickness(0, 0, 0, 1);
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Border tile = CreateIconTile(icon, color, 30, 15);
            tile.CornerRadius = new CornerRadius(9);
            g.Children.Add(tile);
            StackPanel sp = new StackPanel();
            sp.Margin = new Thickness(10, 0, 6, 0);
            sp.VerticalAlignment = VerticalAlignment.Center;
            TextBlock t = Ui.Txt(title, 12.2, FontWeights.SemiBold, Palette.Text);
            sp.Children.Add(t);
            TextBlock s = Ui.Txt(subtitle, 10.2, FontWeights.Normal, Palette.Muted);
            s.Margin = new Thickness(0, 2, 0, 0);
            sp.Children.Add(s);
            Grid.SetColumn(sp, 1);
            g.Children.Add(sp);
            pill = new StatePill(9.8);
            pill.Padding = new Thickness(8, 3, 9, 4);
            pill.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(pill, 2);
            g.Children.Add(pill);
            row.Child = g;
            return row;
        }

        private void UpdateSystemPage(TelemetrySnapshot s)
        {
            _sysCpuSub.Text = s.CpuName + string.Format(Palette.Ru, "  ·  {0} МГц базовые", s.CpuBaseMHz.ToString("0", Palette.Ru));
            _sysCpuCores.Text = s.CpuCores + " / " + s.CpuThreads;
            _sysCpuBase.Text = Ui.FormatGHz(s.CpuBaseMHz);
            _sysCpuCur.Text = Ui.FormatGHz(s.CpuClockMHz);
            _sysCpuVolt.Text = double.IsNaN(s.CpuVoltageV) ? "—" : s.CpuVoltageV.ToString("0.000", Palette.Ru) + " В";
            _sysCpuPeakLoad.Text = Ui.FormatPercent(s.PeakCpuLoad);
            _sysCpuPeakTemp.Text = Ui.FormatTemp(s.PeakCpuTemp);

            _sysGpuSub.Text = s.GpuAvailable ? s.GpuName : "Видеокарта не найдена";
            _sysGpuVendor.Text = s.GpuAvailable ? s.GpuVendor : "—";
            _sysGpuDriver.Text = string.IsNullOrEmpty(s.GpuDriverVersion) ? "—" : s.GpuDriverVersion;
            _sysGpuVram.Text = s.GpuAvailable && s.GpuMemTotalMB > 0 ? string.Format(Palette.Ru, "{0:0} МБ  ·  {1:0.0} ГБ", s.GpuMemTotalMB, s.GpuMemTotalMB / 1024.0) : "—";
            _sysGpuClocks.Text = s.GpuAvailable ? Ui.FormatGHz(s.GpuClockMHz) + "  /  " + (double.IsNaN(s.GpuMemClockMHz) ? "—" : s.GpuMemClockMHz.ToString("0", Palette.Ru) + " МГц") : "—";
            _sysGpuPeak.Text = s.GpuAvailable ? Ui.FormatTemp(s.GpuTemp) + "  /  " + Ui.FormatTemp(s.GpuHotspot) : "—";
            _sysGpuPeakSession.Text = s.GpuAvailable ? Ui.FormatTemp(s.PeakGpuTemp) : "—";

            _sysBoard.Text = string.IsNullOrEmpty(s.BoardName) ? "—" : s.BoardName;
            _sysBios.Text = string.IsNullOrEmpty(s.BiosVersion) ? "—" : s.BiosVersion;
            _sysOs.Text = (s.OsName + " " + s.OsVersion).Trim();
            _sysBuild.Text = s.OsBuild;
            _sysHost.Text = s.MachineName;
            _sysUser.Text = s.UserName;
            _sysUptime.Text = Ui.FormatUptime(s.UptimeSeconds);

            _sysSrcLhm.Set(s.LhmReady ? "Активен" : "Недоступен", s.LhmReady ? Palette.GreenColor : Palette.AmberColor);
            _sysSrcPawn.Set(s.CpuTempAvailable ? "Работает" : "Проверьте", s.CpuTempAvailable ? Palette.GreenColor : Palette.AmberColor);
            _sysSrcNvml.Set(s.GpuAvailable ? "Активен" : "Недоступен", s.GpuAvailable ? Palette.GreenColor : Palette.DimColor);
            _sysSrcWin.Set("Активен", Palette.GreenColor);
            _sysSrcNet.Set(!string.IsNullOrEmpty(s.NetName) ? "Активен" : "Нет сети", !string.IsNullOrEmpty(s.NetName) ? Palette.GreenColor : Palette.DimColor);
            _sysAppRights.Text = s.IsElevated ? "Администратор" : "Ограниченные";
            _sysAppMemory.Text = Ui.FormatData((long)(s.AppMemoryMB * 1048576.0));
            _sysProcCount.Set(string.Format(Palette.Ru, "{0} {1}", s.ProcessCount, RussianPlural(s.ProcessCount, "процесс", "процесса", "процессов")), Palette.MutedColor);
            if (_sysProcSubText != null) _sysProcSubText.Text = "Топ по загрузке CPU · всего " + s.ProcessCount.ToString(Palette.Ru) + " " + RussianPlural(s.ProcessCount, "процесс", "процесса", "процессов");
            for (int i = 0; i < _sysProcRows.Count; i++)
            {
                ProcRowUi ui = _sysProcRows[i];
                if (i < s.TopProcesses.Count)
                {
                    ProcessRow p = s.TopProcesses[i];
                    ui.Root.Visibility = Visibility.Visible;
                    ui.Name.Text = p.DisplayName;
                    ui.Pid.Text = p.Pid.ToString(Palette.Ru);
                    ui.Cpu.Text = p.CpuPercent.ToString("0.0", Palette.Ru) + "%";
                    ui.CpuBar.Value = TelemetryService.Clamp(p.CpuPercent / 100.0, 0, 1);
                    ui.CpuBar.FillColor = p.CpuPercent > 25 ? Palette.AmberColor : Palette.AccentColor;
                    ui.Memory.Text = Ui.FormatData((long)(p.MemoryMB * 1048576.0));
                    ToolTipService.SetToolTip(ui.Root, p.Name + "  ·  PID " + p.Pid);
                }
                else ui.Root.Visibility = Visibility.Collapsed;
            }
        }

        private void OpenDataFolder()
        {
            try
            {
                string dir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RedlineControl");
                System.IO.Directory.CreateDirectory(dir);
                System.Diagnostics.Process.Start("explorer.exe", "\"" + dir + "\"");
            }
            catch (Exception ex)
            {
                ShowToast("Не удалось открыть папку: " + ex.GetBaseException().Message, Palette.AmberColor);
            }
        }
    }
}
