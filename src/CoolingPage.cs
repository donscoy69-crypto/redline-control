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
        private class CoolDriveUi
        {
            public Border Root;
            public TextBlock Letter;
            public TextBlock Model;
            public TextBlock Meta;
            public TextBlock Temp;
            public TextBlock HealthText;
            public MeterBar HealthBar;
        }

        private class ListRowUi
        {
            public Border Root;
            public TextBlock Name;
            public TextBlock Value;
        }

        private class CoreUi
        {
            public Border Root;
            public TextBlock Name;
            public TextBlock Temp;
            public MeterBar Bar;
        }

        private class FanRowUi
        {
            public Border Root;
            public TextBlock Name;
            public TextBlock Rpm;
            public TextBlock Control;
            public MeterBar Bar;
        }

        private ArcGauge _coolCpuGauge;
        private ArcGauge _coolGpuGauge;
        private StatePill _coolCpuState;
        private StatePill _coolGpuState;
        private TextBlock _coolCpuSub;
        private TextBlock _coolGpuSub;
        private TextBlock _coolCpuPeak;
        private TextBlock _coolCpuCoreAvg;
        private TextBlock _coolCpuCoreMax;
        private TextBlock _coolCpuHint;
        private TextBlock _coolGpuHot;
        private TextBlock _coolGpuPeak;
        private TextBlock _coolGpuClock;
        private TextBlock _coolGpuHint;
        private readonly List<CoolDriveUi> _coolDriveCells = new List<CoolDriveUi>();
        private LineChart _coolChart;
        private TextBlock _coolChartCpuNow;
        private TextBlock _coolChartGpuNow;
        private readonly List<ListRowUi> _coolBoardRows = new List<ListRowUi>();
        private readonly List<CoreUi> _coolCoreCells = new List<CoreUi>();
        private TextBlock _coolCoresSub;
        private readonly List<FanRowUi> _coolFanRows = new List<FanRowUi>();
        private readonly List<ListRowUi> _coolVoltRows = new List<ListRowUi>();

        private void BuildCoolingPage()
        {
            Grid page = new Grid();
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(260) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(280) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(316) });

            Grid row1 = new Grid();
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(620) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(620) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border cpu = BuildCoolCpuCard();
            row1.Children.Add(cpu);
            Border gpu = BuildCoolGpuCard();
            Grid.SetColumn(gpu, 2);
            row1.Children.Add(gpu);
            Border drives = BuildCoolDrivesCard();
            Grid.SetColumn(drives, 4);
            row1.Children.Add(drives);
            Grid.SetRow(row1, 0);
            page.Children.Add(row1);

            Grid row2 = new Grid();
            row2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1248) });
            row2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            row2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border chart = BuildCoolChartCard();
            row2.Children.Add(chart);
            Border board = BuildCoolBoardCard();
            Grid.SetColumn(board, 2);
            row2.Children.Add(board);
            Grid.SetRow(row2, 2);
            page.Children.Add(row2);

            Grid row3 = new Grid();
            row3.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(742) });
            row3.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            row3.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(558) });
            row3.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            row3.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border cores = BuildCoolCoresCard();
            row3.Children.Add(cores);
            Border fans = BuildCoolFansCard();
            Grid.SetColumn(fans, 2);
            row3.Children.Add(fans);
            Border volts = BuildCoolVoltagesCard();
            Grid.SetColumn(volts, 4);
            row3.Children.Add(volts);
            Grid.SetRow(row3, 4);
            page.Children.Add(row3);
            _pages["cooling"] = page;
        }

        private Border BuildCoolCpuCard()
        {
            Border card = Ui.Card(Palette.AccentColor, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 14);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _coolCpuState = new StatePill(11);
            inner.Children.Add(CreateCardHeader("cooling", Palette.AccentColor, "Температура процессора", "—", out _coolCpuSub, _coolCpuState));
            Grid body = new Grid();
            body.Margin = new Thickness(0, 4, 0, 0);
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(196) });
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetRow(body, 1);
            _coolCpuGauge = new ArcGauge();
            _coolCpuGauge.Width = 196;
            _coolCpuGauge.Height = 196;
            _coolCpuGauge.Unit = "°C";
            _coolCpuGauge.Caption = "Пакет CPU";
            _coolCpuGauge.AccentColor = Palette.AccentColor;
            _coolCpuGauge.Value = double.NaN;
            _coolCpuGauge.VerticalAlignment = VerticalAlignment.Center;
            body.Children.Add(_coolCpuGauge);
            StackPanel right = new StackPanel();
            right.Margin = new Thickness(18, 2, 0, 0);
            Grid.SetColumn(right, 1);
            right.Children.Add(BuildDetailMetric("Пик сессии", out _coolCpuPeak, Palette.Text));
            right.Children.Add(BuildDetailMetric("Среднее по ядрам", out _coolCpuCoreAvg, Palette.Text));
            right.Children.Add(BuildDetailMetric("Максимум ядра", out _coolCpuCoreMax, Palette.Text));
            _coolCpuHint = Ui.Txt("—", 11, FontWeights.Normal, Palette.Dim);
            _coolCpuHint.Margin = new Thickness(0, 6, 0, 0);
            right.Children.Add(_coolCpuHint);
            body.Children.Add(right);
            inner.Children.Add(body);
            card.Child = inner;
            return card;
        }

        private Grid BuildDetailMetric(string label, out TextBlock value, Brush color)
        {
            Grid g = new Grid();
            g.Margin = new Thickness(0, 0, 0, 11);
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            TextBlock l = Ui.Txt(label, 12.2, FontWeights.Normal, Palette.Muted);
            l.VerticalAlignment = VerticalAlignment.Center;
            g.Children.Add(l);
            value = Ui.Number("—", 22, color);
            value.HorizontalAlignment = HorizontalAlignment.Right;
            value.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(value, 1);
            g.Children.Add(value);
            return g;
        }

        private Border BuildCoolGpuCard()
        {
            Border card = Ui.Card(Palette.AmberColor, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 14);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _coolGpuState = new StatePill(11);
            inner.Children.Add(CreateCardHeader("gpu", Palette.AmberColor, "Температура видеокарты", "—", out _coolGpuSub, _coolGpuState));
            Grid body = new Grid();
            body.Margin = new Thickness(0, 4, 0, 0);
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(196) });
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetRow(body, 1);
            _coolGpuGauge = new ArcGauge();
            _coolGpuGauge.Width = 196;
            _coolGpuGauge.Height = 196;
            _coolGpuGauge.Unit = "°C";
            _coolGpuGauge.Caption = "Ядро GPU";
            _coolGpuGauge.AccentColor = Palette.AmberColor;
            _coolGpuGauge.Value = double.NaN;
            _coolGpuGauge.VerticalAlignment = VerticalAlignment.Center;
            body.Children.Add(_coolGpuGauge);
            StackPanel right = new StackPanel();
            right.Margin = new Thickness(18, 2, 0, 0);
            Grid.SetColumn(right, 1);
            right.Children.Add(BuildDetailMetric("Hotspot", out _coolGpuHot, Palette.Text));
            right.Children.Add(BuildDetailMetric("Пик сессии", out _coolGpuPeak, Palette.Text));
            right.Children.Add(BuildDetailMetric("Частота ядра", out _coolGpuClock, Palette.Text));
            _coolGpuHint = Ui.Txt("—", 11, FontWeights.Normal, Palette.Dim);
            _coolGpuHint.Margin = new Thickness(0, 6, 0, 0);
            right.Children.Add(_coolGpuHint);
            body.Children.Add(right);
            inner.Children.Add(body);
            card.Child = inner;
            return card;
        }

        private Border BuildCoolDrivesCard()
        {
            Border card = Ui.Card(Palette.BlueColor, 18, 0);
            card.Padding = new Thickness(20, 18, 20, 14);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("storage", Palette.BlueColor, "Накопители", "Температура и остаточный ресурс", out sub));
            StackPanel rows = new StackPanel();
            rows.Margin = new Thickness(0, 9, 0, 0);
            Grid.SetRow(rows, 1);
            for (int i = 0; i < 3; i++)
            {
                CoolDriveUi ui = new CoolDriveUi();
                Border root = new Border();
                root.CornerRadius = new CornerRadius(12);
                root.Background = Palette.A(255, 255, 255, 8);
                root.BorderBrush = Palette.A(255, 255, 255, 14);
                root.BorderThickness = new Thickness(1);
                root.Padding = new Thickness(10, 7, 11, 7);
                root.Margin = new Thickness(0, 0, 0, 7);
                root.Height = 54;
                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
                Border letter = new Border();
                letter.Width = 36;
                letter.Height = 36;
                letter.CornerRadius = new CornerRadius(10);
                letter.Background = Palette.A(Palette.BlueColor, 26);
                letter.BorderBrush = Palette.A(Palette.BlueColor, 66);
                letter.BorderThickness = new Thickness(1);
                letter.VerticalAlignment = VerticalAlignment.Center;
                ui.Letter = Ui.Txt("—", 13.0, FontWeights.SemiBold, Palette.Blue, "Bahnschrift");
                ui.Letter.HorizontalAlignment = HorizontalAlignment.Center;
                ui.Letter.VerticalAlignment = VerticalAlignment.Center;
                letter.Child = ui.Letter;
                g.Children.Add(letter);
                StackPanel mid = new StackPanel();
                mid.Margin = new Thickness(10, 0, 8, 0);
                mid.VerticalAlignment = VerticalAlignment.Center;
                ui.Model = Ui.Txt("—", 12.2, FontWeights.SemiBold, Palette.Text);
                mid.Children.Add(ui.Model);
                ui.Meta = Ui.Txt("—", 10.3, FontWeights.Normal, Palette.Muted);
                ui.Meta.Margin = new Thickness(0, 2, 0, 0);
                mid.Children.Add(ui.Meta);
                Grid.SetColumn(mid, 1);
                g.Children.Add(mid);
                StackPanel right = new StackPanel();
                right.Width = 110;
                right.HorizontalAlignment = HorizontalAlignment.Right;
                right.VerticalAlignment = VerticalAlignment.Center;
                ui.Temp = Ui.Number("—", 18.5, Palette.Text);
                ui.Temp.HorizontalAlignment = HorizontalAlignment.Right;
                right.Children.Add(ui.Temp);
                ui.HealthText = Ui.Txt("—", 9.2, FontWeights.Normal, Palette.Muted);
                ui.HealthText.HorizontalAlignment = HorizontalAlignment.Right;
                ui.HealthText.Margin = new Thickness(0, 1, 0, 0);
                right.Children.Add(ui.HealthText);
                ui.HealthBar = new MeterBar();
                ui.HealthBar.Height = 4;
                ui.HealthBar.HorizontalAlignment = HorizontalAlignment.Stretch;
                ui.HealthBar.Margin = new Thickness(0, 3, 0, 0);
                ui.HealthBar.FillColor = Palette.BlueColor;
                right.Children.Add(ui.HealthBar);
                Grid.SetColumn(right, 2);
                g.Children.Add(right);
                root.Child = g;
                ui.Root = root;
                rows.Children.Add(root);
                _coolDriveCells.Add(ui);
            }
            inner.Children.Add(rows);
            card.Child = inner;
            return card;
        }

        private Border BuildCoolChartCard()
        {
            Border card = Ui.Card(null, 18, 0);
            card.Padding = new Thickness(20, 16, 20, 12);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            StackPanel legends = new StackPanel();
            legends.Orientation = Orientation.Horizontal;
            legends.VerticalAlignment = VerticalAlignment.Center;
            StackPanel l1 = CreateLegend(Palette.AccentColor, "Пакет CPU", out _coolChartCpuNow, 12.5);
            StackPanel l2 = CreateLegend(Palette.AmberColor, "Ядро GPU", out _coolChartGpuNow, 12.5);
            l2.Margin = new Thickness(18, 0, 0, 0);
            legends.Children.Add(l1);
            legends.Children.Add(l2);
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("activity", Palette.AccentColor, "История температур", "Пакет CPU и ядро GPU · последние 90 секунд", out sub, legends));
            _coolChart = new LineChart();
            _coolChart.Min = 20;
            _coolChart.Max = 100;
            _coolChart.LabelFormat = "{0:0}°";
            _coolChart.Margin = new Thickness(-2, 6, -2, 0);
            _coolChart.AddSeries("CPU", Palette.AccentColor, true, 2.2);
            _coolChart.AddSeries("GPU", Palette.AmberColor, false, 1.9);
            Grid.SetRow(_coolChart, 1);
            inner.Children.Add(_coolChart);
            card.Child = inner;
            return card;
        }

        private Border BuildCoolBoardCard()
        {
            Border card = Ui.Card(Palette.VioletColor, 18, 0);
            card.Padding = new Thickness(20, 18, 20, 12);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("devices", Palette.VioletColor, "Датчики платы", "Super I/O · температуры в °C", out sub));
            StackPanel rows = new StackPanel();
            rows.Margin = new Thickness(0, 7, 0, 0);
            Grid.SetRow(rows, 1);
            for (int i = 0; i < 6; i++)
            {
                ListRowUi ui;
                rows.Children.Add(BuildTempListRow(out ui, _coolBoardRows));
            }
            inner.Children.Add(rows);
            card.Child = inner;
            return card;
        }

        private Border BuildTempListRow(out ListRowUi ui, List<ListRowUi> list)
        {
            ui = new ListRowUi();
            Border row = new Border();
            row.Height = 30;
            row.BorderBrush = Palette.A(255, 255, 255, 9);
            row.BorderThickness = new Thickness(0, 0, 0, 1);
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            ui.Name = Ui.Txt("—", 12.2, FontWeights.Normal, Palette.Muted);
            ui.Name.VerticalAlignment = VerticalAlignment.Center;
            g.Children.Add(ui.Name);
            ui.Value = Ui.Number("—", 17, Palette.Text);
            ui.Value.VerticalAlignment = VerticalAlignment.Center;
            ui.Value.HorizontalAlignment = HorizontalAlignment.Right;
            Grid.SetColumn(ui.Value, 1);
            g.Children.Add(ui.Value);
            row.Child = g;
            ui.Root = row;
            list.Add(ui);
            return row;
        }

        private Border BuildCoolCoresCard()
        {
            Border card = Ui.Card(Palette.AccentColor, 18, 0);
            card.Padding = new Thickness(20, 18, 20, 12);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            inner.Children.Add(CreateCardHeader("system", Palette.AccentColor, "Температуры ядер", "—", out _coolCoresSub));
            Grid grid = new Grid();
            grid.Margin = new Thickness(0, 8, 0, 0);
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            for (int r = 0; r < 6; r++) grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(38) });
            for (int i = 0; i < 12; i++)
            {
                CoreUi ui = new CoreUi();
                Border cell = new Border();
                cell.CornerRadius = new CornerRadius(10);
                cell.Background = Palette.A(255, 255, 255, 7);
                cell.BorderBrush = Palette.A(255, 255, 255, 12);
                cell.BorderThickness = new Thickness(1);
                cell.Padding = new Thickness(10, 5, 10, 6);
                cell.Margin = new Thickness(0, 0, 0, 5);
                Grid g = new Grid();
                g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                Grid top = new Grid();
                top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                ui.Name = Ui.Txt("Ядро " + (i + 1).ToString(Palette.Ru), 11.2, FontWeights.Normal, Palette.Muted);
                top.Children.Add(ui.Name);
                ui.Temp = Ui.Txt("—", 11.8, FontWeights.SemiBold, Palette.Text, "Bahnschrift");
                ui.Temp.HorizontalAlignment = HorizontalAlignment.Right;
                Grid.SetColumn(ui.Temp, 1);
                top.Children.Add(ui.Temp);
                g.Children.Add(top);
                ui.Bar = new MeterBar();
                ui.Bar.Height = 4;
                ui.Bar.Margin = new Thickness(0, 4, 0, 0);
                ui.Bar.FillColor = Palette.GreenColor;
                Grid.SetRow(ui.Bar, 1);
                g.Children.Add(ui.Bar);
                cell.Child = g;
                ui.Root = cell;
                int col = i / 6;
                int row = i % 6;
                Grid.SetColumn(cell, col == 0 ? 0 : 2);
                Grid.SetRow(cell, row);
                grid.Children.Add(cell);
                _coolCoreCells.Add(ui);
            }
            Grid.SetRow(grid, 1);
            inner.Children.Add(grid);
            card.Child = inner;
            return card;
        }

        private Border BuildCoolFansCard()
        {
            Border card = Ui.Card(Palette.TealColor, 18, 0);
            card.Padding = new Thickness(20, 18, 20, 12);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("cooling", Palette.TealColor, "Вентиляторы и ШИМ", "Обороты и выходной ШИМ Super I/O", out sub));
            Grid colHead = new Grid();
            colHead.Margin = new Thickness(0, 8, 0, 2);
            colHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(125) });
            colHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            colHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(44) });
            colHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(72) });
            AddColumnTitle(colHead, "ВЕНТИЛЯТОР", 0, HorizontalAlignment.Left);
            AddColumnTitle(colHead, "ШИМ", 2, HorizontalAlignment.Right);
            AddColumnTitle(colHead, "ОБ/МИН", 3, HorizontalAlignment.Right);
            Grid.SetRow(colHead, 1);
            inner.Children.Add(colHead);
            StackPanel rows = new StackPanel();
            rows.Margin = new Thickness(0, 1, 0, 0);
            Grid.SetRow(rows, 2);
            for (int i = 0; i < 7; i++)
            {
                FanRowUi ui;
                rows.Children.Add(BuildFanRow(out ui, _coolFanRows));
            }
            inner.Children.Add(rows);
            card.Child = inner;
            return card;
        }

        private Border BuildFanRow(out FanRowUi ui, List<FanRowUi> list)
        {
            ui = new FanRowUi();
            Border row = new Border();
            row.Height = 29;
            row.BorderBrush = Palette.A(255, 255, 255, 8);
            row.BorderThickness = new Thickness(0, 0, 0, 1);
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(125) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(44) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(72) });
            ui.Name = Ui.Txt("—", 11.6, FontWeights.Normal, Palette.Muted);
            ui.Name.VerticalAlignment = VerticalAlignment.Center;
            g.Children.Add(ui.Name);
            ui.Bar = new MeterBar();
            ui.Bar.Height = 4;
            ui.Bar.Margin = new Thickness(8, 0, 10, 0);
            ui.Bar.VerticalAlignment = VerticalAlignment.Center;
            ui.Bar.FillColor = Palette.TealColor;
            Grid.SetColumn(ui.Bar, 1);
            g.Children.Add(ui.Bar);
            ui.Control = Ui.Txt("—", 11.0, FontWeights.Normal, Palette.Muted, "Bahnschrift");
            ui.Control.TextAlignment = TextAlignment.Right;
            ui.Control.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(ui.Control, 2);
            g.Children.Add(ui.Control);
            ui.Rpm = Ui.Txt("—", 11.6, FontWeights.SemiBold, Palette.Text, "Bahnschrift");
            ui.Rpm.TextAlignment = TextAlignment.Right;
            ui.Rpm.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(ui.Rpm, 3);
            g.Children.Add(ui.Rpm);
            row.Child = g;
            ui.Root = row;
            list.Add(ui);
            return row;
        }

        private Border BuildCoolVoltagesCard()
        {
            Border card = Ui.Card(Palette.AmberColor, 18, 0);
            card.Padding = new Thickness(20, 18, 20, 12);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("bolt", Palette.AmberColor, "Напряжения", "CPU, видеокарта и материнская плата", out sub));
            StackPanel rows = new StackPanel();
            rows.Margin = new Thickness(0, 8, 0, 0);
            Grid.SetRow(rows, 1);
            for (int i = 0; i < 8; i++)
            {
                ListRowUi ui;
                rows.Children.Add(BuildTempListRow(out ui, _coolVoltRows));
            }
            inner.Children.Add(rows);
            card.Child = inner;
            return card;
        }

        private void UpdateCooling(TelemetrySnapshot s)
        {
            double cpuCrit = Math.Min(100, _settings.CpuWarn + 8);
            double gpuCrit = Math.Min(100, _settings.GpuWarn + 8);
            _coolCpuGauge.Value = s.CpuTempAvailable ? s.CpuTemp : double.NaN;
            _coolCpuSub.Text = string.Format("{0}  ·  {1} ядер / {2} потоков", s.CpuName, s.CpuCores, s.CpuThreads);
            _coolCpuPeak.Text = Ui.FormatTemp(s.PeakCpuTemp);
            _coolCpuCoreAvg.Text = Ui.FormatTemp(s.CpuCoreAvg);
            _coolCpuCoreMax.Text = Ui.FormatTemp(s.CpuCoreMax);
            _coolCpuHint.Text = string.Format(Palette.Ru, "Порог предупреждения: {0:0}°C  ·  критический: {1:0}°C", _settings.CpuWarn, cpuCrit);
            if (!s.CpuTempAvailable) _coolCpuState.Set("НЕТ ДАТЧИКА", Palette.DimColor);
            else if (s.CpuTemp >= cpuCrit) _coolCpuState.Set("ПЕРЕГРЕВ", Palette.RedColor);
            else if (s.CpuTemp >= _settings.CpuWarn) _coolCpuState.Set("ВНИМАНИЕ", Palette.AmberColor);
            else _coolCpuState.Set("НОРМА", Palette.GreenColor);

            _coolGpuGauge.Value = s.GpuAvailable ? s.GpuTemp : double.NaN;
            _coolGpuSub.Text = s.GpuAvailable ? s.GpuName + "  ·  " + (s.GpuMemTotalMB > 0 ? string.Format(Palette.Ru, "{0:0} ГБ VRAM", s.GpuMemTotalMB / 1024.0) : "") : "Видеокарта не найдена";
            _coolGpuHot.Text = Ui.FormatTemp(s.GpuHotspot);
            _coolGpuPeak.Text = Ui.FormatTemp(s.PeakGpuTemp);
            _coolGpuClock.Text = Ui.FormatGHz(s.GpuClockMHz);
            _coolGpuHint.Text = s.GpuAvailable ? string.Format(Palette.Ru, "Вентилятор: {0}  ·  VRAM: {1:0.0} / {2:0.0} ГБ", double.IsNaN(s.GpuFanPercent) ? "—" : Ui.FormatPercent(s.GpuFanPercent), double.IsNaN(s.GpuMemUsedMB) ? 0 : s.GpuMemUsedMB / 1024.0, double.IsNaN(s.GpuMemTotalMB) ? 0 : s.GpuMemTotalMB / 1024.0) : "—";
            if (!s.GpuAvailable || double.IsNaN(s.GpuTemp)) _coolGpuState.Set("НЕТ ДАННЫХ", Palette.DimColor);
            else if (s.GpuTemp >= gpuCrit) _coolGpuState.Set("ПЕРЕГРЕВ", Palette.RedColor);
            else if (s.GpuTemp >= _settings.GpuWarn) _coolGpuState.Set("ВНИМАНИЕ", Palette.AmberColor);
            else _coolGpuState.Set("НОРМА", Palette.GreenColor);

            for (int i = 0; i < _coolDriveCells.Count; i++)
            {
                CoolDriveUi ui = _coolDriveCells[i];
                if (i < s.Disks.Count)
                {
                    DiskVolumeInfo d = s.Disks[i];
                    ui.Root.Visibility = Visibility.Visible;
                    ui.Letter.Text = d.Letter;
                    ui.Model.Text = d.Model;
                    ui.Meta.Text = (d.IsSystem ? "Системный" : d.Label) + (string.IsNullOrEmpty(d.MediaType) ? "" : " · " + d.MediaType);
                    ui.Temp.Text = Ui.FormatTemp(d.TemperatureC);
                    ui.Temp.Foreground = Palette.B(Ui.TempColor(d.TemperatureC, 55, 65));
                    if (double.IsNaN(d.HealthPercent))
                    {
                        ui.HealthText.Text = "SMART н/д";
                        ui.HealthBar.Value = 0;
                    }
                    else
                    {
                        ui.HealthText.Text = string.Format(Palette.Ru, "Ресурс {0:0}%", d.HealthPercent);
                        ui.HealthBar.Value = d.HealthPercent / 100.0;
                        ui.HealthBar.FillColor = d.HealthPercent >= 20 ? Palette.BlueColor : Palette.RedColor;
                    }
                    ToolTipService.SetToolTip(ui.Root, d.Model + "\n" + string.Format(Palette.Ru, "{0:0.0} ГБ занято из {1:0.0} ГБ · свободно {2:0.0} ГБ", d.UsedGB, d.TotalGB, d.FreeGB));
                }
                else ui.Root.Visibility = Visibility.Collapsed;
            }

            _coolChart.SetValues(0, s.HistCpuTemp);
            _coolChart.SetValues(1, s.HistGpuTemp);
            _coolChartCpuNow.Text = s.CpuTempAvailable ? Ui.FormatTemp(s.CpuTemp) : "—";
            _coolChartGpuNow.Text = s.GpuAvailable ? Ui.FormatTemp(s.GpuTemp) : "—";

            int boardCount = Math.Min(_coolBoardRows.Count, s.BoardTemps.Count);
            for (int i = 0; i < _coolBoardRows.Count; i++)
            {
                ListRowUi ui = _coolBoardRows[i];
                if (i < boardCount)
                {
                    BoardTempInfo b = s.BoardTemps[i];
                    ui.Root.Visibility = Visibility.Visible;
                    ui.Name.Text = b.DisplayName + (b.Name != b.DisplayName ? "  ·  " + b.Name : "");
                    ui.Value.Text = Ui.FormatTemp(b.Value);
                    ui.Value.Foreground = Palette.B(Ui.TempColor(b.Value, 60, 75));
                }
                else if (i == 0 && s.BoardTemps.Count == 0)
                {
                    ui.Root.Visibility = Visibility.Visible;
                    ui.Name.Text = "Датчики Super I/O недоступны";
                    ui.Value.Text = "—";
                    ui.Value.Foreground = Palette.Dim;
                }
                else ui.Root.Visibility = Visibility.Collapsed;
            }

            int cores = Math.Min(_coolCoreCells.Count, s.CoreTemps.Length);
            for (int i = 0; i < _coolCoreCells.Count; i++)
            {
                CoreUi ui = _coolCoreCells[i];
                if (i < cores && !double.IsNaN(s.CoreTemps[i]))
                {
                    ui.Root.Visibility = Visibility.Visible;
                    double t = s.CoreTemps[i];
                    ui.Name.Text = "Ядро " + (i + 1).ToString(Palette.Ru);
                    ui.Temp.Text = Ui.FormatTemp(t);
                    Color c = Ui.TempColor(t, _settings.CpuWarn, cpuCrit);
                    ui.Temp.Foreground = Palette.B(c);
                    ui.Bar.Value = TelemetryService.Clamp(t / 100.0, 0, 1);
                    ui.Bar.FillColor = c;
                }
                else ui.Root.Visibility = Visibility.Collapsed;
            }
            _coolCoresSub.Text = cores > 0 ? string.Format(Palette.Ru, "{0} ядер  ·  среднее {1}  ·  максимум {2}", cores, Ui.FormatTemp(s.CpuCoreAvg), Ui.FormatTemp(s.CpuCoreMax)) : "Нет данных о температурах ядер";

            List<KeyValuePair<string, double>> leds = new List<KeyValuePair<string, double>>();
            List<FanRowUi> fr = _coolFanRows;
            int row = 0;
            foreach (FanInfo fi in s.Fans)
            {
                if (row >= fr.Count) break;
                FanRowUi ui = fr[row++];
                ui.Root.Visibility = Visibility.Visible;
                ui.Name.Text = fi.DisplayName;
                ui.Rpm.Text = fi.Rpm > 0 ? fi.Rpm.ToString("0", Palette.Ru) : "0";
                if (double.IsNaN(fi.ControlPercent))
                {
                    ui.Control.Text = "—";
                    ui.Bar.Value = 0;
                }
                else
                {
                    ui.Control.Text = Ui.FormatPercent(fi.ControlPercent);
                    ui.Bar.Value = fi.ControlPercent / 100.0;
                }
                ui.Bar.FillColor = Palette.TealColor;
            }
            if (s.GpuAvailable && row < fr.Count)
            {
                FanRowUi ui = fr[row++];
                ui.Root.Visibility = Visibility.Visible;
                ui.Name.Text = "Вентилятор GPU";
                ui.Rpm.Text = "—";
                ui.Control.Text = double.IsNaN(s.GpuFanPercent) ? "—" : Ui.FormatPercent(s.GpuFanPercent);
                ui.Bar.Value = double.IsNaN(s.GpuFanPercent) ? 0 : s.GpuFanPercent / 100.0;
                ui.Bar.FillColor = Palette.AmberColor;
            }
            for (int i = row; i < fr.Count; i++) fr[i].Root.Visibility = Visibility.Collapsed;
            if (row == 0)
            {
                fr[0].Root.Visibility = Visibility.Visible;
                fr[0].Name.Text = "Датчики вентиляторов недоступны";
                fr[0].Rpm.Text = "—";
                fr[0].Control.Text = "—";
                fr[0].Bar.Value = 0;
            }

            List<KeyValuePair<string, double>> volts = new List<KeyValuePair<string, double>>();
            if (!double.IsNaN(s.CpuVoltageV)) volts.Add(new KeyValuePair<string, double>("CPU Core  ·  MSR", s.CpuVoltageV));
            if (!double.IsNaN(s.GpuVoltageV)) volts.Add(new KeyValuePair<string, double>("GPU Core", s.GpuVoltageV));
            foreach (VoltageInfo vi in s.Voltages) volts.Add(new KeyValuePair<string, double>(vi.Name, vi.Value));
            if (volts.Count == 0)
            {
                _coolVoltRows[0].Root.Visibility = Visibility.Visible;
                _coolVoltRows[0].Name.Text = "Датчики напряжений недоступны";
                _coolVoltRows[0].Value.Text = "—";
                _coolVoltRows[0].Value.Foreground = Palette.Dim;
                for (int i = 1; i < _coolVoltRows.Count; i++) _coolVoltRows[i].Root.Visibility = Visibility.Collapsed;
            }
            else
            {
                for (int i = 0; i < _coolVoltRows.Count; i++)
                {
                    ListRowUi ui = _coolVoltRows[i];
                    if (i < volts.Count)
                    {
                        ui.Root.Visibility = Visibility.Visible;
                        ui.Name.Text = volts[i].Key;
                        double v = volts[i].Value;
                        ui.Value.Text = v.ToString(v < 2.0 ? "0.000" : "0.00", Palette.Ru) + " В";
                        ui.Value.Foreground = Palette.Text;
                    }
                    else ui.Root.Visibility = Visibility.Collapsed;
                }
            }
        }
    }
}
