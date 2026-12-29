using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace RedlineControl
{
    public partial class MainWindow
    {
        public static string PreviewOverviewStyle = "";

        private class ProcRowUi
        {
            public Border Root;
            public TextBlock Number;
            public TextBlock Name;
            public TextBlock Pid;
            public TextBlock Cpu;
            public TextBlock Memory;
            public MeterBar CpuBar;
        }

        private class OvDiskUi
        {
            public Border Root;
            public TextBlock Letter;
            public TextBlock Label;
            public TextBlock Percent;
            public MeterBar Bar;
        }

        private ArcGauge _ovCpuGauge;
        private ArcGauge _ovGpuGauge;
        private ArcGauge _ovRamGauge;
        private StatePill _ovCpuState;
        private StatePill _ovGpuState;
        private StatePill _ovNetState;
        private StatePill _ovProcCount;
        private TextBlock _ovCpuName;
        private TextBlock _ovCpuLoad;
        private TextBlock _ovCpuClock;
        private TextBlock _ovCpuPower;
        private TextBlock _ovCpuVoltage;
        private TextBlock _ovCpuFan;
        private TextBlock _ovCpuThreadHeader;
        private TextBlock _ovCpuThreadMax;
        private MeterBar _ovCpuLoadBar;
        private ThreadBars _ovCpuThreads;
        private TextBlock _ovGpuName;
        private TextBlock _ovGpuLoad;
        private TextBlock _ovGpuMemText;
        private TextBlock _ovGpuClock;
        private TextBlock _ovGpuMemClock;
        private TextBlock _ovGpuFan;
        private TextBlock _ovGpuHotspot;
        private MeterBar _ovGpuLoadBar;
        private MeterBar _ovGpuMemBar;
        private TextBlock _ovRamUsed;
        private TextBlock _ovRamFree;
        private TextBlock _ovCommit;
        private TextBlock _ovUptime;
        private TextBlock _ovDiskHint;
        private MeterBar _ovRamBar;
        private readonly List<OvDiskUi> _ovDiskCells = new List<OvDiskUi>();
        private LineChart _ovLoadChart;
        private TextBlock _ovChartCpuNow;
        private TextBlock _ovChartGpuNow;
        private TextBlock _ovNetName;
        private TextBlock _ovNetDown;
        private TextBlock _ovNetUp;
        private LineChart _ovNetChart;
        private readonly List<ProcRowUi> _ovProcRows = new List<ProcRowUi>();
        private TextBlock _ovFanBig;
        private TextBlock _ovFanLabel;
        private TextBlock _ovDriveTempBig;
        private TextBlock _ovDriveTempSub;
        private TextBlock _ovBoardTempBig;
        private TextBlock _ovBoardTempSub;
        private TextBlock _ovCoolHint;
        private Border _ovCoolBanner;
        private Grid _ovCoolBannerIcon;

        private void BuildOverview()
        {
            string style = ResolveOverviewStyle();
            Grid page;
            if (style == "minimal") page = BuildOverviewMinimal();
            else if (style == "dense") page = BuildOverviewDense();
            else if (style == "hero") page = BuildOverviewHero();
            else page = BuildOverviewCompact();
            _pages["overview"] = page;
        }

        private string ResolveOverviewStyle()
        {
            if (!string.IsNullOrEmpty(PreviewOverviewStyle)) return PreviewOverviewStyle;
            return _settings != null && !string.IsNullOrEmpty(_settings.OverviewStyle) ? _settings.OverviewStyle : "compact";
        }

        private Grid BuildOverviewCompact()
        {
            Grid page = new Grid();
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(356) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(472) });
            AddOverviewColumns(page);

            Border cpu = BuildCpuOverviewCard();
            page.Children.Add(cpu);
            Grid.SetRow(cpu, 0);
            Grid.SetColumn(cpu, 0);

            Border gpu = BuildGpuOverviewCard();
            page.Children.Add(gpu);
            Grid.SetRow(gpu, 0);
            Grid.SetColumn(gpu, 2);

            Border sys = BuildSystemOverviewCard();
            page.Children.Add(sys);
            Grid.SetRow(sys, 0);
            Grid.SetColumn(sys, 4);

            Border chart = BuildLoadChartCard();
            page.Children.Add(chart);
            Grid.SetRow(chart, 2);
            Grid.SetColumn(chart, 0);

            Border net = BuildNetworkOverviewCard();
            page.Children.Add(net);
            Grid.SetRow(net, 2);
            Grid.SetColumn(net, 2);

            Border procs = BuildProcessesCard();
            procs.Height = 218;
            procs.VerticalAlignment = VerticalAlignment.Top;
            page.Children.Add(procs);
            Grid.SetRow(procs, 2);
            Grid.SetColumn(procs, 4);

            BuildQuickControlCard();
            BuildCoolingOverviewCard();
            return page;
        }

        private Grid BuildOverviewMinimal()
        {
            Grid page = new Grid();
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(356) });
            page.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(724) });
            page.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            page.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(536) });
            page.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            page.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border cpu = BuildCpuOverviewCard();
            page.Children.Add(cpu);
            Grid.SetRow(cpu, 0);
            Grid.SetColumn(cpu, 0);

            Border gpu = BuildGpuOverviewCard();
            page.Children.Add(gpu);
            Grid.SetRow(gpu, 0);
            Grid.SetColumn(gpu, 2);

            Border sys = BuildSystemOverviewCard();
            page.Children.Add(sys);
            Grid.SetRow(sys, 0);
            Grid.SetColumn(sys, 4);

            BuildLoadChartCard();
            BuildNetworkOverviewCard();
            BuildProcessesCard();
            BuildQuickControlCard();
            BuildCoolingOverviewCard();
            return page;
        }

        private Grid BuildOverviewDense()
        {
            Grid page = new Grid();
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(356) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(272) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(218) });
            AddOverviewColumns(page);

            Border cpu = BuildCpuOverviewCard();
            page.Children.Add(cpu);
            Grid.SetRow(cpu, 0);
            Grid.SetColumn(cpu, 0);

            Border gpu = BuildGpuOverviewCard();
            page.Children.Add(gpu);
            Grid.SetRow(gpu, 0);
            Grid.SetColumn(gpu, 2);

            Border sys = BuildSystemOverviewCard();
            page.Children.Add(sys);
            Grid.SetRow(sys, 0);
            Grid.SetColumn(sys, 4);

            Border chart = BuildLoadChartCard();
            page.Children.Add(chart);
            Grid.SetRow(chart, 2);
            Grid.SetColumn(chart, 0);

            Border net = BuildNetworkOverviewCard();
            page.Children.Add(net);
            Grid.SetRow(net, 2);
            Grid.SetColumn(net, 2);

            Border quick = BuildQuickControlCard();
            page.Children.Add(quick);
            Grid.SetRow(quick, 2);
            Grid.SetColumn(quick, 4);

            Border procs = BuildProcessesCard();
            page.Children.Add(procs);
            Grid.SetRow(procs, 4);
            Grid.SetColumn(procs, 0);
            Grid.SetColumnSpan(procs, 3);

            Border cooling = BuildCoolingOverviewCard();
            page.Children.Add(cooling);
            Grid.SetRow(cooling, 4);
            Grid.SetColumn(cooling, 4);
            return page;
        }

        private static void AddOverviewColumns(Grid page)
        {
            page.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(724) });
            page.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            page.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(536) });
            page.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            page.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        }

        private Border BuildCpuOverviewCard()
        {
            Border card = Ui.Card(Palette.AccentColor, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 16);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _ovCpuState = new StatePill(11);
            Grid header = CreateCardHeader("system", Palette.AccentColor, "Процессор", "—", out _ovCpuName, _ovCpuState);
            inner.Children.Add(header);

            Grid body = new Grid();
            body.Margin = new Thickness(0, 4, 0, 0);
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(236) });
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetRow(body, 1);
            _ovCpuGauge = new ArcGauge();
            _ovCpuGauge.Width = 236;
            _ovCpuGauge.Height = 236;
            _ovCpuGauge.Unit = "°C";
            _ovCpuGauge.Caption = "Пакет CPU";
            _ovCpuGauge.AccentColor = Palette.AccentColor;
            _ovCpuGauge.Value = double.NaN;
            _ovCpuGauge.HorizontalAlignment = HorizontalAlignment.Left;
            _ovCpuGauge.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_ovCpuGauge, 0);
            body.Children.Add(_ovCpuGauge);

            StackPanel right = new StackPanel();
            right.Margin = new Thickness(14, 2, 0, 0);
            Grid.SetColumn(right, 1);
            Grid top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel load = new StackPanel();
            TextBlock loadLabel = Ui.Txt("ЗАГРУЗКА CPU", 10, FontWeights.SemiBold, Palette.Muted);
            load.Children.Add(loadLabel);
            _ovCpuLoad = Ui.Number("—", 50, Palette.Text);
            _ovCpuLoad.LineHeight = 53;
            _ovCpuLoad.Margin = new Thickness(-2, 1, 0, 0);
            load.Children.Add(_ovCpuLoad);
            _ovCpuLoadBar = new MeterBar();
            _ovCpuLoadBar.Height = 5;
            _ovCpuLoadBar.Width = 168;
            _ovCpuLoadBar.HorizontalAlignment = HorizontalAlignment.Left;
            _ovCpuLoadBar.Margin = new Thickness(0, 4, 0, 0);
            _ovCpuLoadBar.FillColor = Palette.AccentColor;
            load.Children.Add(_ovCpuLoadBar);
            top.Children.Add(load);

            StackPanel clock = new StackPanel();
            clock.HorizontalAlignment = HorizontalAlignment.Right;
            clock.Margin = new Thickness(0, 2, 0, 0);
            TextBlock clockLabel = Ui.Txt("ЧАСТОТА", 10, FontWeights.SemiBold, Palette.Muted);
            clockLabel.HorizontalAlignment = HorizontalAlignment.Right;
            clock.Children.Add(clockLabel);
            _ovCpuClock = Ui.Number("—", 24.5, Palette.Text);
            _ovCpuClock.HorizontalAlignment = HorizontalAlignment.Right;
            _ovCpuClock.Margin = new Thickness(0, 8, 0, 0);
            clock.Children.Add(_ovCpuClock);
            TextBlock clockSub = Ui.Txt("текущая", 10.5, FontWeights.Normal, Palette.Dim);
            clockSub.HorizontalAlignment = HorizontalAlignment.Right;
            clockSub.Margin = new Thickness(0, 3, 0, 0);
            clock.Children.Add(clockSub);
            Grid.SetColumn(clock, 1);
            top.Children.Add(clock);
            right.Children.Add(top);

            Grid stats = new Grid();
            stats.Margin = new Thickness(0, 10, 0, 0);
            for (int i = 0; i < 3; i++) stats.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border t1 = new Border();
            t1.CornerRadius = new CornerRadius(12);
            t1.Background = Palette.A(255, 255, 255, 9);
            t1.BorderBrush = Palette.A(255, 255, 255, 16);
            t1.BorderThickness = new Thickness(1);
            t1.Padding = new Thickness(10, 7, 8, 8);
            t1.Margin = new Thickness(0, 0, 8, 0);
            t1.Child = CreateMiniStat("Питание", out _ovCpuPower, 16.5);
            stats.Children.Add(t1);
            Border t2 = new Border();
            t2.CornerRadius = new CornerRadius(12);
            t2.Background = Palette.A(255, 255, 255, 9);
            t2.BorderBrush = Palette.A(255, 255, 255, 16);
            t2.BorderThickness = new Thickness(1);
            t2.Padding = new Thickness(10, 7, 8, 8);
            t2.Margin = new Thickness(0, 0, 8, 0);
            t2.Child = CreateMiniStat("Напряжение", out _ovCpuVoltage, 16.5);
            Grid.SetColumn(t2, 1);
            stats.Children.Add(t2);
            Border t3 = new Border();
            t3.CornerRadius = new CornerRadius(12);
            t3.Background = Palette.A(255, 255, 255, 9);
            t3.BorderBrush = Palette.A(255, 255, 255, 16);
            t3.BorderThickness = new Thickness(1);
            t3.Padding = new Thickness(10, 7, 8, 8);
            t3.Child = CreateMiniStat("Вентилятор", out _ovCpuFan, 16.5);
            ToolTipService.SetToolTip(t3, "Обороты вентилятора, об/мин");
            Grid.SetColumn(t3, 2);
            stats.Children.Add(t3);
            right.Children.Add(stats);

            Grid threadHead = new Grid();
            threadHead.Margin = new Thickness(0, 11, 0, 0);
            threadHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            threadHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _ovCpuThreadHeader = Ui.Txt("ПОТОКИ", 9.8, FontWeights.SemiBold, Palette.Muted);
            threadHead.Children.Add(_ovCpuThreadHeader);
            _ovCpuThreadMax = Ui.Txt("—", 10.5, FontWeights.Normal, Palette.Dim);
            _ovCpuThreadMax.HorizontalAlignment = HorizontalAlignment.Right;
            Grid.SetColumn(_ovCpuThreadMax, 1);
            threadHead.Children.Add(_ovCpuThreadMax);
            right.Children.Add(threadHead);
            _ovCpuThreads = new ThreadBars();
            _ovCpuThreads.Height = 28;
            _ovCpuThreads.Margin = new Thickness(0, 6, 0, 0);
            _ovCpuThreads.AccentColor = Palette.AccentColor;
            ToolTipService.SetToolTip(_ovCpuThreads, "Загрузка каждого логического потока");
            right.Children.Add(_ovCpuThreads);
            body.Children.Add(right);
            inner.Children.Add(body);
            card.Child = inner;
            return card;
        }

        private Border BuildGpuOverviewCard()
        {
            Border card = Ui.Card(Palette.AmberColor, 18, 0);
            card.Padding = new Thickness(20, 18, 20, 16);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _ovGpuState = new StatePill(11);
            Grid header = CreateCardHeader("gpu", Palette.AmberColor, "Видеокарта", "—", out _ovGpuName, _ovGpuState);
            inner.Children.Add(header);
            Grid body = new Grid();
            body.Margin = new Thickness(0, 4, 0, 0);
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(198) });
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetRow(body, 1);
            _ovGpuGauge = new ArcGauge();
            _ovGpuGauge.Width = 198;
            _ovGpuGauge.Height = 198;
            _ovGpuGauge.Unit = "°C";
            _ovGpuGauge.Caption = "Ядро GPU";
            _ovGpuGauge.AccentColor = Palette.AmberColor;
            _ovGpuGauge.Value = double.NaN;
            _ovGpuGauge.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_ovGpuGauge, 0);
            body.Children.Add(_ovGpuGauge);

            StackPanel right = new StackPanel();
            right.Margin = new Thickness(10, 2, 0, 0);
            Grid.SetColumn(right, 1);
            TextBlock loadLabel = Ui.Txt("ЗАГРУЗКА GPU", 10, FontWeights.SemiBold, Palette.Muted);
            right.Children.Add(loadLabel);
            _ovGpuLoad = Ui.Number("—", 38, Palette.Text);
            _ovGpuLoad.LineHeight = 40;
            _ovGpuLoad.Margin = new Thickness(-1, 1, 0, 0);
            right.Children.Add(_ovGpuLoad);
            _ovGpuLoadBar = new MeterBar();
            _ovGpuLoadBar.Height = 5;
            _ovGpuLoadBar.Margin = new Thickness(0, 3, 0, 0);
            _ovGpuLoadBar.FillColor = Palette.AmberColor;
            right.Children.Add(_ovGpuLoadBar);

            Grid memHead = new Grid();
            memHead.Margin = new Thickness(0, 10, 0, 0);
            memHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            memHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            TextBlock memLabel = Ui.Txt("ВИДЕОПАМЯТЬ", 9.8, FontWeights.SemiBold, Palette.Muted);
            memHead.Children.Add(memLabel);
            _ovGpuMemText = Ui.Txt("—", 10.8, FontWeights.Normal, Palette.Muted);
            _ovGpuMemText.HorizontalAlignment = HorizontalAlignment.Right;
            Grid.SetColumn(_ovGpuMemText, 1);
            memHead.Children.Add(_ovGpuMemText);
            right.Children.Add(memHead);
            _ovGpuMemBar = new MeterBar();
            _ovGpuMemBar.Height = 5;
            _ovGpuMemBar.Margin = new Thickness(0, 4, 0, 0);
            _ovGpuMemBar.FillColor = Palette.AmberColor;
            right.Children.Add(_ovGpuMemBar);

            Grid stats = new Grid();
            stats.Margin = new Thickness(0, 11, 0, 0);
            stats.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            stats.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            stats.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            stats.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            StackPanel s1 = CreateMiniStat("Частота ядра", out _ovGpuClock, 15, null, 9.3);
            s1.Margin = new Thickness(0, 0, 0, 8);
            stats.Children.Add(s1);
            StackPanel s2 = CreateMiniStat("Частота памяти", out _ovGpuMemClock, 15, null, 9.3);
            s2.Margin = new Thickness(0, 0, 0, 8);
            Grid.SetColumn(s2, 1);
            stats.Children.Add(s2);
            StackPanel s3 = CreateMiniStat("Вентилятор", out _ovGpuFan, 15, null, 9.3);
            Grid.SetRow(s3, 1);
            stats.Children.Add(s3);
            StackPanel s4 = CreateMiniStat("Hotspot", out _ovGpuHotspot, 15, null, 9.3);
            Grid.SetRow(s4, 1);
            Grid.SetColumn(s4, 1);
            stats.Children.Add(s4);
            right.Children.Add(stats);
            body.Children.Add(right);
            inner.Children.Add(body);
            card.Child = inner;
            return card;
        }

        private Border BuildSystemOverviewCard()
        {
            Border card = Ui.Card(Palette.VioletColor, 18, 0);
            card.Padding = new Thickness(20, 18, 20, 14);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            TextBlock sub;
            Grid header = CreateCardHeader("ram", Palette.VioletColor, "Система", "Память и накопители", out sub);
            inner.Children.Add(header);
            StackPanel body = new StackPanel();
            body.Margin = new Thickness(0, 7, 0, 0);
            Grid.SetRow(body, 1);

            Grid memory = new Grid();
            memory.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(158) });
            memory.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _ovRamGauge = new ArcGauge();
            _ovRamGauge.Width = 158;
            _ovRamGauge.Height = 158;
            _ovRamGauge.Unit = "%";
            _ovRamGauge.Caption = "ОЗУ занято";
            _ovRamGauge.AccentColor = Palette.VioletColor;
            _ovRamGauge.Value = double.NaN;
            memory.Children.Add(_ovRamGauge);
            StackPanel memRight = new StackPanel();
            memRight.Margin = new Thickness(12, 4, 0, 0);
            Grid.SetColumn(memRight, 1);
            TextBlock memLabel = Ui.Txt("ОПЕРАТИВНАЯ ПАМЯТЬ", 9.8, FontWeights.SemiBold, Palette.Muted);
            memRight.Children.Add(memLabel);
            _ovRamUsed = Ui.Number("—", 25, Palette.Text);
            _ovRamUsed.Margin = new Thickness(0, 4, 0, 0);
            memRight.Children.Add(_ovRamUsed);
            _ovRamBar = new MeterBar();
            _ovRamBar.Height = 6;
            _ovRamBar.Margin = new Thickness(0, 5, 0, 0);
            _ovRamBar.FillColor = Palette.VioletColor;
            memRight.Children.Add(_ovRamBar);
            Grid memStats = new Grid();
            memStats.Margin = new Thickness(0, 10, 0, 0);
            for (int i = 0; i < 3; i++) memStats.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            StackPanel free = new StackPanel();
            free.Children.Add(Ui.Txt("СВОБОДНО", 8.8, FontWeights.SemiBold, Palette.Muted));
            _ovRamFree = Ui.Number("—", 14.5, Palette.Text);
            _ovRamFree.Margin = new Thickness(0, 3, 0, 0);
            free.Children.Add(_ovRamFree);
            memStats.Children.Add(free);
            StackPanel commit = new StackPanel();
            commit.Children.Add(Ui.Txt("ВЫДЕЛЕНО", 8.8, FontWeights.SemiBold, Palette.Muted));
            _ovCommit = Ui.Number("—", 13.5, Palette.Text);
            _ovCommit.Margin = new Thickness(0, 4, 0, 0);
            commit.Children.Add(_ovCommit);
            Grid.SetColumn(commit, 1);
            memStats.Children.Add(commit);
            StackPanel uptime = new StackPanel();
            uptime.Children.Add(Ui.Txt("АПТАЙМ", 8.8, FontWeights.SemiBold, Palette.Muted));
            _ovUptime = Ui.Number("—", 13.5, Palette.Text);
            _ovUptime.Margin = new Thickness(0, 4, 0, 0);
            uptime.Children.Add(_ovUptime);
            Grid.SetColumn(uptime, 2);
            memStats.Children.Add(uptime);
            memRight.Children.Add(memStats);
            memory.Children.Add(memRight);
            body.Children.Add(memory);

            Border div = Ui.Divider(16, 7, 0);
            body.Children.Add(div);
            Grid diskHead = new Grid();
            diskHead.Margin = new Thickness(0, 7, 0, 0);
            diskHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            diskHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            TextBlock disksLabel = Ui.Txt("НАКОПИТЕЛИ", 9.8, FontWeights.SemiBold, Palette.Muted);
            diskHead.Children.Add(disksLabel);
            _ovDiskHint = Ui.Txt("", 10.2, FontWeights.Normal, Palette.Dim);
            _ovDiskHint.HorizontalAlignment = HorizontalAlignment.Right;
            Grid.SetColumn(_ovDiskHint, 1);
            diskHead.Children.Add(_ovDiskHint);
            body.Children.Add(diskHead);
            Grid disks = new Grid();
            disks.Margin = new Thickness(0, 9, 0, 0);
            for (int i = 0; i < 3; i++) disks.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            for (int i = 0; i < 3; i++)
            {
                OvDiskUi ui = new OvDiskUi();
                StackPanel cell = new StackPanel();
                cell.Margin = new Thickness(0, 0, i < 2 ? 12 : 0, 0);
                Grid topRow = new Grid();
                topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                ui.Letter = Ui.Number("—", 16, Palette.Text);
                topRow.Children.Add(ui.Letter);
                ui.Label = Ui.Txt("", 10.2, FontWeights.Normal, Palette.Muted);
                ui.Label.Margin = new Thickness(6, 0, 4, 0);
                ui.Label.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(ui.Label, 1);
                topRow.Children.Add(ui.Label);
                ui.Percent = Ui.Txt("—", 12.0, FontWeights.SemiBold, Palette.Text, "Bahnschrift");
                ui.Percent.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(ui.Percent, 2);
                topRow.Children.Add(ui.Percent);
                cell.Children.Add(topRow);
                ui.Bar = new MeterBar();
                ui.Bar.Height = 5;
                ui.Bar.Margin = new Thickness(0, 5, 0, 0);
                ui.Bar.FillColor = Palette.BlueColor;
                cell.Children.Add(ui.Bar);
                ui.Root = new Border();
                ui.Root.Child = cell;
                Grid.SetColumn(ui.Root, i);
                disks.Children.Add(ui.Root);
                _ovDiskCells.Add(ui);
            }
            body.Children.Add(disks);
            inner.Children.Add(body);
            card.Child = inner;
            return card;
        }

        private Border BuildLoadChartCard()
        {
            bool hero = ResolveOverviewStyle() == "hero";
            Color cpuColor = hero ? NeonOrange : Palette.AccentColor;
            Color gpuColor = hero ? NeonPink : Palette.AmberColor;
            Border card = Ui.Card(null, 18, 0);
            card.Padding = new Thickness(20, 16, 20, 14);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            StackPanel legends = new StackPanel();
            legends.Orientation = Orientation.Horizontal;
            legends.VerticalAlignment = VerticalAlignment.Center;
            StackPanel l1 = CreateLegend(cpuColor, "CPU", out _ovChartCpuNow, 12.5);
            StackPanel l2 = CreateLegend(gpuColor, "GPU", out _ovChartGpuNow, 12.5);
            l2.Margin = new Thickness(18, 0, 0, 0);
            legends.Children.Add(l1);
            legends.Children.Add(l2);
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("activity", cpuColor, "Динамика нагрузки", "Загрузка CPU и GPU · последние 90 секунд", out sub, legends));
            _ovLoadChart = new LineChart();
            _ovLoadChart.Min = 0;
            _ovLoadChart.Max = 100;
            _ovLoadChart.LabelFormat = "{0:0}%";
            _ovLoadChart.Margin = new Thickness(-2, 6, -2, 0);
            _ovLoadChart.AddSeries("CPU", cpuColor, true, 2.2);
            _ovLoadChart.AddSeries("GPU", gpuColor, false, 1.9);
            Grid.SetRow(_ovLoadChart, 1);
            inner.Children.Add(_ovLoadChart);
            card.Child = inner;
            return card;
        }

        private Border BuildNetworkOverviewCard()
        {
            Border card = Ui.Card(Palette.TealColor, 18, 0);
            card.Padding = new Thickness(20, 16, 20, 12);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _ovNetState = new StatePill(10.8);
            Grid header = CreateCardHeader("network", Palette.TealColor, "Сеть", "—", out _ovNetName, _ovNetState);
            inner.Children.Add(header);
            Grid speeds = new Grid();
            speeds.Margin = new Thickness(0, 10, 0, 0);
            speeds.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            speeds.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            speeds.Children.Add(BuildSpeedBlock("arrowDown", "ЗАГРУЗКА", Palette.TealColor, out _ovNetDown));
            StackPanel up = BuildSpeedBlock("arrowUp", "ОТДАЧА", Palette.VioletColor, out _ovNetUp);
            Grid.SetColumn(up, 1);
            speeds.Children.Add(up);
            Grid.SetRow(speeds, 1);
            inner.Children.Add(speeds);
            _ovNetChart = new LineChart();
            _ovNetChart.AutoMax = true;
            _ovNetChart.MinAutoMax = 0.1;
            _ovNetChart.ValueScale = 1.0 / 1048576.0;
            _ovNetChart.LabelFormat = "{0:0.00}";
            _ovNetChart.ShowTimeline = false;
            _ovNetChart.Margin = new Thickness(-2, 2, -2, 0);
            _ovNetChart.AddSeries("down", Palette.TealColor, true, 1.9);
            _ovNetChart.AddSeries("up", Palette.VioletColor, false, 1.8);
            Grid.SetRow(_ovNetChart, 2);
            inner.Children.Add(_ovNetChart);
            card.Child = inner;
            return card;
        }

        private StackPanel BuildSpeedBlock(string icon, string label, Color color, out TextBlock value)
        {
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border badge = new Border();
            badge.Width = 32;
            badge.Height = 32;
            badge.CornerRadius = new CornerRadius(10);
            badge.Background = Palette.A(color, 28);
            badge.BorderBrush = Palette.A(color, 70);
            badge.BorderThickness = new Thickness(1);
            badge.VerticalAlignment = VerticalAlignment.Center;
            Grid bg = new Grid();
            bg.Children.Add(Ui.Icon(icon, 16, color));
            badge.Child = bg;
            g.Children.Add(badge);
            StackPanel sp = new StackPanel();
            sp.Margin = new Thickness(10, 0, 0, 0);
            Grid.SetColumn(sp, 1);
            TextBlock l = Ui.Txt(label, 9.4, FontWeights.SemiBold, Palette.Muted);
            sp.Children.Add(l);
            value = Ui.Number("—", 23, Palette.Text);
            value.Margin = new Thickness(0, 2, 0, 0);
            sp.Children.Add(value);
            g.Children.Add(sp);
            StackPanel holder = new StackPanel();
            holder.Children.Add(g);
            return holder;
        }

        private Border BuildQuickControlCard()
        {
            Border card = Ui.Card(Palette.AccentColor, 18, 0);
            card.Padding = new Thickness(20, 16, 20, 12);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("control", Palette.AccentColor, "Быстрое управление", "Звук, питание и инструменты", out sub));
            StackPanel body = new StackPanel();
            body.Margin = new Thickness(0, 7, 0, 0);
            Grid.SetRow(body, 1);
            Grid volHead = new Grid();
            volHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            volHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            TextBlock volLabel = Ui.Txt("ГРОМКОСТЬ", 9.4, FontWeights.SemiBold, Palette.Muted);
            volHead.Children.Add(volLabel);
            _ovAudioSub = Ui.Txt("основное устройство", 10.2, FontWeights.Normal, Palette.Dim);
            _ovAudioSub.HorizontalAlignment = HorizontalAlignment.Right;
            Grid.SetColumn(_ovAudioSub, 1);
            volHead.Children.Add(_ovAudioSub);
            body.Children.Add(volHead);
            Grid volRow = new Grid();
            volRow.Margin = new Thickness(0, 4, 0, 0);
            volRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            volRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            volRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _ovMuteButton = Ui.IconButton("volume", "Выключить звук", OnMuteClick, false, 38, 17);
            volRow.Children.Add(_ovMuteButton);
            _ovVolumeSlider = new RedSlider();
            _ovVolumeSlider.Height = 30;
            _ovVolumeSlider.VerticalAlignment = VerticalAlignment.Center;
            _ovVolumeSlider.Margin = new Thickness(10, 0, 10, 0);
            _ovVolumeSlider.ValueChanged += delegate(double v) { OnVolumeChangedFromSlider(v); };
            Grid.SetColumn(_ovVolumeSlider, 1);
            volRow.Children.Add(_ovVolumeSlider);
            _ovVolumeText = Ui.Number("—", 20, Palette.Text);
            _ovVolumeText.Width = 54;
            _ovVolumeText.TextAlignment = TextAlignment.Right;
            _ovVolumeText.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_ovVolumeText, 2);
            volRow.Children.Add(_ovVolumeText);
            body.Children.Add(volRow);

            Grid planHead = new Grid();
            planHead.Margin = new Thickness(0, 7, 0, 0);
            TextBlock planLabel = Ui.Txt("ПЛАН ПИТАНИЯ", 9.4, FontWeights.SemiBold, Palette.Muted);
            planHead.Children.Add(planLabel);
            body.Children.Add(planHead);
            _ovPlanPanel = new StackPanel();
            _ovPlanPanel.Orientation = Orientation.Horizontal;
            _ovPlanPanel.Margin = new Thickness(0, 5, 0, 0);
            body.Children.Add(_ovPlanPanel);

            Grid actions = new Grid();
            actions.Margin = new Thickness(0, 10, 0, 0);
            for (int i = 0; i < 4; i++) actions.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            RButton a1 = CreateVerticalAction("Задачи", "activity", Palette.AccentColor, delegate { LaunchTool("taskmgr"); }, 54, 10.5, "Диспетчер задач");
            actions.Children.Add(a1);
            RButton a2 = CreateVerticalAction("Проводник", "folder", Palette.AmberColor, delegate { LaunchTool("explorer"); }, 54, 10.5, "Открыть «Мой компьютер»");
            a2.Margin = new Thickness(8, 0, 0, 0);
            Grid.SetColumn(a2, 1);
            actions.Children.Add(a2);
            RButton a3 = CreateVerticalAction("Блокировка", "lock", Palette.BlueColor, delegate { DoLock(); }, 54, 10.5, "Заблокировать рабочий стол");
            a3.Margin = new Thickness(8, 0, 0, 0);
            Grid.SetColumn(a3, 2);
            actions.Children.Add(a3);
            RButton a4 = CreateVerticalAction("Сон", "sleep", Palette.VioletColor, delegate { DoSleep(); }, 54, 10.5, "Перевести компьютер в режим сна");
            a4.Margin = new Thickness(8, 0, 0, 0);
            Grid.SetColumn(a4, 3);
            actions.Children.Add(a4);
            body.Children.Add(actions);
            inner.Children.Add(body);
            card.Child = inner;
            return card;
        }

        private Border BuildProcessesCard()
        {
            bool hero = ResolveOverviewStyle() == "hero";
            Color headerAccent = hero ? NeonViolet : Palette.AccentColor;
            Border card = Ui.Card(null, 18, 0);
            card.Padding = new Thickness(20, 16, 20, 12);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            StackPanel right = new StackPanel();
            right.Orientation = Orientation.Horizontal;
            right.VerticalAlignment = VerticalAlignment.Center;
            _ovProcCount = new StatePill(10.8);
            _ovProcCount.Margin = new Thickness(0, 0, 9, 0);
            right.Children.Add(_ovProcCount);
            RButton tasks = Ui.Button("Диспетчер задач", "terminal", delegate { LaunchTool("taskmgr"); }, hero, false, false, 32, 11.5);
            right.Children.Add(tasks);
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("activity", headerAccent, "Активные процессы", "Топ по загрузке CPU · обновление каждые 2 секунды", out sub, right));
            Grid cols = new Grid();
            cols.Margin = new Thickness(42, 6, 0, 0);
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(60) });
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(162) });
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
            AddColumnTitle(cols, "ПРОЦЕСС", 0, HorizontalAlignment.Left);
            AddColumnTitle(cols, "PID", 1, HorizontalAlignment.Right);
            AddColumnTitle(cols, "CPU", 2, HorizontalAlignment.Right);
            AddColumnTitle(cols, "ПАМЯТЬ", 3, HorizontalAlignment.Right);
            Grid.SetRow(cols, 1);
            inner.Children.Add(cols);
            StackPanel rows = new StackPanel();
            rows.Margin = new Thickness(0, 3, 0, 0);
            Grid.SetRow(rows, 2);
            for (int i = 0; i < 5; i++)
            {
                ProcRowUi ui = new ProcRowUi();
                Border row = new Border();
                row.BorderBrush = Palette.A(255, 255, 255, 10);
                row.BorderThickness = new Thickness(0, 0, 0, 1);
                row.Height = 24;
                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(28) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(60) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(162) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
                ui.Number = Ui.Txt((i + 1).ToString("00", Palette.Ru), 10.5, FontWeights.SemiBold, Palette.Dim, "Bahnschrift");
                ui.Number.VerticalAlignment = VerticalAlignment.Center;
                g.Children.Add(ui.Number);
                ui.Name = Ui.Txt("—", 12.3, FontWeights.SemiBold, Palette.Text);
                ui.Name.Margin = new Thickness(14, 0, 8, 0);
                ui.Name.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(ui.Name, 1);
                g.Children.Add(ui.Name);
                ui.Pid = Ui.Txt("—", 11.3, FontWeights.Normal, Palette.Dim, "Bahnschrift");
                ui.Pid.TextAlignment = TextAlignment.Right;
                ui.Pid.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(ui.Pid, 2);
                g.Children.Add(ui.Pid);
                Grid cpuCell = new Grid();
                cpuCell.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(82) });
                cpuCell.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                ui.CpuBar = new MeterBar();
                ui.CpuBar.Height = 5;
                ui.CpuBar.Margin = new Thickness(0, 0, 10, 0);
                ui.CpuBar.VerticalAlignment = VerticalAlignment.Center;
                ui.CpuBar.FillColor = Palette.AccentColor;
                cpuCell.Children.Add(ui.CpuBar);
                ui.Cpu = Ui.Txt("—", 11.5, FontWeights.SemiBold, Palette.Text, "Bahnschrift");
                ui.Cpu.TextAlignment = TextAlignment.Right;
                ui.Cpu.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(ui.Cpu, 1);
                cpuCell.Children.Add(ui.Cpu);
                Grid.SetColumn(cpuCell, 3);
                g.Children.Add(cpuCell);
                ui.Memory = Ui.Txt("—", 11.5, FontWeights.Normal, Palette.Muted, "Bahnschrift");
                ui.Memory.TextAlignment = TextAlignment.Right;
                ui.Memory.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(ui.Memory, 4);
                g.Children.Add(ui.Memory);
                row.Child = g;
                ui.Root = row;
                rows.Children.Add(row);
                _ovProcRows.Add(ui);
            }
            inner.Children.Add(rows);
            card.Child = inner;
            return card;
        }

        private void AddColumnTitle(Grid g, string text, int col, HorizontalAlignment align)
        {
            TextBlock tb = Ui.Txt(text, 9.2, FontWeights.SemiBold, Palette.Dim);
            tb.HorizontalAlignment = align;
            tb.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(tb, col);
            g.Children.Add(tb);
        }

        private Border BuildCoolingOverviewCard()
        {
            Border card = Ui.Card(null, 18, 0);
            card.Padding = new Thickness(20, 16, 20, 14);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            RButton more = Ui.Button("Все датчики", null, delegate { Navigate("cooling"); }, false, false, true, 30, 11.2);
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("cooling", Palette.AccentColor, "Охлаждение", "Вентилятор и датчики платы", out sub, more));
            StackPanel body = new StackPanel();
            body.Margin = new Thickness(0, 9, 0, 0);
            Grid.SetRow(body, 1);
            Grid metrics = new Grid();
            for (int i = 0; i < 3; i++) metrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            StackPanel fanCol = new StackPanel();
            TextBlock fanTop = Ui.Txt("ВЕНТИЛЯТОР", 9.4, FontWeights.SemiBold, Palette.Muted);
            fanCol.Children.Add(fanTop);
            _ovFanBig = Ui.Number("—", 28, Palette.Text);
            _ovFanBig.Margin = new Thickness(0, 3, 0, 0);
            fanCol.Children.Add(_ovFanBig);
            _ovFanLabel = Ui.Txt("—", 10.5, FontWeights.Normal, Palette.Dim);
            _ovFanLabel.Margin = new Thickness(0, 2, 0, 0);
            fanCol.Children.Add(_ovFanLabel);
            metrics.Children.Add(fanCol);
            StackPanel driveCol = new StackPanel();
            Grid.SetColumn(driveCol, 1);
            TextBlock dTop = Ui.Txt("НАКОПИТЕЛИ", 9.4, FontWeights.SemiBold, Palette.Muted);
            driveCol.Children.Add(dTop);
            _ovDriveTempBig = Ui.Number("—", 28, Palette.Text);
            _ovDriveTempBig.Margin = new Thickness(0, 3, 0, 0);
            driveCol.Children.Add(_ovDriveTempBig);
            _ovDriveTempSub = Ui.Txt("—", 10.5, FontWeights.Normal, Palette.Dim);
            _ovDriveTempSub.Margin = new Thickness(0, 2, 0, 0);
            driveCol.Children.Add(_ovDriveTempSub);
            metrics.Children.Add(driveCol);
            StackPanel boardCol = new StackPanel();
            Grid.SetColumn(boardCol, 2);
            TextBlock bTop = Ui.Txt("ПЛАТА", 9.4, FontWeights.SemiBold, Palette.Muted);
            boardCol.Children.Add(bTop);
            _ovBoardTempBig = Ui.Number("—", 28, Palette.Text);
            _ovBoardTempBig.Margin = new Thickness(0, 3, 0, 0);
            boardCol.Children.Add(_ovBoardTempBig);
            _ovBoardTempSub = Ui.Txt("—", 10.5, FontWeights.Normal, Palette.Dim);
            _ovBoardTempSub.Margin = new Thickness(0, 2, 0, 0);
            boardCol.Children.Add(_ovBoardTempSub);
            metrics.Children.Add(boardCol);
            body.Children.Add(metrics);
            _ovCoolBanner = new Border();
            _ovCoolBanner.CornerRadius = new CornerRadius(11);
            _ovCoolBanner.BorderThickness = new Thickness(1);
            _ovCoolBanner.Padding = new Thickness(10, 6, 10, 7);
            _ovCoolBanner.Margin = new Thickness(0, 12, 0, 0);
            StackPanel bannerContent = new StackPanel();
            bannerContent.Orientation = Orientation.Horizontal;
            _ovCoolBannerIcon = new Grid();
            _ovCoolBannerIcon.Width = 17;
            _ovCoolBannerIcon.Height = 17;
            _ovCoolBannerIcon.VerticalAlignment = VerticalAlignment.Center;
            bannerContent.Children.Add(_ovCoolBannerIcon);
            _ovCoolHint = Ui.Txt("Ожидание данных", 11.3, FontWeights.SemiBold, Palette.Muted);
            _ovCoolHint.Margin = new Thickness(8, 0, 0, 0);
            _ovCoolHint.VerticalAlignment = VerticalAlignment.Center;
            bannerContent.Children.Add(_ovCoolHint);
            _ovCoolBanner.Child = bannerContent;
            body.Children.Add(_ovCoolBanner);
            inner.Children.Add(body);
            card.Child = inner;
            return card;
        }

        private static string RussianPlural(int n, string one, string few, string many)
        {
            int mod10 = Math.Abs(n) % 10;
            int mod100 = Math.Abs(n) % 100;
            if (mod10 == 1 && mod100 != 11) return one;
            if (mod10 >= 2 && mod10 <= 4 && (mod100 < 12 || mod100 > 14)) return few;
            return many;
        }

        private void UpdateOverview(TelemetrySnapshot s)
        {
            // CPU
            _ovCpuGauge.Value = s.CpuTempAvailable ? s.CpuTemp : double.NaN;
            _ovCpuName.Text = string.Format("{0}  ·  {1} {2} / {3} {4}", s.CpuName, s.CpuCores, RussianPlural(s.CpuCores, "ядро", "ядра", "ядер"), s.CpuThreads, RussianPlural(s.CpuThreads, "поток", "потока", "потоков"));
            _ovCpuLoad.Text = s.CpuTempAvailable || s.LhmReady ? Ui.FormatPercent(s.CpuLoad) : "—";
            _ovCpuLoadBar.Value = s.CpuLoad / 100.0;
            _ovCpuClock.Text = Ui.FormatGHz(s.CpuClockMHz);
            _ovCpuPower.Text = double.IsNaN(s.CpuPowerW) ? "—" : s.CpuPowerW.ToString("0.0", Palette.Ru) + " Вт";
            _ovCpuVoltage.Text = double.IsNaN(s.CpuVoltageV) ? "—" : s.CpuVoltageV.ToString("0.00", Palette.Ru) + " В";
            _ovCpuFan.Text = double.IsNaN(s.CpuFanRpm) || s.CpuFanRpm <= 0 ? "—" : s.CpuFanRpm.ToString("0", Palette.Ru);
            _ovCpuThreadHeader.Text = "ПОТОКИ · " + s.ThreadLoads.Length.ToString(Palette.Ru);
            double maxThread = 0;
            for (int i = 0; i < s.ThreadLoads.Length; i++) if (s.ThreadLoads[i] > maxThread) maxThread = s.ThreadLoads[i];
            _ovCpuThreadMax.Text = s.ThreadLoads.Length > 0 ? "макс. " + Ui.FormatPercent(maxThread) : "—";
            _ovCpuThreads.Loads = s.ThreadLoads;
            double cpuCrit = Math.Min(100, _settings.CpuWarn + 8);
            if (!s.CpuTempAvailable) _ovCpuState.Set("НЕТ ДАТЧИКА", Palette.DimColor);
            else if (s.CpuTemp >= cpuCrit) _ovCpuState.Set("ПЕРЕГРЕВ", Palette.RedColor);
            else if (s.CpuTemp >= _settings.CpuWarn) _ovCpuState.Set("ВНИМАНИЕ", Palette.AmberColor);
            else _ovCpuState.Set("НОРМА", Palette.GreenColor);

            // GPU
            _ovGpuGauge.Value = s.GpuAvailable ? s.GpuTemp : double.NaN;
            if (s.GpuAvailable)
            {
                double vramGB = s.GpuMemTotalMB > 0 ? s.GpuMemTotalMB / 1024.0 : double.NaN;
                _ovGpuName.Text = s.GpuName + (double.IsNaN(vramGB) ? "" : string.Format(Palette.Ru, "  ·  {0:0} ГБ VRAM", vramGB));
                _ovGpuLoad.Text = Ui.FormatPercent(s.GpuLoad);
                _ovGpuLoadBar.Value = s.GpuLoad / 100.0;
                _ovGpuMemText.Text = (s.GpuMemTotalMB > 0 && !double.IsNaN(s.GpuMemUsedMB)) ? string.Format(Palette.Ru, "{0:0.0} / {1:0.0} ГБ", s.GpuMemUsedMB / 1024.0, s.GpuMemTotalMB / 1024.0) : "—";
                _ovGpuMemBar.Value = double.IsNaN(s.GpuMemPercent) ? 0 : s.GpuMemPercent / 100.0;
                _ovGpuClock.Text = Ui.FormatGHz(s.GpuClockMHz);
                _ovGpuMemClock.Text = double.IsNaN(s.GpuMemClockMHz) ? "—" : s.GpuMemClockMHz.ToString("0", Palette.Ru) + " МГц";
                _ovGpuFan.Text = double.IsNaN(s.GpuFanPercent) ? "—" : Ui.FormatPercent(s.GpuFanPercent);
                _ovGpuHotspot.Text = Ui.FormatTemp(s.GpuHotspot);
            }
            else
            {
                _ovGpuName.Text = "Видеокарта не найдена";
                _ovGpuLoad.Text = "—";
                _ovGpuLoadBar.Value = 0;
                _ovGpuMemText.Text = "—";
                _ovGpuMemBar.Value = 0;
                _ovGpuClock.Text = "—";
                _ovGpuMemClock.Text = "—";
                _ovGpuFan.Text = "—";
                _ovGpuHotspot.Text = "—";
            }
            double gpuCrit = Math.Min(100, _settings.GpuWarn + 8);
            if (!s.GpuAvailable || double.IsNaN(s.GpuTemp)) _ovGpuState.Set("НЕТ ДАННЫХ", Palette.DimColor);
            else if (s.GpuTemp >= gpuCrit) _ovGpuState.Set("ПЕРЕГРЕВ", Palette.RedColor);
            else if (s.GpuTemp >= _settings.GpuWarn) _ovGpuState.Set("ВНИМАНИЕ", Palette.AmberColor);
            else _ovGpuState.Set("НОРМА", Palette.GreenColor);

            // Memory and volumes
            _ovRamGauge.Value = s.RamPercent;
            _ovRamUsed.Text = string.Format(Palette.Ru, "{0:0.0} / {1:0.0} ГБ", s.RamUsedGB, s.RamTotalGB);
            _ovRamBar.Value = s.RamPercent / 100.0;
            _ovRamFree.Text = Ui.FormatGB(s.RamFreeGB);
            _ovCommit.Text = string.Format(Palette.Ru, "{0:0.0} / {1:0.0} ГБ", s.CommitUsedGB, s.CommitTotalGB);
            _ovUptime.Text = Ui.FormatUptime(s.UptimeSeconds);
            _ovDiskHint.Foreground = Palette.Dim;
            _ovDiskHint.Text = "";
            for (int i = 0; i < _ovDiskCells.Count; i++)
            {
                OvDiskUi ui = _ovDiskCells[i];
                if (i < s.Disks.Count)
                {
                    DiskVolumeInfo d = s.Disks[i];
                    ui.Root.Visibility = Visibility.Visible;
                    ui.Letter.Text = d.Letter;
                    ui.Label.Text = d.Label;
                    ui.Percent.Text = d.UsedPercent.ToString("0", Palette.Ru) + "%";
                    ui.Bar.Value = d.UsedPercent / 100.0;
                    Color c = d.UsedPercent >= 90 ? Palette.RedColor : (d.UsedPercent >= 80 ? Palette.AmberColor : Palette.BlueColor);
                    ui.Bar.FillColor = c;
                    ToolTipService.SetToolTip(ui.Root, string.Format(Palette.Ru, "{0} {1}\n{2}\nСвободно {3:0.0} ГБ из {4:0.0} ГБ", d.Letter, d.Label, d.Model, d.FreeGB, d.TotalGB));
                }
                else ui.Root.Visibility = Visibility.Collapsed;
            }
            if (s.Disks.Count > 0)
            {
                DiskVolumeInfo worst = s.Disks.OrderByDescending(d => d.UsedPercent).First();
                _ovDiskHint.Text = string.Format(Palette.Ru, "макс. {0:0}% · {1}:", worst.UsedPercent, worst.Letter);
                _ovDiskHint.Foreground = worst.UsedPercent >= 90 ? Palette.Red : (worst.UsedPercent >= 80 ? Palette.Amber : Palette.Dim);
            }

            // Chart
            _ovLoadChart.SetValues(0, s.HistCpuLoad);
            _ovLoadChart.SetValues(1, s.HistGpuLoad);
            _ovChartCpuNow.Text = Ui.FormatPercent(s.CpuLoad);
            _ovChartGpuNow.Text = s.GpuAvailable ? Ui.FormatPercent(s.GpuLoad) : "—";

            // Network
            if (!string.IsNullOrEmpty(s.NetName))
            {
                string netDesc = !string.IsNullOrEmpty(s.NetDescription) ? s.NetDescription : s.NetType;
                _ovNetName.Text = netDesc + "  ·  " + s.NetIPv4;
                _ovNetState.Set(s.NetLinkGbps > 0 ? string.Format(Palette.Ru, "{0:0.##} Гбит/с", s.NetLinkGbps) : "ОНЛАЙН", Palette.GreenColor);
            }
            else
            {
                _ovNetName.Text = "Активное подключение не найдено";
                _ovNetState.Set("НЕТ СЕТИ", Palette.DimColor);
            }
            _ovNetDown.Text = s.NetName == "" ? "—" : Ui.FormatSpeedMBs(s.NetDownBytesSec);
            _ovNetUp.Text = s.NetName == "" ? "—" : Ui.FormatSpeedMBs(s.NetUpBytesSec);
            _ovNetChart.SetValues(0, s.HistNetDown);
            _ovNetChart.SetValues(1, s.HistNetUp);

            // Processes
            _ovProcCount.Set(string.Format(Palette.Ru, "{0} {1}", s.ProcessCount, RussianPlural(s.ProcessCount, "процесс", "процесса", "процессов")), Palette.MutedColor);
            for (int i = 0; i < _ovProcRows.Count; i++)
            {
                ProcRowUi ui = _ovProcRows[i];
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

            // Cooling summary
            double driveMax = double.NaN;
            int driveTempCount = 0;
            foreach (DiskVolumeInfo d in s.Disks)
            {
                if (!double.IsNaN(d.TemperatureC))
                {
                    driveTempCount++;
                    if (double.IsNaN(driveMax) || d.TemperatureC > driveMax) driveMax = d.TemperatureC;
                }
            }
            double boardMax = double.NaN;
            foreach (BoardTempInfo b in s.BoardTemps)
            {
                if (b.DisplayName != null && b.DisplayName.StartsWith("Плата", StringComparison.Ordinal))
                {
                    if (double.IsNaN(boardMax) || b.Value > boardMax) boardMax = b.Value;
                }
            }
            if (double.IsNaN(boardMax) && s.BoardTemps.Count > 0) boardMax = s.BoardTemps.Max(b => b.Value);
            _ovFanBig.Text = (s.CpuFanRpm > 0) ? s.CpuFanRpm.ToString("0", Palette.Ru) : "—";
            _ovFanLabel.Text = (s.CpuFanRpm > 0) ? "об/мин · " + s.CpuFanLabel.Replace("Вентилятор ", "№") : "нет активных вентиляторов";
            _ovDriveTempBig.Text = Ui.FormatTemp(driveMax);
            _ovDriveTempSub.Text = driveTempCount > 0 ? string.Format(Palette.Ru, "макс. из {0} {1}", driveTempCount, RussianPlural(driveTempCount, "накопителя", "накопителей", "накопителей")) : "нет датчиков";
            _ovBoardTempBig.Text = Ui.FormatTemp(boardMax);
            _ovBoardTempSub.Text = string.IsNullOrEmpty(s.BoardName) ? "Super I/O" : s.BoardName + " · Super I/O";
            bool anyThermalData = s.CpuTempAvailable || s.GpuAvailable || driveTempCount > 0;
            bool critical = (s.CpuTempAvailable && s.CpuTemp >= cpuCrit) || (s.GpuAvailable && s.GpuTemp >= gpuCrit) || (!double.IsNaN(driveMax) && driveMax >= 65) || (!double.IsNaN(boardMax) && boardMax >= 75);
            bool warning = (s.CpuTempAvailable && s.CpuTemp >= _settings.CpuWarn) || (s.GpuAvailable && s.GpuTemp >= _settings.GpuWarn) || (!double.IsNaN(driveMax) && driveMax >= 55) || (!double.IsNaN(boardMax) && boardMax >= 60);
            Color coolColor;
            string coolText;
            string coolIcon;
            if (!anyThermalData)
            {
                coolColor = Palette.AmberColor;
                coolText = "Датчики температуры недоступны";
                coolIcon = "warning";
            }
            else if (critical)
            {
                coolColor = Palette.RedColor;
                coolText = "Критическая температура — проверьте охлаждение";
                coolIcon = "warning";
            }
            else if (warning)
            {
                coolColor = Palette.AmberColor;
                coolText = "Повышенная температура — следите за нагрузкой";
                coolIcon = "warning";
            }
            else
            {
                coolColor = Palette.GreenColor;
                coolText = "Температурный режим в норме";
                coolIcon = "shield";
            }
            _ovCoolBanner.Background = Palette.A(coolColor, 22);
            _ovCoolBanner.BorderBrush = Palette.A(coolColor, 76);
            _ovCoolBannerIcon.Children.Clear();
            _ovCoolBannerIcon.Children.Add(Ui.Icon(coolIcon, 15, coolColor));
            _ovCoolHint.Text = coolText;
            _ovCoolHint.Foreground = Palette.B(Palette.Mix(coolColor, Colors.White, 0.35));
        }
    }
}
