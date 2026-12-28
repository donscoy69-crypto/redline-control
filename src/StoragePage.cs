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
        private class VolumeCardUi
        {
            public Border Root;
            public TextBlock Letter;
            public TextBlock Label;
            public TextBlock Model;
            public StatePill Tag;
            public ArcGauge Gauge;
            public TextBlock Total;
            public TextBlock Free;
            public TextBlock Temp;
            public TextBlock Health;
        }

        private class StoHealthUi
        {
            public Border Root;
            public TextBlock Model;
            public TextBlock Sub;
            public TextBlock Temp;
            public TextBlock HealthText;
            public TextBlock UsedText;
            public MeterBar HealthBar;
            public MeterBar UsedBar;
        }

        private readonly List<VolumeCardUi> _stoVolumeCards = new List<VolumeCardUi>();
        private readonly List<StoHealthUi> _stoHealthCells = new List<StoHealthUi>();
        private LineChart _stoChart;
        private TextBlock _stoReadNow;
        private TextBlock _stoWriteNow;
        private TextBlock _stoReadBig;
        private TextBlock _stoWriteBig;
        private MeterBar _stoActivityBar;
        private TextBlock _stoActivityText;
        private Border _stoBanner;
        private Grid _stoBannerIcon;
        private TextBlock _stoBannerText;

        private void BuildStoragePage()
        {
            Grid page = new Grid();
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(320) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(554) });

            Grid row1 = new Grid();
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(610) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(610) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            for (int i = 0; i < 3; i++)
            {
                VolumeCardUi ui = BuildVolumeCard();
                Grid.SetColumn(ui.Root, i == 0 ? 0 : (i == 1 ? 2 : 4));
                row1.Children.Add(ui.Root);
                _stoVolumeCards.Add(ui);
            }
            page.Children.Add(row1);

            Grid row2 = new Grid();
            row2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1040) });
            row2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            row2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border chart = BuildStorageChartCard();
            row2.Children.Add(chart);
            Border health = BuildStorageHealthCard();
            Grid.SetColumn(health, 2);
            row2.Children.Add(health);
            Grid.SetRow(row2, 2);
            page.Children.Add(row2);
            _pages["storage"] = page;
        }

        private VolumeCardUi BuildVolumeCard()
        {
            VolumeCardUi ui = new VolumeCardUi();
            Border card = Ui.Card(Palette.BlueColor, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 16);
            ui.Root = card;
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            Grid header = new Grid();
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Border tile = CreateIconTile("storage", Palette.BlueColor, 40, 20);
            header.Children.Add(tile);
            ui.Letter = Ui.Number("—", 25, Palette.Text);
            ui.Letter.Margin = new Thickness(11, 0, 0, 0);
            ui.Letter.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(ui.Letter, 1);
            header.Children.Add(ui.Letter);
            StackPanel titles = new StackPanel();
            titles.Margin = new Thickness(10, 0, 8, 0);
            titles.VerticalAlignment = VerticalAlignment.Center;
            ui.Label = Ui.Txt("—", 13.5, FontWeights.SemiBold, Palette.Text);
            titles.Children.Add(ui.Label);
            ui.Model = Ui.Txt("—", 10.7, FontWeights.Normal, Palette.Muted);
            ui.Model.Margin = new Thickness(0, 2, 0, 0);
            titles.Children.Add(ui.Model);
            Grid.SetColumn(titles, 2);
            header.Children.Add(titles);
            ui.Tag = new StatePill(9.6);
            ui.Tag.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(ui.Tag, 3);
            header.Children.Add(ui.Tag);
            inner.Children.Add(header);

            Grid body = new Grid();
            body.Margin = new Thickness(0, 6, 0, 0);
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(164) });
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetRow(body, 1);
            ui.Gauge = new ArcGauge();
            ui.Gauge.Width = 164;
            ui.Gauge.Height = 164;
            ui.Gauge.Unit = "%";
            ui.Gauge.Caption = "Занято";
            ui.Gauge.Value = double.NaN;
            ui.Gauge.AccentColor = Palette.BlueColor;
            ui.Gauge.VerticalAlignment = VerticalAlignment.Center;
            body.Children.Add(ui.Gauge);
            StackPanel stats = new StackPanel();
            stats.Margin = new Thickness(18, 6, 0, 0);
            Grid.SetColumn(stats, 1);
            Grid r1 = new Grid();
            r1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            r1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            StackPanel sTotal = BuildStoStat("ВСЕГО", out ui.Total);
            r1.Children.Add(sTotal);
            StackPanel sFree = BuildStoStat("СВОБОДНО", out ui.Free);
            Grid.SetColumn(sFree, 1);
            r1.Children.Add(sFree);
            stats.Children.Add(r1);
            Grid r2 = new Grid();
            r2.Margin = new Thickness(0, 20, 0, 0);
            r2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            r2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            StackPanel sTemp = BuildStoStat("ТЕМПЕРАТУРА", out ui.Temp);
            r2.Children.Add(sTemp);
            StackPanel sHealth = BuildStoStat("РЕСУРС", out ui.Health);
            Grid.SetColumn(sHealth, 1);
            r2.Children.Add(sHealth);
            stats.Children.Add(r2);
            body.Children.Add(stats);
            inner.Children.Add(body);
            card.Child = inner;
            return ui;
        }

        private StackPanel BuildStoStat(string label, out TextBlock value)
        {
            StackPanel sp = new StackPanel();
            TextBlock l = Ui.Txt(label, 9.4, FontWeights.SemiBold, Palette.Muted);
            sp.Children.Add(l);
            value = Ui.Number("—", 23.5, Palette.Text);
            value.Margin = new Thickness(0, 5, 0, 0);
            sp.Children.Add(value);
            return sp;
        }

        private Border BuildStorageChartCard()
        {
            Border card = Ui.Card(null, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 16);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            StackPanel legends = new StackPanel();
            legends.Orientation = Orientation.Horizontal;
            legends.VerticalAlignment = VerticalAlignment.Center;
            StackPanel l1 = CreateLegend(Palette.BlueColor, "Чтение", out _stoReadNow, 12.5);
            StackPanel l2 = CreateLegend(Palette.AmberColor, "Запись", out _stoWriteNow, 12.5);
            l2.Margin = new Thickness(18, 0, 0, 0);
            legends.Children.Add(l1);
            legends.Children.Add(l2);
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("activity", Palette.BlueColor, "Дисковый ввод-вывод", "Суммарно по физическим дискам · последние 90 секунд", out sub, legends));

            Grid metrics = new Grid();
            metrics.Margin = new Thickness(0, 8, 0, 0);
            metrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            metrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid readBlock = BuildIoBlock("arrowDown", "ЧТЕНИЕ С ДИСКОВ", Palette.BlueColor, out _stoReadBig);
            metrics.Children.Add(readBlock);
            Grid writeBlock = BuildIoBlock("arrowUp", "ЗАПИСЬ НА ДИСКИ", Palette.AmberColor, out _stoWriteBig);
            Grid.SetColumn(writeBlock, 1);
            metrics.Children.Add(writeBlock);
            Grid.SetRow(metrics, 1);
            inner.Children.Add(metrics);

            _stoChart = new LineChart();
            _stoChart.AutoMax = true;
            _stoChart.MinAutoMax = 0.1;
            _stoChart.ValueScale = 1.0 / 1048576.0;
            _stoChart.LabelFormat = "{0:0.0}";
            _stoChart.Margin = new Thickness(-2, 4, -2, 0);
            _stoChart.AddSeries("read", Palette.BlueColor, true, 2.2);
            _stoChart.AddSeries("write", Palette.AmberColor, false, 1.9);
            Grid.SetRow(_stoChart, 2);
            inner.Children.Add(_stoChart);

            Grid activity = new Grid();
            activity.Margin = new Thickness(0, 6, 0, 0);
            activity.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            activity.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            activity.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            TextBlock al = Ui.Txt("АКТИВНОСТЬ ДИСКОВ", 9.8, FontWeights.SemiBold, Palette.Muted);
            al.VerticalAlignment = VerticalAlignment.Center;
            activity.Children.Add(al);
            _stoActivityBar = new MeterBar();
            _stoActivityBar.Height = 6;
            _stoActivityBar.Margin = new Thickness(14, 0, 14, 0);
            _stoActivityBar.VerticalAlignment = VerticalAlignment.Center;
            _stoActivityBar.FillColor = Palette.BlueColor;
            Grid.SetColumn(_stoActivityBar, 1);
            activity.Children.Add(_stoActivityBar);
            _stoActivityText = Ui.Number("—", 16, Palette.Text);
            _stoActivityText.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_stoActivityText, 2);
            activity.Children.Add(_stoActivityText);
            Grid.SetRow(activity, 3);
            inner.Children.Add(activity);
            card.Child = inner;
            return card;
        }

        private Grid BuildIoBlock(string icon, string label, Color color, out TextBlock value)
        {
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border badge = new Border();
            badge.Width = 38;
            badge.Height = 38;
            badge.CornerRadius = new CornerRadius(11);
            badge.Background = Palette.A(color, 28);
            badge.BorderBrush = Palette.A(color, 70);
            badge.BorderThickness = new Thickness(1);
            badge.VerticalAlignment = VerticalAlignment.Center;
            Grid bg = new Grid();
            bg.Children.Add(Ui.Icon(icon, 18, color));
            badge.Child = bg;
            g.Children.Add(badge);
            StackPanel sp = new StackPanel();
            sp.Margin = new Thickness(11, 0, 0, 0);
            Grid.SetColumn(sp, 1);
            TextBlock l = Ui.Txt(label, 9.6, FontWeights.SemiBold, Palette.Muted);
            sp.Children.Add(l);
            value = Ui.Number("—", 29, Palette.Text);
            value.Margin = new Thickness(0, 3, 0, 0);
            sp.Children.Add(value);
            g.Children.Add(sp);
            return g;
        }

        private Border BuildStorageHealthCard()
        {
            Border card = Ui.Card(Palette.GreenColor, 18, 0);
            card.Padding = new Thickness(20, 18, 20, 16);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("shield", Palette.GreenColor, "Здоровье и обслуживание", "Ресурс, температура и свободное место", out sub));
            StackPanel body = new StackPanel();
            body.Margin = new Thickness(0, 10, 0, 0);
            Grid.SetRow(body, 1);
            for (int i = 0; i < 3; i++)
            {
                StoHealthUi ui;
                body.Children.Add(BuildStorageHealthRow(out ui));
            }
            _stoBanner = new Border();
            _stoBanner.CornerRadius = new CornerRadius(12);
            _stoBanner.BorderThickness = new Thickness(1);
            _stoBanner.Padding = new Thickness(12, 9, 12, 10);
            _stoBanner.Margin = new Thickness(0, 4, 0, 0);
            StackPanel bannerContent = new StackPanel();
            bannerContent.Orientation = Orientation.Horizontal;
            _stoBannerIcon = new Grid();
            _stoBannerIcon.Width = 18;
            _stoBannerIcon.Height = 18;
            _stoBannerIcon.VerticalAlignment = VerticalAlignment.Top;
            _stoBannerIcon.Margin = new Thickness(0, 1, 0, 0);
            bannerContent.Children.Add(_stoBannerIcon);
            _stoBannerText = Ui.Txt("Анализ накопителей…", 11.6, FontWeights.Normal, Palette.Muted);
            _stoBannerText.Margin = new Thickness(9, 0, 0, 0);
            _stoBannerText.TextWrapping = TextWrapping.Wrap;
            _stoBannerText.LineHeight = 17;
            bannerContent.Children.Add(_stoBannerText);
            _stoBanner.Child = bannerContent;
            body.Children.Add(_stoBanner);
            StackPanel buttons = new StackPanel();
            buttons.Orientation = Orientation.Horizontal;
            buttons.Margin = new Thickness(0, 12, 0, 0);
            RButton b1 = Ui.Button("Мой компьютер", "folder", delegate { LaunchTool("explorer"); }, false, false, false, 38, 12);
            buttons.Children.Add(b1);
            RButton b2 = Ui.Button("Очистка диска", "storage", delegate { LaunchTool("cleanmgr"); }, false, false, false, 38, 12);
            b2.Margin = new Thickness(8, 0, 0, 0);
            buttons.Children.Add(b2);
            RButton b3 = Ui.Button("Управление дисками", "control", delegate { LaunchTool("diskmgmt"); }, false, false, true, 38, 12);
            b3.Margin = new Thickness(8, 0, 0, 0);
            buttons.Children.Add(b3);
            body.Children.Add(buttons);
            inner.Children.Add(body);
            card.Child = inner;
            return card;
        }

        private Border BuildStorageHealthRow(out StoHealthUi ui)
        {
            ui = new StoHealthUi();
            Border root = new Border();
            root.CornerRadius = new CornerRadius(13);
            root.Background = Palette.A(255, 255, 255, 8);
            root.BorderBrush = Palette.A(255, 255, 255, 14);
            root.BorderThickness = new Thickness(1);
            root.Padding = new Thickness(12, 9, 13, 10);
            root.Margin = new Thickness(0, 0, 0, 8);
            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Border tile = CreateIconTile("storage", Palette.BlueColor, 34, 17);
            tile.CornerRadius = new CornerRadius(10);
            g.Children.Add(tile);
            StackPanel titles = new StackPanel();
            titles.Margin = new Thickness(10, 0, 8, 0);
            titles.VerticalAlignment = VerticalAlignment.Center;
            ui.Model = Ui.Txt("—", 12.8, FontWeights.SemiBold, Palette.Text);
            titles.Children.Add(ui.Model);
            ui.Sub = Ui.Txt("—", 10.6, FontWeights.Normal, Palette.Muted);
            ui.Sub.Margin = new Thickness(0, 2, 0, 0);
            titles.Children.Add(ui.Sub);
            Grid.SetColumn(titles, 1);
            g.Children.Add(titles);
            ui.Temp = Ui.Number("—", 21, Palette.Text);
            ui.Temp.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(ui.Temp, 2);
            g.Children.Add(ui.Temp);
            Grid bars = new Grid();
            bars.Margin = new Thickness(44, 8, 0, 0);
            bars.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bars.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
            bars.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetColumnSpan(bars, 3);
            Grid.SetRow(bars, 1);
            StackPanel hp = new StackPanel();
            ui.HealthText = Ui.Txt("Ресурс —", 9.8, FontWeights.SemiBold, Palette.Muted);
            hp.Children.Add(ui.HealthText);
            ui.HealthBar = new MeterBar();
            ui.HealthBar.Height = 5;
            ui.HealthBar.Margin = new Thickness(0, 4, 0, 0);
            ui.HealthBar.FillColor = Palette.TealColor;
            hp.Children.Add(ui.HealthBar);
            bars.Children.Add(hp);
            StackPanel up = new StackPanel();
            Grid.SetColumn(up, 2);
            ui.UsedText = Ui.Txt("Занято —", 9.8, FontWeights.SemiBold, Palette.Muted);
            up.Children.Add(ui.UsedText);
            ui.UsedBar = new MeterBar();
            ui.UsedBar.Height = 5;
            ui.UsedBar.Margin = new Thickness(0, 4, 0, 0);
            ui.UsedBar.FillColor = Palette.BlueColor;
            up.Children.Add(ui.UsedBar);
            bars.Children.Add(up);
            g.Children.Add(bars);
            root.Child = g;
            ui.Root = root;
            _stoHealthCells.Add(ui);
            return root;
        }

        private void UpdateStorage(TelemetrySnapshot s)
        {
            for (int i = 0; i < _stoVolumeCards.Count; i++)
            {
                VolumeCardUi ui = _stoVolumeCards[i];
                if (i < s.Disks.Count)
                {
                    DiskVolumeInfo d = s.Disks[i];
                    ui.Root.Visibility = Visibility.Visible;
                    ui.Letter.Text = d.Letter;
                    ui.Label.Text = d.Label;
                    ui.Model.Text = d.Model;
                    ui.Gauge.Value = d.UsedPercent;
                    Color c = d.UsedPercent >= 95 ? Palette.RedColor : (d.UsedPercent >= 90 ? Palette.AmberColor : (d.UsedPercent >= 80 ? Palette.AmberColor : Palette.BlueColor));
                    ui.Gauge.AccentColor = c;
                    ui.Total.Text = Ui.FormatGB(d.TotalGB);
                    ui.Free.Text = Ui.FormatGB(d.FreeGB);
                    ui.Free.Foreground = Palette.B(d.FreeGB / d.TotalGB < 0.1 ? Palette.RedColor : (d.FreeGB / d.TotalGB < 0.2 ? Palette.AmberColor : Palette.GreenColor));
                    ui.Temp.Text = Ui.FormatTemp(d.TemperatureC);
                    ui.Temp.Foreground = Palette.B(Ui.TempColor(d.TemperatureC, 55, 65));
                    ui.Health.Text = double.IsNaN(d.HealthPercent) ? "—" : d.HealthPercent.ToString("0", Palette.Ru) + "%";
                    ui.Health.Foreground = Palette.B(double.IsNaN(d.HealthPercent) ? Palette.DimColor : (d.HealthPercent >= 80 ? Palette.GreenColor : (d.HealthPercent >= 50 ? Palette.AmberColor : Palette.RedColor)));
                    ui.Tag.Set(string.IsNullOrEmpty(d.MediaType) ? "НАКОПИТЕЛЬ" : d.MediaType.ToUpper(Palette.Ru), d.IsSystem ? Palette.BlueColor : Palette.MutedColor);
                    ToolTipService.SetToolTip(ui.Root, string.Format(Palette.Ru, "{0} {1}\n{2}\nСвободно {3:0.0} ГБ из {4:0.0} ГБ ({5:0}%)", d.Letter, d.Label, d.Model, d.FreeGB, d.TotalGB, 100 - d.UsedPercent));
                }
                else ui.Root.Visibility = Visibility.Collapsed;
            }

            for (int i = 0; i < _stoHealthCells.Count; i++)
            {
                StoHealthUi ui = _stoHealthCells[i];
                if (i < s.Disks.Count)
                {
                    DiskVolumeInfo d = s.Disks[i];
                    ui.Root.Visibility = Visibility.Visible;
                    ui.Model.Text = d.Model;
                    ui.Sub.Text = d.Letter + "  ·  " + (d.IsSystem ? "Системный" : d.Label) + (string.IsNullOrEmpty(d.MediaType) ? "" : "  ·  " + d.MediaType);
                    ui.Temp.Text = Ui.FormatTemp(d.TemperatureC);
                    ui.Temp.Foreground = Palette.B(Ui.TempColor(d.TemperatureC, 55, 65));
                    if (double.IsNaN(d.HealthPercent))
                    {
                        ui.HealthText.Text = "Ресурс — (нет SMART)";
                        ui.HealthBar.Value = 0;
                    }
                    else
                    {
                        ui.HealthText.Text = string.Format(Palette.Ru, "Ресурс {0:0}%", d.HealthPercent);
                        ui.HealthBar.Value = d.HealthPercent / 100.0;
                        ui.HealthBar.FillColor = d.HealthPercent >= 80 ? Palette.TealColor : (d.HealthPercent >= 50 ? Palette.AmberColor : Palette.RedColor);
                    }
                    ui.UsedText.Text = string.Format(Palette.Ru, "Занято {0:0}%  ·  {1:0.0} ГБ свободно", d.UsedPercent, d.FreeGB);
                    ui.UsedBar.Value = d.UsedPercent / 100.0;
                    ui.UsedBar.FillColor = d.UsedPercent >= 90 ? Palette.AmberColor : Palette.BlueColor;
                    ToolTipService.SetToolTip(ui.Root, d.Model + "\n" + string.Format(Palette.Ru, "Всего {0:0.0} ГБ · занято {1:0.0} ГБ · свободно {2:0.0} ГБ", d.TotalGB, d.UsedGB, d.FreeGB));
                }
                else ui.Root.Visibility = Visibility.Collapsed;
            }
            // Show one placeholder row if Windows did not report any volumes.
            if (s.Disks.Count == 0 && _stoHealthCells.Count > 0)
            {
                _stoHealthCells[0].Root.Visibility = Visibility.Visible;
                _stoHealthCells[0].Model.Text = "Логические тома не найдены";
                _stoHealthCells[0].Sub.Text = "Проверьте права доступа";
                _stoHealthCells[0].Temp.Text = "—";
            }

            _stoChart.SetValues(0, s.HistDiskRead);
            _stoChart.SetValues(1, s.HistDiskWrite);
            _stoReadNow.Text = Ui.FormatSpeedMBs(s.DiskReadBytesSec);
            _stoWriteNow.Text = Ui.FormatSpeedMBs(s.DiskWriteBytesSec);
            _stoReadBig.Text = Ui.FormatSpeedMBs(s.DiskReadBytesSec);
            _stoWriteBig.Text = Ui.FormatSpeedMBs(s.DiskWriteBytesSec);
            _stoActivityBar.Value = s.DiskActivePercent / 100.0;
            _stoActivityText.Text = Ui.FormatPercent(s.DiskActivePercent);
            _stoActivityText.Foreground = s.DiskActivePercent > 85 ? Palette.Amber : Palette.Text;

            // Health summary banner
            List<string> warnings = new List<string>();
            bool critical = false;
            foreach (DiskVolumeInfo d in s.Disks)
            {
                if (d.UsedPercent >= 90)
                    warnings.Add(string.Format(Palette.Ru, "{0} {1} заполнен на {2:0}% — свободно {3:0.0} ГБ.", d.IsSystem ? "Системный диск" : "Диск", d.Letter, d.UsedPercent, d.FreeGB));
                if (!double.IsNaN(d.TemperatureC) && d.TemperatureC >= 60)
                {
                    warnings.Add(string.Format(Palette.Ru, "Накопитель {0} нагрелся до {1:0}°C.", d.Letter, d.TemperatureC));
                    if (d.TemperatureC >= 68) critical = true;
                }
                if (!double.IsNaN(d.HealthPercent) && d.HealthPercent < 20)
                {
                    warnings.Add(string.Format(Palette.Ru, "Остаточный ресурс {0} — {1:0}%. Сделайте резервную копию.", d.Letter, d.HealthPercent));
                    critical = true;
                }
            }
            Color col;
            string icon;
            string msg;
            if (warnings.Count > 0)
            {
                col = critical ? Palette.RedColor : Palette.AmberColor;
                icon = "warning";
                msg = string.Join(" ", warnings.ToArray());
                if (!critical) msg += " Рекомендуется освободить место или проверить охлаждение.";
            }
            else
            {
                col = Palette.GreenColor;
                icon = "shield";
                msg = "Накопители работают в штатном режиме. Запас свободного места и температуры в норме.";
            }
            _stoBanner.Background = Palette.A(col, 22);
            _stoBanner.BorderBrush = Palette.A(col, 76);
            _stoBannerIcon.Children.Clear();
            _stoBannerIcon.Children.Add(Ui.Icon(icon, 16, col));
            _stoBannerText.Text = msg;
            _stoBannerText.Foreground = Palette.B(Palette.Mix(col, Colors.White, 0.42));
        }
    }
}
