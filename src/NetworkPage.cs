using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace RedlineControl
{
    public partial class MainWindow
    {
        private class NetAdapterRowUi
        {
            public Border Root;
            public TextBlock Name;
            public TextBlock Description;
            public TextBlock IPv4;
            public TextBlock Gateway;
            public TextBlock Speed;
        }

        private StatePill _netState;
        private StatePill _netSpeedPill;
        private StatePill _netAdapterCount;
        private TextBlock _netTypeBig;
        private TextBlock _netDescBig;
        private TextBlock _netIp;
        private TextBlock _netGwValue;
        private TextBlock _netDnsValue;
        private TextBlock _netMacValue;
        private TextBlock _netTypeValue;
        private TextBlock _netLinkValue;
        private TextBlock _netDownBig;
        private TextBlock _netUpBig;
        private TextBlock _netTotalDown;
        private TextBlock _netTotalUp;
        private LineChart _netPageChart;
        private TextBlock _netPageChartDown;
        private TextBlock _netPageChartUp;
        private readonly List<NetAdapterRowUi> _netAdapterRows = new List<NetAdapterRowUi>();
        private RButton _netDiagButton;
        private StatePill _netGwPill;
        private StatePill _netInetPill;
        private TextBlock _netGwResult;
        private TextBlock _netInetResult;
        private TextBlock _netDiagStatus;
        private bool _netDiagRunning;

        private void BuildNetworkPage()
        {
            Grid page = new Grid();
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(268) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(300) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(288) });

            Grid row1 = new Grid();
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(914) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border conn = BuildNetConnectionCard();
            row1.Children.Add(conn);
            Border speed = BuildNetSpeedCard();
            Grid.SetColumn(speed, 2);
            row1.Children.Add(speed);
            page.Children.Add(row1);

            Border chart = BuildNetChartCard();
            Grid.SetRow(chart, 2);
            page.Children.Add(chart);

            Grid row3 = new Grid();
            row3.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1260) });
            row3.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            row3.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border adapters = BuildNetAdaptersCard();
            row3.Children.Add(adapters);
            Border diag = BuildNetDiagnosticsCard();
            Grid.SetColumn(diag, 2);
            row3.Children.Add(diag);
            Grid.SetRow(row3, 4);
            page.Children.Add(row3);
            _pages["network"] = page;
        }

        private Border BuildNetConnectionCard()
        {
            Border card = Ui.Card(Palette.TealColor, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 14);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _netState = new StatePill(10.8);
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("network", Palette.TealColor, "Текущее подключение", "Активный сетевой адаптер", out sub, _netState));
            StackPanel body = new StackPanel();
            body.Margin = new Thickness(0, 8, 0, 0);
            Grid.SetRow(body, 1);
            Grid nameRow = new Grid();
            nameRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            nameRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _netTypeBig = Ui.Number("—", 25, Palette.Text);
            nameRow.Children.Add(_netTypeBig);
            _netDescBig = Ui.Txt("—", 11.5, FontWeights.Normal, Palette.Muted);
            _netDescBig.Margin = new Thickness(12, 0, 0, 4);
            _netDescBig.VerticalAlignment = VerticalAlignment.Bottom;
            Grid.SetColumn(_netDescBig, 1);
            nameRow.Children.Add(_netDescBig);
            body.Children.Add(nameRow);
            Border div = Ui.Divider(14, 8, 8);
            body.Children.Add(div);
            Grid info = new Grid();
            for (int c = 0; c < 2; c++) info.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            for (int r = 0; r < 3; r++) info.RowDefinitions.Add(new RowDefinition { Height = new GridLength(37) });
            AddNetInfoCell(info, "IPV4-АДРЕС", out _netIp, 0, 0, 15.5, Palette.Teal);
            AddNetInfoCell(info, "ШЛЮЗ ПО УМОЛЧАНИЮ", out _netGwValue, 1, 0, 13.5, null);
            AddNetInfoCell(info, "DNS-СЕРВЕРЫ", out _netDnsValue, 0, 1, 13.5, null);
            AddNetInfoCell(info, "MAC-АДРЕС", out _netMacValue, 1, 1, 13.5, null);
            AddNetInfoCell(info, "ТИП ПОДКЛЮЧЕНИЯ", out _netTypeValue, 0, 2, 13.5, null);
            AddNetInfoCell(info, "СКОРОСТЬ КАНАЛА", out _netLinkValue, 1, 2, 13.5, null);
            body.Children.Add(info);
            inner.Children.Add(body);
            card.Child = inner;
            return card;
        }

        private void AddNetInfoCell(Grid info, string label, out TextBlock value, int col, int row, double size, Brush brush)
        {
            StackPanel sp = new StackPanel();
            TextBlock l = Ui.Txt(label, 9.2, FontWeights.SemiBold, Palette.Muted);
            sp.Children.Add(l);
            value = Ui.Txt("—", size, FontWeights.SemiBold, brush ?? Palette.Text, "Bahnschrift");
            value.Margin = new Thickness(0, 4, 0, 0);
            sp.Children.Add(value);
            Grid.SetColumn(sp, col);
            Grid.SetRow(sp, row);
            info.Children.Add(sp);
        }

        private Border BuildNetSpeedCard()
        {
            Border card = Ui.Card(Palette.VioletColor, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 14);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _netSpeedPill = new StatePill(10.8);
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("activity", Palette.TealColor, "Скорость сейчас", "Текущий обмен данными по основному интерфейсу", out sub, _netSpeedPill));
            StackPanel body = new StackPanel();
            body.Margin = new Thickness(0, 10, 0, 0);
            Grid.SetRow(body, 1);
            Grid speeds = new Grid();
            speeds.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            speeds.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            StackPanel down = BuildNetBigSpeed("arrowDown", "ЗАГРУЗКА", Palette.TealColor, out _netDownBig);
            speeds.Children.Add(down);
            StackPanel up = BuildNetBigSpeed("arrowUp", "ОТДАЧА", Palette.VioletColor, out _netUpBig);
            Grid.SetColumn(up, 1);
            speeds.Children.Add(up);
            body.Children.Add(speeds);
            Border div = Ui.Divider(14, 8, 8);
            body.Children.Add(div);
            Grid totals = new Grid();
            totals.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            totals.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            StackPanel td = CreateMiniStat("Получено за сеанс", out _netTotalDown, 18, null, 9.3);
            totals.Children.Add(td);
            StackPanel tu = CreateMiniStat("Отправлено за сеанс", out _netTotalUp, 18, null, 9.3);
            Grid.SetColumn(tu, 1);
            totals.Children.Add(tu);
            body.Children.Add(totals);
            inner.Children.Add(body);
            card.Child = inner;
            return card;
        }

        private StackPanel BuildNetBigSpeed(string icon, string label, Color color, out TextBlock value)
        {
            StackPanel sp = new StackPanel();
            StackPanel head = new StackPanel();
            head.Orientation = Orientation.Horizontal;
            head.Children.Add(Ui.Icon(icon, 16, color));
            TextBlock l = Ui.Txt(label, 9.7, FontWeights.SemiBold, Palette.Muted);
            l.Margin = new Thickness(7, 0, 0, 0);
            l.VerticalAlignment = VerticalAlignment.Center;
            head.Children.Add(l);
            sp.Children.Add(head);
            value = Ui.Number("—", 37, Palette.Text);
            value.Margin = new Thickness(-2, 6, 0, 0);
            sp.Children.Add(value);
            return sp;
        }

        private Border BuildNetChartCard()
        {
            Border card = Ui.Card(null, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 14);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            StackPanel legends = new StackPanel();
            legends.Orientation = Orientation.Horizontal;
            legends.VerticalAlignment = VerticalAlignment.Center;
            StackPanel l1 = CreateLegend(Palette.TealColor, "Загрузка", out _netPageChartDown, 12.5);
            StackPanel l2 = CreateLegend(Palette.VioletColor, "Отдача", out _netPageChartUp, 12.5);
            l2.Margin = new Thickness(18, 0, 0, 0);
            legends.Children.Add(l1);
            legends.Children.Add(l2);
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("network", Palette.TealColor, "График сетевого трафика", "Загрузка и отдача · последние 90 секунд", out sub, legends));
            _netPageChart = new LineChart();
            _netPageChart.AutoMax = true;
            _netPageChart.MinAutoMax = 0.1;
            _netPageChart.ValueScale = 1.0 / 1048576.0;
            _netPageChart.LabelFormat = "{0:0.00}";
            _netPageChart.Margin = new Thickness(-2, 8, -2, 0);
            _netPageChart.AddSeries("down", Palette.TealColor, true, 2.2);
            _netPageChart.AddSeries("up", Palette.VioletColor, false, 1.9);
            Grid.SetRow(_netPageChart, 1);
            inner.Children.Add(_netPageChart);
            card.Child = inner;
            return card;
        }

        private Border BuildNetAdaptersCard()
        {
            Border card = Ui.Card(null, 18, 0);
            card.Padding = new Thickness(20, 18, 20, 12);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            StackPanel right = new StackPanel();
            right.Orientation = Orientation.Horizontal;
            right.VerticalAlignment = VerticalAlignment.Center;
            _netAdapterCount = new StatePill(10.6);
            _netAdapterCount.Margin = new Thickness(0, 0, 9, 0);
            right.Children.Add(_netAdapterCount);
            RButton conn = Ui.Button("Подключения", "folder", delegate { LaunchTool("networkConnections"); }, false, false, false, 32, 11.5);
            right.Children.Add(conn);
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("network", Palette.TealColor, "Сетевые интерфейсы", "Активные адаптеры и их адреса", out sub, right));
            Grid cols = new Grid();
            cols.Margin = new Thickness(0, 9, 0, 4);
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140) });
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(126) });
            AddColumnTitle(cols, "АДАПТЕР", 0, HorizontalAlignment.Left);
            AddColumnTitle(cols, "IPV4-АДРЕС", 1, HorizontalAlignment.Left);
            AddColumnTitle(cols, "ШЛЮЗ", 2, HorizontalAlignment.Left);
            AddColumnTitle(cols, "КАНАЛ", 3, HorizontalAlignment.Right);
            Grid.SetRow(cols, 1);
            inner.Children.Add(cols);
            StackPanel rows = new StackPanel();
            rows.Margin = new Thickness(0, 2, 0, 0);
            Grid.SetRow(rows, 2);
            for (int i = 0; i < 4; i++)
            {
                NetAdapterRowUi ui = new NetAdapterRowUi();
                Border row = new Border();
                row.Height = 43;
                row.BorderBrush = Palette.A(255, 255, 255, 9);
                row.BorderThickness = new Thickness(0, 1, 0, 0);
                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(126) });
                StackPanel nameStack = new StackPanel();
                nameStack.VerticalAlignment = VerticalAlignment.Center;
                ui.Name = Ui.Txt("—", 12.6, FontWeights.SemiBold, Palette.Text);
                nameStack.Children.Add(ui.Name);
                ui.Description = Ui.Txt("—", 10.2, FontWeights.Normal, Palette.Muted);
                ui.Description.Margin = new Thickness(0, 2, 0, 0);
                nameStack.Children.Add(ui.Description);
                g.Children.Add(nameStack);
                ui.IPv4 = Ui.Txt("—", 12.2, FontWeights.SemiBold, Palette.Text, "Bahnschrift");
                ui.IPv4.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(ui.IPv4, 1);
                g.Children.Add(ui.IPv4);
                ui.Gateway = Ui.Txt("—", 12.2, FontWeights.Normal, Palette.Muted, "Bahnschrift");
                ui.Gateway.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(ui.Gateway, 2);
                g.Children.Add(ui.Gateway);
                ui.Speed = Ui.Txt("—", 12.2, FontWeights.SemiBold, Palette.Teal, "Bahnschrift");
                ui.Speed.TextAlignment = TextAlignment.Right;
                ui.Speed.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(ui.Speed, 3);
                g.Children.Add(ui.Speed);
                row.Child = g;
                ui.Root = row;
                rows.Children.Add(row);
                _netAdapterRows.Add(ui);
            }
            inner.Children.Add(rows);
            card.Child = inner;
            return card;
        }

        private Border BuildNetDiagnosticsCard()
        {
            Border card = Ui.Card(Palette.TealColor, 18, 0);
            card.Padding = new Thickness(20, 18, 20, 14);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("activity", Palette.TealColor, "Проверка сети", "ICMP-пинг шлюза и внешнего адреса", out sub));
            StackPanel body = new StackPanel();
            body.Margin = new Thickness(0, 8, 0, 0);
            Grid.SetRow(body, 1);
            TextBlock text = Ui.Txt("Быстрая диагностика: проверим отклик шлюза и доступность интернета (1.1.1.1).", 11.4, FontWeights.Normal, Palette.Muted);
            text.TextWrapping = TextWrapping.Wrap;
            text.LineHeight = 16;
            body.Children.Add(text);
            body.Children.Add(BuildPingRow("Шлюз", out _netGwPill, out _netGwResult, 44));
            body.Children.Add(BuildPingRow("Интернет · 1.1.1.1", out _netInetPill, out _netInetResult, 44));
            _netDiagStatus = Ui.Txt("Проверка ещё не запускалась", 11, FontWeights.Normal, Palette.Dim);
            _netDiagStatus.Margin = new Thickness(0, 4, 0, 0);
            body.Children.Add(_netDiagStatus);
            _netDiagButton = Ui.Button("Проверить соединение", "activity", delegate { RunNetworkDiagnostics(); }, true, false, false, 38, 12.2);
            _netDiagButton.HorizontalAlignment = HorizontalAlignment.Left;
            _netDiagButton.Margin = new Thickness(0, 9, 0, 0);
            body.Children.Add(_netDiagButton);
            inner.Children.Add(body);
            card.Child = inner;
            return card;
        }

        private Grid BuildPingRow(string label, out StatePill pill, out TextBlock result, double height)
        {
            Grid g = new Grid();
            g.Height = height;
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel sp = new StackPanel();
            sp.VerticalAlignment = VerticalAlignment.Center;
            TextBlock l = Ui.Txt(label, 11.8, FontWeights.SemiBold, Palette.Text);
            sp.Children.Add(l);
            result = Ui.Txt("нажмите «Проверить соединение»", 10.2, FontWeights.Normal, Palette.Dim);
            result.Margin = new Thickness(0, 2, 0, 0);
            sp.Children.Add(result);
            g.Children.Add(sp);
            pill = new StatePill(9.6);
            pill.VerticalAlignment = VerticalAlignment.Center;
            pill.Set("ОЖИДАНИЕ", Palette.DimColor);
            Grid.SetColumn(pill, 1);
            g.Children.Add(pill);
            return g;
        }

        private class PingResult
        {
            public string Host = "";
            public bool Ok;
            public double LatencyMs;
            public int LossPercent;
            public string Error = "";
        }

        private static PingResult PingHost(string host, int attempts, int timeoutMs)
        {
            PingResult r = new PingResult();
            r.Host = host;
            if (string.IsNullOrWhiteSpace(host) || host == "—")
            {
                r.Error = "Адрес не определён";
                return r;
            }
            try
            {
                List<double> latencies = new List<double>();
                using (Ping ping = new Ping())
                {
                    for (int i = 0; i < attempts; i++)
                    {
                        try
                        {
                            PingReply reply = ping.Send(host, timeoutMs);
                            if (reply != null && reply.Status == IPStatus.Success) latencies.Add(reply.RoundtripTime);
                        }
                        catch { }
                    }
                }
                r.Ok = latencies.Count > 0;
                r.LossPercent = (int)Math.Round(100.0 * (attempts - latencies.Count) / attempts);
                if (latencies.Count > 0)
                {
                    double sum = 0;
                    foreach (double v in latencies) sum += v;
                    r.LatencyMs = sum / latencies.Count;
                }
                else r.Error = "Узел не ответил";
            }
            catch (Exception ex)
            {
                r.Error = ex.GetBaseException().Message;
            }
            return r;
        }

        private void RunNetworkDiagnostics()
        {
            if (_netDiagRunning) return;
            _netDiagRunning = true;
            _netDiagButton.IsEnabled = false;
            _netDiagStatus.Text = "Проверка выполняется…";
            _netGwPill.Set("ПРОВЕРКА", Palette.AmberColor);
            _netInetPill.Set("ПРОВЕРКА", Palette.AmberColor);
            _netGwResult.Text = "отправка пакетов…";
            _netInetResult.Text = "отправка пакетов…";
            string gateway = (_snap != null) ? _snap.NetGateway : "—";
            Task.Run(delegate
            {
                PingResult gw = PingHost(gateway, 3, 1400);
                PingResult inet = PingHost("1.1.1.1", 3, 1800);
                try
                {
                    Dispatcher.BeginInvoke(new Action(delegate { ShowNetworkDiagnostics(gw, inet); }));
                }
                catch { }
            });
        }

        internal void PreviewRunNetworkDiagnostics()
        {
            RunNetworkDiagnostics();
        }

        private void ShowNetworkDiagnostics(PingResult gw, PingResult inet)
        {
            _netDiagRunning = false;
            _netDiagButton.IsEnabled = true;
            if (gw.Ok)
            {
                _netGwPill.Set("ДОСТУПЕН", Palette.GreenColor);
                _netGwResult.Text = string.Format(Palette.Ru, "{0:0.0} мс в среднем  ·  потери {1}%", gw.LatencyMs, gw.LossPercent);
            }
            else
            {
                _netGwPill.Set("НЕТ ОТВЕТА", Palette.AmberColor);
                _netGwResult.Text = gw.Error + "  ·  проверьте кабель и роутер";
            }
            if (inet.Ok)
            {
                _netInetPill.Set("ДОСТУПЕН", Palette.GreenColor);
                _netInetResult.Text = string.Format(Palette.Ru, "{0:0.0} мс в среднем  ·  потери {1}%", inet.LatencyMs, inet.LossPercent);
            }
            else
            {
                _netInetPill.Set("НЕДОСТУПЕН", Palette.RedColor);
                _netInetResult.Text = "1.1.1.1 не отвечает  ·  возможны блокировка ICMP или проблемы провайдера";
            }
            string line;
            if (!gw.Ok) line = "Шлюз не отвечает: локальная сеть может быть недоступна.";
            else if (!inet.Ok) line = "Локальная сеть работает, но интернет по ICMP недоступен.";
            else line = "Соединение в порядке: шлюз и интернет отвечают.";
            _netDiagStatus.Text = line + "  ·  " + DateTime.Now.ToString("HH:mm:ss", Palette.Ru);
            _netDiagStatus.Foreground = !gw.Ok ? Palette.Amber : (!inet.Ok ? Palette.Amber : Palette.Green);
        }

        private void UpdateNetwork(TelemetrySnapshot s)
        {
            bool online = !string.IsNullOrEmpty(s.NetName);
            if (online)
            {
                _netState.Set("ОНЛАЙН", Palette.GreenColor);
                _netSpeedPill.Set("LIVE", Palette.TealColor);
                _netTypeBig.Text = s.NetName;
                _netDescBig.Text = s.NetDescription;
                _netIp.Text = string.IsNullOrEmpty(s.NetIPv4) ? "—" : s.NetIPv4;
                _netGwValue.Text = string.IsNullOrEmpty(s.NetGateway) ? "—" : s.NetGateway;
                _netDnsValue.Text = string.IsNullOrEmpty(s.NetDns) ? "—" : s.NetDns;
                _netMacValue.Text = string.IsNullOrEmpty(s.NetMac) ? "—" : s.NetMac;
                _netTypeValue.Text = s.NetType;
                _netLinkValue.Text = s.NetLinkGbps > 0 ? string.Format(Palette.Ru, "{0:0.##} Гбит/с  ·  {1:0} Мбит/с", s.NetLinkGbps, s.NetLinkGbps * 1000.0) : "—";
                _netDownBig.Text = Ui.FormatSpeedMBs(s.NetDownBytesSec);
                _netUpBig.Text = Ui.FormatSpeedMBs(s.NetUpBytesSec);
                _netTotalDown.Text = Ui.FormatData(s.NetTotalReceived);
                _netTotalUp.Text = Ui.FormatData(s.NetTotalSent);
                _netPageChartDown.Text = Ui.FormatSpeedMBs(s.NetDownBytesSec);
                _netPageChartUp.Text = Ui.FormatSpeedMBs(s.NetUpBytesSec);
            }
            else
            {
                _netState.Set("НЕТ СЕТИ", Palette.DimColor);
                _netSpeedPill.Set("ОФЛАЙН", Palette.DimColor);
                _netTypeBig.Text = "Нет подключения";
                _netDescBig.Text = "Активные сетевые адаптеры не найдены";
                foreach (TextBlock tb in new TextBlock[] { _netIp, _netGwValue, _netDnsValue, _netMacValue, _netTypeValue, _netLinkValue, _netDownBig, _netUpBig, _netTotalDown, _netTotalUp, _netPageChartDown, _netPageChartUp }) tb.Text = "—";
            }
            _netPageChart.SetValues(0, s.HistNetDown);
            _netPageChart.SetValues(1, s.HistNetUp);

            _netAdapterCount.Set(string.Format(Palette.Ru, "{0} {1}", s.NetworkAdapters.Count, RussianPlural(s.NetworkAdapters.Count, "активен", "активны", "активны")), s.NetworkAdapters.Count > 0 ? Palette.GreenColor : Palette.DimColor);
            for (int i = 0; i < _netAdapterRows.Count; i++)
            {
                NetAdapterRowUi ui = _netAdapterRows[i];
                if (i < s.NetworkAdapters.Count)
                {
                    NetworkAdapterInfo a = s.NetworkAdapters[i];
                    ui.Root.Visibility = Visibility.Visible;
                    ui.Name.Text = (!string.IsNullOrEmpty(a.Type) && !string.Equals(a.Name, a.Type, StringComparison.OrdinalIgnoreCase)) ? a.Name + "  ·  " + a.Type : a.Name;
                    ui.Description.Text = a.Description;
                    ui.IPv4.Text = string.IsNullOrEmpty(a.IPv4) ? "—" : a.IPv4;
                    ui.Gateway.Text = string.IsNullOrEmpty(a.Gateway) ? "—" : a.Gateway;
                    ui.Speed.Text = a.LinkGbps > 0 ? string.Format(Palette.Ru, "{0:0.##} Гбит/с", a.LinkGbps) : "—";
                }
                else ui.Root.Visibility = Visibility.Collapsed;
            }
            if (s.NetworkAdapters.Count == 0 && _netAdapterRows.Count > 0)
            {
                _netAdapterRows[0].Root.Visibility = Visibility.Visible;
                _netAdapterRows[0].Name.Text = "Активные сетевые адаптеры не найдены";
                _netAdapterRows[0].Description.Text = "Проверьте кабель или Wi-Fi";
                _netAdapterRows[0].IPv4.Text = "—";
                _netAdapterRows[0].Gateway.Text = "—";
                _netAdapterRows[0].Speed.Text = "—";
            }
        }
    }
}
