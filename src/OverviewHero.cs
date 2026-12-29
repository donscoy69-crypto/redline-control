using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace RedlineControl
{
    public partial class MainWindow
    {
        private TextBlock _hCpuTemp;
        private TextBlock _hCpuLoad;
        private TextBlock _hCpuClock;
        private TextBlock _hCpuPower;
        private MeterBar _hCpuLoadBar;
        private TextBlock _hGpuTemp;
        private TextBlock _hGpuLoad;
        private TextBlock _hGpuVram;
        private MeterBar _hGpuLoadBar;
        private TextBlock _hRamPercent;
        private TextBlock _hRamUsed;
        private MeterBar _hRamBar;
        private TextBlock _hNetDown;
        private TextBlock _hNetUp;
        private TextBlock _hNetState;
        private StatePill _hHeroStatus;

        private static readonly Color NeonOrange = Color.FromRgb(255, 146, 62);
        private static readonly Color NeonPink = Color.FromRgb(255, 61, 154);
        private static readonly Color NeonViolet = Color.FromRgb(164, 75, 255);
        private static readonly Color NeonCyan = Color.FromRgb(50, 230, 224);
        private static readonly Color NeonBlue = Color.FromRgb(77, 141, 255);
        private static readonly Color NeonLime = Color.FromRgb(200, 245, 96);
        private static readonly Color NeonYellow = Color.FromRgb(255, 221, 85);
        private static readonly Color NeonTileTop = Color.FromRgb(29, 27, 48);
        private static readonly Color NeonTileBottom = Color.FromRgb(12, 12, 22);

        private Border MakeNeonTile(Color colorA, Color colorB, out Grid inner)
        {
            Border card = new Border();
            card.CornerRadius = new CornerRadius(24);
            card.BorderThickness = new Thickness(1.6);
            card.BorderBrush = Palette.A(colorB, 205);
            card.Background = Palette.Grad(NeonTileTop, NeonTileBottom, 135);
            card.Effect = Ui.IosShadow(colorA, 0.44, 20, 3);
            card.SnapsToDevicePixels = true;

            Grid outer = new Grid();
            Border glow = new Border();
            glow.CornerRadius = new CornerRadius(24);
            glow.IsHitTestVisible = false;
            RadialGradientBrush rb = new RadialGradientBrush();
            rb.Center = new Point(0.16, 0.0);
            rb.GradientOrigin = new Point(0.16, 0.0);
            rb.RadiusX = 1.25;
            rb.RadiusY = 1.05;
            rb.GradientStops.Add(new GradientStop(Color.FromArgb(205, colorA.R, colorA.G, colorA.B), 0));
            rb.GradientStops.Add(new GradientStop(Color.FromArgb(112, colorB.R, colorB.G, colorB.B), 0.45));
            rb.GradientStops.Add(new GradientStop(Color.FromArgb(0, colorB.R, colorB.G, colorB.B), 1));
            rb.Freeze();
            glow.Background = rb;
            outer.Children.Add(glow);

            inner = new Grid();
            inner.Margin = new Thickness(18, 15, 18, 14);
            outer.Children.Add(inner);
            card.Child = outer;
            return card;
        }

        private static Border NeonBadge(string text, Color colorA, Color colorB)
        {
            Border badge = new Border();
            badge.CornerRadius = new CornerRadius(11);
            badge.Background = Palette.A(colorA, 58);
            badge.BorderBrush = Palette.A(colorB, 170);
            badge.BorderThickness = new Thickness(1);
            badge.Padding = new Thickness(10, 4, 11, 5);
            badge.HorizontalAlignment = HorizontalAlignment.Left;
            StackPanel sp = new StackPanel();
            sp.Orientation = Orientation.Horizontal;
            sp.VerticalAlignment = VerticalAlignment.Center;
            sp.Children.Add(Ui.Dot(colorA, 7));
            TextBlock t = Ui.Txt(text, 10.5, FontWeights.SemiBold, Palette.White);
            t.Margin = new Thickness(7, 0, 0, 0);
            t.VerticalAlignment = VerticalAlignment.Center;
            sp.Children.Add(t);
            badge.Child = sp;
            return badge;
        }

        private static LinearGradientBrush NeonNumberBrush(Color accent)
        {
            return Palette.Grad(Colors.White, Palette.Mix(accent, Colors.White, 0.30), 90);
        }

        private Grid BuildOverviewHero()
        {
            Grid page = new Grid();
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(300) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(548) });

            // Existing cards are still built for their shared controls/state.
            BuildCpuOverviewCard();
            BuildGpuOverviewCard();
            BuildSystemOverviewCard();
            BuildNetworkOverviewCard();
            BuildQuickControlCard();
            BuildCoolingOverviewCard();

            Grid top = BuildHeroKpiTiles();
            top.Margin = new Thickness(16, 8, 16, 0);
            Grid.SetRow(top, 0);
            page.Children.Add(top);

            Grid bottom = new Grid();
            bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });
            bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.3, GridUnitType.Star) });
            Grid.SetRow(bottom, 2);
            page.Children.Add(bottom);

            Border chart = BuildLoadChartCard();
            chart.CornerRadius = new CornerRadius(24);
            chart.BorderThickness = new Thickness(1.5);
            chart.BorderBrush = Palette.Grad(Palette.A(NeonOrange, 220).Color, Palette.A(NeonPink, 150).Color, 0);
            chart.Background = Palette.Grad(Color.FromRgb(37, 25, 36), Color.FromRgb(13, 13, 22), 135);
            chart.Effect = Ui.IosShadow(NeonOrange, 0.31, 18, 3);
            Grid chartHost = new Grid();
            chartHost.Children.Add(chart);
            Border chartBar = new Border();
            chartBar.Height = 3;
            chartBar.Margin = new Thickness(28, 1, 28, 0);
            chartBar.VerticalAlignment = VerticalAlignment.Top;
            chartBar.CornerRadius = new CornerRadius(2);
            chartBar.Background = Palette.Grad(new Color[] { NeonOrange, NeonPink, NeonViolet }, new double[] { 0, 0.55, 1 }, 0);
            chartBar.IsHitTestVisible = false;
            chartHost.Children.Add(chartBar);
            bottom.Children.Add(chartHost);
            Grid.SetColumn(chartHost, 0);

            Border procs = BuildProcessesCard();
            procs.CornerRadius = new CornerRadius(24);
            procs.BorderThickness = new Thickness(1.5);
            procs.BorderBrush = Palette.Grad(Palette.A(NeonViolet, 210).Color, Palette.A(NeonPink, 150).Color, 0);
            procs.Background = Palette.Grad(Color.FromRgb(28, 24, 48), Color.FromRgb(13, 13, 22), 135);
            procs.Effect = Ui.IosShadow(NeonViolet, 0.31, 18, 3);
            Grid procsHost = new Grid();
            procsHost.Children.Add(procs);
            Border procsBar = new Border();
            procsBar.Height = 3;
            procsBar.Margin = new Thickness(28, 1, 28, 0);
            procsBar.VerticalAlignment = VerticalAlignment.Top;
            procsBar.CornerRadius = new CornerRadius(2);
            procsBar.Background = Palette.Grad(new Color[] { NeonPink, NeonViolet, NeonBlue }, new double[] { 0, 0.55, 1 }, 0);
            procsBar.IsHitTestVisible = false;
            procsHost.Children.Add(procsBar);
            bottom.Children.Add(procsHost);
            Grid.SetColumn(procsHost, 2);

            return page;
        }

        private Grid BuildHeroHeader()
        {
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.Margin = new Thickness(4, 0, 4, 0);

            StackPanel left = new StackPanel();
            left.VerticalAlignment = VerticalAlignment.Center;
            StackPanel titleRow = new StackPanel();
            titleRow.Orientation = Orientation.Horizontal;
            TextBlock a = Ui.Txt("ТВОЙ ПК.", 42, FontWeights.Bold, Palette.Text, "Bahnschrift");
            titleRow.Children.Add(a);
            TextBlock b = Ui.Txt(" ПОД КОНТРОЛЕМ.", 42, FontWeights.Bold, Palette.Text, "Bahnschrift");
            b.Foreground = Palette.Grad(new Color[] { NeonOrange, NeonPink, NeonViolet }, new double[] { 0, 0.55, 1 }, 0);
            titleRow.Children.Add(b);
            left.Children.Add(titleRow);
            Border underline = new Border();
            underline.Height = 3;
            underline.Width = 260;
            underline.HorizontalAlignment = HorizontalAlignment.Left;
            underline.CornerRadius = new CornerRadius(2);
            underline.Margin = new Thickness(2, 5, 0, 0);
            underline.Background = Palette.Grad(new Color[] { NeonOrange, NeonPink, NeonViolet }, new double[] { 0, 0.5, 1 }, 0);
            underline.Effect = Ui.IosShadow(NeonPink, 0.34, 12, 1);
            left.Children.Add(underline);
            g.Children.Add(left);

            StackPanel right = new StackPanel();
            right.Orientation = Orientation.Horizontal;
            right.VerticalAlignment = VerticalAlignment.Center;
            _hHeroStatus = new StatePill(11.5);
            _hHeroStatus.Set("СИСТЕМА В НОРМЕ", Palette.GreenColor);
            right.Children.Add(_hHeroStatus);
            RButton cta = Ui.Button("Все датчики", "activity", delegate { Navigate("cooling"); }, true, false, false, 36, 12.5);
            cta.Margin = new Thickness(14, 0, 0, 0);
            cta.MinWidth = 148;
            right.Children.Add(cta);
            Grid.SetColumn(right, 1);
            g.Children.Add(right);
            return g;
        }

        private Grid BuildHeroKpiTiles()
        {
            Grid grid = new Grid();
            for (int i = 0; i < 4; i++)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                if (i < 3) grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
            }

            Border cpu = BuildHeroCpuTile();
            Grid.SetColumn(cpu, 0);
            grid.Children.Add(cpu);

            Border gpu = BuildHeroGpuTile();
            Grid.SetColumn(gpu, 2);
            grid.Children.Add(gpu);

            Border ram = BuildHeroRamTile();
            Grid.SetColumn(ram, 4);
            grid.Children.Add(ram);

            Border net = BuildHeroNetTile();
            Grid.SetColumn(net, 6);
            grid.Children.Add(net);
            return grid;
        }

        private Border BuildHeroCpuTile()
        {
            Grid inner;
            Border card = MakeNeonTile(NeonOrange, NeonPink, out inner);
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            inner.Children.Add(NeonBadge("ПРОЦЕССОР", NeonOrange, NeonPink));

            Grid center = new Grid();
            center.Margin = new Thickness(0, 4, 0, 3);
            Grid.SetRow(center, 1);
            _hCpuTemp = Ui.Number("—", 68, Palette.Text);
            _hCpuTemp.Foreground = NeonNumberBrush(NeonPink);
            _hCpuTemp.HorizontalAlignment = HorizontalAlignment.Left;
            _hCpuTemp.VerticalAlignment = VerticalAlignment.Center;
            center.Children.Add(_hCpuTemp);
            StackPanel right = new StackPanel();
            right.HorizontalAlignment = HorizontalAlignment.Right;
            right.VerticalAlignment = VerticalAlignment.Center;
            _hCpuLoad = Ui.Number("—", 24, Palette.B(NeonYellow));
            _hCpuLoad.HorizontalAlignment = HorizontalAlignment.Right;
            right.Children.Add(_hCpuLoad);
            _hCpuClock = Ui.Txt("—", 11.5, FontWeights.Normal, Palette.Muted);
            _hCpuClock.HorizontalAlignment = HorizontalAlignment.Right;
            _hCpuClock.Margin = new Thickness(0, 3, 0, 0);
            right.Children.Add(_hCpuClock);
            center.Children.Add(right);
            inner.Children.Add(center);

            _hCpuLoadBar = new MeterBar();
            _hCpuLoadBar.Height = 7;
            _hCpuLoadBar.FillColor = NeonOrange;
            _hCpuLoadBar.FillColor2 = NeonPink;
            _hCpuLoadBar.TrackColor = Color.FromArgb(48, 255, 255, 255);
            Grid.SetRow(_hCpuLoadBar, 2);
            inner.Children.Add(_hCpuLoadBar);

            _hCpuPower = Ui.Txt("—", 10.5, FontWeights.Normal, Palette.Muted);
            _hCpuPower.HorizontalAlignment = HorizontalAlignment.Right;
            _hCpuPower.Margin = new Thickness(0, 5, 0, 0);
            Grid.SetRow(_hCpuPower, 3);
            inner.Children.Add(_hCpuPower);
            return card;
        }

        private Border BuildHeroGpuTile()
        {
            Grid inner;
            Border card = MakeNeonTile(NeonPink, NeonViolet, out inner);
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            inner.Children.Add(NeonBadge("ВИДЕОКАРТА", NeonPink, NeonViolet));

            Grid center = new Grid();
            center.Margin = new Thickness(0, 4, 0, 3);
            Grid.SetRow(center, 1);
            _hGpuTemp = Ui.Number("—", 68, Palette.Text);
            _hGpuTemp.Foreground = NeonNumberBrush(NeonPink);
            _hGpuTemp.HorizontalAlignment = HorizontalAlignment.Left;
            _hGpuTemp.VerticalAlignment = VerticalAlignment.Center;
            center.Children.Add(_hGpuTemp);
            StackPanel right = new StackPanel();
            right.HorizontalAlignment = HorizontalAlignment.Right;
            right.VerticalAlignment = VerticalAlignment.Center;
            _hGpuLoad = Ui.Number("—", 24, Palette.B(NeonYellow));
            _hGpuLoad.HorizontalAlignment = HorizontalAlignment.Right;
            right.Children.Add(_hGpuLoad);
            _hGpuVram = Ui.Txt("—", 11.5, FontWeights.Normal, Palette.Muted);
            _hGpuVram.HorizontalAlignment = HorizontalAlignment.Right;
            _hGpuVram.Margin = new Thickness(0, 3, 0, 0);
            right.Children.Add(_hGpuVram);
            center.Children.Add(right);
            inner.Children.Add(center);

            _hGpuLoadBar = new MeterBar();
            _hGpuLoadBar.Height = 7;
            _hGpuLoadBar.FillColor = NeonPink;
            _hGpuLoadBar.FillColor2 = NeonViolet;
            _hGpuLoadBar.TrackColor = Color.FromArgb(48, 255, 255, 255);
            Grid.SetRow(_hGpuLoadBar, 2);
            inner.Children.Add(_hGpuLoadBar);
            return card;
        }

        private Border BuildHeroRamTile()
        {
            Grid inner;
            Border card = MakeNeonTile(NeonCyan, NeonBlue, out inner);
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            inner.Children.Add(NeonBadge("ПАМЯТЬ", NeonCyan, NeonBlue));

            Grid center = new Grid();
            center.Margin = new Thickness(0, 4, 0, 3);
            Grid.SetRow(center, 1);
            _hRamPercent = Ui.Number("—", 68, Palette.Text);
            _hRamPercent.Foreground = NeonNumberBrush(NeonCyan);
            _hRamPercent.HorizontalAlignment = HorizontalAlignment.Left;
            _hRamPercent.VerticalAlignment = VerticalAlignment.Center;
            center.Children.Add(_hRamPercent);
            _hRamUsed = Ui.Txt("—", 12.5, FontWeights.Normal, Palette.Muted);
            _hRamUsed.HorizontalAlignment = HorizontalAlignment.Right;
            _hRamUsed.VerticalAlignment = VerticalAlignment.Center;
            center.Children.Add(_hRamUsed);
            inner.Children.Add(center);

            _hRamBar = new MeterBar();
            _hRamBar.Height = 7;
            _hRamBar.FillColor = NeonCyan;
            _hRamBar.FillColor2 = NeonBlue;
            _hRamBar.TrackColor = Color.FromArgb(48, 255, 255, 255);
            Grid.SetRow(_hRamBar, 2);
            inner.Children.Add(_hRamBar);
            return card;
        }

        private Border BuildHeroNetTile()
        {
            Grid inner;
            Border card = MakeNeonTile(NeonLime, NeonYellow, out inner);
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            inner.Children.Add(NeonBadge("СЕТЬ", NeonLime, NeonYellow));

            Grid center = new Grid();
            center.Margin = new Thickness(0, 4, 0, 3);
            Grid.SetRow(center, 1);
            _hNetDown = Ui.Number("—", 46, Palette.Text);
            _hNetDown.Foreground = NeonNumberBrush(NeonLime);
            _hNetDown.HorizontalAlignment = HorizontalAlignment.Left;
            _hNetDown.VerticalAlignment = VerticalAlignment.Center;
            center.Children.Add(_hNetDown);
            _hNetUp = Ui.Txt("—", 12.5, FontWeights.Normal, Palette.B(NeonYellow));
            _hNetUp.HorizontalAlignment = HorizontalAlignment.Right;
            _hNetUp.VerticalAlignment = VerticalAlignment.Center;
            center.Children.Add(_hNetUp);
            inner.Children.Add(center);

            _hNetState = Ui.Txt("—", 10.5, FontWeights.Normal, Palette.Muted);
            _hNetState.HorizontalAlignment = HorizontalAlignment.Right;
            _hNetState.Margin = new Thickness(0, 4, 0, 0);
            Grid.SetRow(_hNetState, 2);
            inner.Children.Add(_hNetState);
            return card;
        }

        private void UpdateOverviewHero(TelemetrySnapshot s)
        {
            if (_hCpuTemp == null) return;
            if (_hHeroStatus != null)
            {
                bool cpuHot = s.CpuTempAvailable && s.CpuTemp >= _settings.CpuWarn;
                bool cpuCrit = s.CpuTempAvailable && s.CpuTemp >= Math.Min(100, _settings.CpuWarn + 8);
                bool gpuHot = !double.IsNaN(s.GpuTemp) && s.GpuTemp >= _settings.GpuWarn;
                bool gpuCrit = !double.IsNaN(s.GpuTemp) && s.GpuTemp >= Math.Min(100, _settings.GpuWarn + 8);
                if (cpuCrit || gpuCrit) _hHeroStatus.Set("КРИТИЧЕСКИЙ НАГРЕВ", Palette.RedColor);
                else if (cpuHot || gpuHot) _hHeroStatus.Set("ПОВЫШЕННАЯ ТЕМПЕРАТУРА", Palette.AmberColor);
                else if (s.CpuTempAvailable) _hHeroStatus.Set("СИСТЕМА В НОРМЕ", Palette.GreenColor);
                else _hHeroStatus.Set("ОГРАНИЧЕННЫЙ МОНИТОРИНГ", Palette.AmberColor);
            }
            _hCpuTemp.Text = s.CpuTempAvailable ? Ui.FormatTemp(s.CpuTemp) : "—";
            _hCpuLoad.Text = Ui.FormatPercent(s.CpuLoad);
            _hCpuLoadBar.Value = s.CpuLoad / 100.0;
            _hCpuClock.Text = Ui.FormatGHz(s.CpuClockMHz);
            _hCpuPower.Text = double.IsNaN(s.CpuPowerW) ? "" : s.CpuPowerW.ToString("0.0", Palette.Ru) + " Вт";

            _hGpuTemp.Text = s.GpuAvailable ? Ui.FormatTemp(s.GpuTemp) : "—";
            _hGpuLoad.Text = s.GpuAvailable ? Ui.FormatPercent(s.GpuLoad) : "—";
            _hGpuLoadBar.Value = s.GpuAvailable ? s.GpuLoad / 100.0 : 0;
            _hGpuVram.Text = (s.GpuMemTotalMB > 0 && !double.IsNaN(s.GpuMemUsedMB)) ? string.Format(Palette.Ru, "{0:0.0}/{1:0.0} ГБ", s.GpuMemUsedMB / 1024.0, s.GpuMemTotalMB / 1024.0) : "—";

            _hRamPercent.Text = s.RamPercent.ToString("0", Palette.Ru) + "%";
            _hRamBar.Value = s.RamPercent / 100.0;
            _hRamUsed.Text = string.Format(Palette.Ru, "{0:0.0} / {1:0.0} ГБ", s.RamUsedGB, s.RamTotalGB);

            if (!string.IsNullOrEmpty(s.NetName))
            {
                _hNetDown.Text = Ui.FormatSpeedMBs(s.NetDownBytesSec);
                _hNetUp.Text = "↑ " + Ui.FormatSpeedMBs(s.NetUpBytesSec);
                _hNetState.Text = s.NetIPv4 + "  ·  " + (s.NetLinkGbps > 0 ? string.Format(Palette.Ru, "{0:0.##} Гбит/с", s.NetLinkGbps) : "ОНЛАЙН");
            }
            else
            {
                _hNetDown.Text = "—";
                _hNetUp.Text = "↑ —";
                _hNetState.Text = "Нет сети";
            }

            if (_ovProcRows != null)
            {
                for (int i = 0; i < _ovProcRows.Count; i++)
                {
                    ProcRowUi ui = _ovProcRows[i];
                    ui.CpuBar.FillColor = NeonPink;
                    ui.CpuBar.FillColor2 = NeonViolet;
                    ui.CpuBar.TrackColor = Color.FromArgb(44, 255, 255, 255);
                }
            }
            if (_ovProcCount != null)
            {
                string countText = string.Format(Palette.Ru, "{0} {1}", s.ProcessCount, RussianPlural(s.ProcessCount, "процесс", "процесса", "процессов"));
                _ovProcCount.Set(countText, NeonCyan);
            }
        }
    }
}
