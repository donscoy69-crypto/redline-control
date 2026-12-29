using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace RedlineControl
{
    public partial class MainWindow
    {
        private GameMetricsService _gameRuntime;
        private Grid _gameLayer;
        private Grid _gameCanvas;
        private Backdrop _gameBackdrop;
        private DispatcherTimer _gameTimer;
        private bool _gameHudActive;
        private bool _gameHudManual;
        private int _suppressGamePid = -1;
        private GameSessionInfo _gameHudInfo;
        private double _gameMaxCpuTemp = double.NaN;
        private double _gameMaxGpuTemp = double.NaN;
        private double _gameMaxGpuLoad;

        private TextBlock _hudGameName;
        private TextBlock _hudGameState;
        private TextBlock _hudElapsed;
        private TextBlock _hudFpsValue;
        private TextBlock _hudFpsSub;
        private TextBlock _hudPingValue;
        private TextBlock _hudPingSub;
        private TextBlock _hudCpuTemp;
        private TextBlock _hudGpuTemp;
        private TextBlock _hudGpuLoad;
        private TextBlock _hudRam;
        private Sparkline _hudFpsSpark;
        private Sparkline _hudPingSpark;
        private Border _hudFpsGlow;
        private Border _hudPingGlow;

        private void StartGameMetrics()
        {
            if (_previewMode) return;
            _gameRuntime = new GameMetricsService();
            _gameRuntime.GameStarted += OnGameStarted;
            _gameRuntime.GameExited += OnGameExited;
            _gameRuntime.Start();
        }

        private void ApplyDesktopSettings()
        {
            DesktopPalette theme = DesktopPalette.Load();
            if (!_settings.DesktopThemeEnabled)
            {
                theme.Primary = Palette.AccentColor;
                theme.Secondary = Palette.VioletColor;
                theme.Tertiary = Palette.TealColor;
            }
            theme.ShowWallpaper = _settings.WallpaperBackdrop;
            DesktopPalette.Current = theme;
            if (_backdrop != null) _backdrop.InvalidateVisual();
            if (_gameBackdrop != null) _gameBackdrop.InvalidateVisual();
        }

        private void BuildGameLayer()
        {
            _gameLayer = new Grid();
            _gameLayer.Visibility = Visibility.Collapsed;
            Panel.SetZIndex(_gameLayer, 40);
            _gameBackdrop = new Backdrop();
            _gameLayer.Children.Add(_gameBackdrop);

            Border veil = new Border();
            veil.Background = new SolidColorBrush(Color.FromArgb(238, 6, 7, 11));
            _gameLayer.Children.Add(veil);

            Viewbox view = new Viewbox();
            view.Stretch = Stretch.Uniform;
            view.HorizontalAlignment = HorizontalAlignment.Center;
            view.VerticalAlignment = VerticalAlignment.Center;
            _gameCanvas = new Grid();
            _gameCanvas.Width = 1600;
            _gameCanvas.Height = 900;
            _gameCanvas.RowDefinitions.Add(new RowDefinition { Height = new GridLength(108) });
            _gameCanvas.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _gameCanvas.RowDefinitions.Add(new RowDefinition { Height = new GridLength(250) });
            view.Child = _gameCanvas;
            _gameLayer.Children.Add(view);

            _gameCanvas.Children.Add(BuildHudTopBar());

            Grid mid = new Grid();
            mid.Margin = new Thickness(34, 18, 34, 0);
            mid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.6, GridUnitType.Star) });
            mid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
            mid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetRow(mid, 1);
            _gameCanvas.Children.Add(mid);

            Border fpsCard = BuildHudMainCard("FPS", "частота кадров", "ПКС", Palette.GreenColor, out _hudFpsValue, out _hudFpsSub, out _hudFpsSpark, out _hudFpsGlow);
            Grid.SetColumn(fpsCard, 0);
            mid.Children.Add(fpsCard);

            Border pingCard = BuildHudMainCard("PING", "сетевая задержка", "МС", Palette.TealColor, out _hudPingValue, out _hudPingSub, out _hudPingSpark, out _hudPingGlow);
            Grid.SetColumn(pingCard, 2);
            mid.Children.Add(pingCard);

            Grid bottom = BuildHudBottomMetrics();
            Grid.SetRow(bottom, 2);
            _gameCanvas.Children.Add(bottom);

            _root.Children.Add(_gameLayer);
        }

        private Border BuildHudTopBar()
        {
            Border bar = new Border();
            bar.Margin = new Thickness(34, 20, 34, 0);
            bar.CornerRadius = new CornerRadius(20);
            bar.Background = new SolidColorBrush(Color.FromArgb(228, 10, 12, 18));
            bar.BorderBrush = Palette.A(255, 255, 255, 20);
            bar.BorderThickness = new Thickness(1);
            bar.VerticalAlignment = VerticalAlignment.Top;
            Grid.SetRow(bar, 0);

            Grid g = new Grid();
            g.Margin = new Thickness(20, 12, 14, 12);
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel left = new StackPanel();
            left.Orientation = Orientation.Horizontal;
            left.VerticalAlignment = VerticalAlignment.Center;
            Border tile = CreateIconTile("gamepad", DesktopPalette.Current != null ? DesktopPalette.Current.Primary : Palette.AccentColor, 52, 25);
            tile.CornerRadius = new CornerRadius(15);
            left.Children.Add(tile);
            StackPanel titles = new StackPanel();
            titles.Margin = new Thickness(13, 0, 0, 0);
            titles.VerticalAlignment = VerticalAlignment.Center;
            _hudGameName = Ui.Txt("ИГРОВОЙ РЕЖИМ", 24, FontWeights.SemiBold, Palette.Text, "Bahnschrift");
            titles.Children.Add(_hudGameName);
            _hudGameState = Ui.Txt("ОЖИДАНИЕ ДАННЫХ", 11.5, FontWeights.SemiBold, Palette.Green);
            _hudGameState.Margin = new Thickness(0, 4, 0, 0);
            titles.Children.Add(_hudGameState);
            left.Children.Add(titles);
            Grid.SetColumn(left, 0);
            g.Children.Add(left);

            _hudElapsed = Ui.Number("00:00", 25, Palette.Muted);
            _hudElapsed.VerticalAlignment = VerticalAlignment.Center;
            _hudElapsed.HorizontalAlignment = HorizontalAlignment.Center;
            Grid.SetColumn(_hudElapsed, 1);
            g.Children.Add(_hudElapsed);

            StackPanel right = new StackPanel();
            right.Orientation = Orientation.Horizontal;
            right.VerticalAlignment = VerticalAlignment.Center;
            RButton settings = Ui.IconButton("settings", "Настройки", OnHudSettingsClick, false, 38, 17);
            right.Children.Add(settings);
            RButton exit = Ui.IconButton("close", "Выйти из игрового режима", OnHudExitClick, false, 38, 17);
            exit.Margin = new Thickness(8, 0, 0, 0);
            right.Children.Add(exit);
            Grid.SetColumn(right, 2);
            g.Children.Add(right);

            bar.Child = g;
            return bar;
        }

        private Border BuildHudMainCard(string title, string subtitle, string unit, Color accent,
            out TextBlock value, out TextBlock sub, out Sparkline spark, out Border glow)
        {
            Border card = new Border();
            card.CornerRadius = new CornerRadius(26);
            card.Background = Palette.Grad(Palette.Mix(Palette.CardTopColor, accent, 0.18), Palette.Mix(Palette.CardBottomColor, accent, 0.12), 90);
            card.BorderBrush = Palette.A(accent, 80);
            card.BorderThickness = new Thickness(1);
            card.Padding = new Thickness(24, 18, 24, 18);
            card.Effect = Ui.IosShadow(accent, 0.28, 16, 2);

            Grid grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            StackPanel head = new StackPanel();
            head.Orientation = Orientation.Horizontal;
            head.Children.Add(Ui.Dot(accent, 9));
            TextBlock t = Ui.Txt(title, 16, FontWeights.SemiBold, Palette.Text, "Bahnschrift");
            t.Margin = new Thickness(9, 0, 0, 0);
            head.Children.Add(t);
            TextBlock st = Ui.Txt(subtitle, 12, FontWeights.Normal, Palette.Muted);
            st.Margin = new Thickness(10, 1, 0, 0);
            st.VerticalAlignment = VerticalAlignment.Center;
            head.Children.Add(st);
            grid.Children.Add(head);

            Grid center = new Grid();
            Grid.SetRow(center, 1);
            center.Margin = new Thickness(0, 6, 0, 6);
            value = Ui.Number("—", 118, Palette.B(Palette.Mix(accent, Colors.White, 0.12)), 2);
            value.HorizontalAlignment = HorizontalAlignment.Center;
            value.VerticalAlignment = VerticalAlignment.Center;
            center.Children.Add(value);
            sub = Ui.Txt("— " + unit, 18, FontWeights.SemiBold, Palette.Muted);
            sub.HorizontalAlignment = HorizontalAlignment.Center;
            sub.VerticalAlignment = VerticalAlignment.Bottom;
            sub.Margin = new Thickness(0, 0, 0, 18);
            center.Children.Add(sub);
            grid.Children.Add(center);

            spark = new Sparkline();
            spark.Height = 76;
            spark.Stroke = accent;
            spark.StrokeThickness = 2.4;
            spark.Fill = true;
            spark.MinValue = 0;
            spark.Margin = new Thickness(0, 8, 0, 2);
            Grid.SetRow(spark, 2);
            grid.Children.Add(spark);

            glow = new Border();
            glow.Height = 4;
            glow.CornerRadius = new CornerRadius(2);
            glow.Background = Palette.Grad(accent, Palette.Mix(accent, Colors.White, 0.4), 0);
            glow.Margin = new Thickness(0, 0, 0, 0);
            Grid.SetRow(glow, 3);
            grid.Children.Add(glow);

            card.Child = grid;
            return card;
        }

        private Grid BuildHudBottomMetrics()
        {
            Grid g = new Grid();
            g.Margin = new Thickness(34, 18, 34, 26);
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border cpu = BuildHudMetricCard("ТЕМПЕРАТУРА CPU", "°C", Palette.RedColor, out _hudCpuTemp);
            Border gpu = BuildHudMetricCard("ТЕМПЕРАТУРА GPU", "°C", Palette.AmberColor, out _hudGpuTemp);
            Border gpuLoad = BuildHudMetricCard("НАГРУЗКА GPU", "%", Palette.TealColor, out _hudGpuLoad);
            Border ram = BuildHudMetricCard("ПАМЯТЬ", "%", Palette.VioletColor, out _hudRam);

            Grid.SetColumn(cpu, 0);
            Grid.SetColumn(gpu, 2);
            Grid.SetColumn(gpuLoad, 4);
            Grid.SetColumn(ram, 6);
            g.Children.Add(cpu);
            g.Children.Add(gpu);
            g.Children.Add(gpuLoad);
            g.Children.Add(ram);
            return g;
        }

        private Border BuildHudMetricCard(string label, string unit, Color accent, out TextBlock value)
        {
            Border card = new Border();
            card.CornerRadius = new CornerRadius(22);
            card.Background = Palette.Grad(Palette.Mix(Palette.CardTopColor, accent, 0.16), Palette.Mix(Palette.CardBottomColor, accent, 0.10), 90);
            card.BorderBrush = Palette.A(accent, 70);
            card.BorderThickness = new Thickness(1);
            card.Padding = new Thickness(16, 14, 16, 12);
            card.Effect = Ui.IosShadow(accent, 0.22, 12, 2);

            Grid grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            TextBlock lab = Ui.Txt(label, 12, FontWeights.SemiBold, Palette.Muted);
            grid.Children.Add(lab);

            value = Ui.Number("—", 46, Palette.B(Palette.Mix(accent, Colors.White, 0.18)), 1);
            value.HorizontalAlignment = HorizontalAlignment.Left;
            value.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetRow(value, 1);
            grid.Children.Add(value);

            TextBlock unitTb = Ui.Txt(unit, 13, FontWeights.SemiBold, Palette.Muted);
            unitTb.HorizontalAlignment = HorizontalAlignment.Right;
            unitTb.VerticalAlignment = VerticalAlignment.Bottom;
            unitTb.Margin = new Thickness(0, 0, 4, 6);
            Grid.SetRow(unitTb, 1);
            grid.Children.Add(unitTb);

            Border line = new Border();
            line.Height = 3;
            line.CornerRadius = new CornerRadius(2);
            line.Background = Palette.Grad(accent, Palette.Mix(accent, Colors.White, 0.35), 0);
            Grid.SetRow(line, 2);
            grid.Children.Add(line);

            card.Child = grid;
            return card;
        }

        private void EnterGameMode(GameSessionInfo game, bool manual)
        {
            if (game == null) return;
            _gameHudInfo = game;
            _gameHudManual = manual;
            _gameHudActive = true;
            if (!manual)
            {
                _gameMaxCpuTemp = double.NaN;
                _gameMaxGpuTemp = double.NaN;
                _gameMaxGpuLoad = 0;
            }
            _gameLayer.Visibility = Visibility.Visible;
            if (_hudGameName != null) _hudGameName.Text = game.Name;
            if (_hudGameState != null) _hudGameState.Text = manual ? "ПРЕДПРОСМОТР" : "ИГРА ЗАПУЩЕНА";
            if (_hudGameState != null) _hudGameState.Foreground = manual ? Palette.Amber : Palette.Green;
            EnsureGameTimer();
        }

        private void ExitGameMode(bool suppressCurrent, GameSessionInfo game, GameSessionSummary summary)
        {
            _gameHudActive = false;
            _gameHudManual = false;
            _gameHudInfo = null;
            if (_gameLayer != null) _gameLayer.Visibility = Visibility.Collapsed;
            if (_gameTimer != null) _gameTimer.Stop();
            if (suppressCurrent && game != null) _suppressGamePid = game.Pid;
            if (!double.IsNaN(_gameMaxCpuTemp) && summary != null) { }
            if (summary != null) ShowGameSummary(summary);
        }

        private void EnsureGameTimer()
        {
            if (_gameTimer != null) { _gameTimer.Start(); return; }
            _gameTimer = new DispatcherTimer();
            _gameTimer.Interval = TimeSpan.FromMilliseconds(250);
            _gameTimer.Tick += delegate { UpdateGameHud(); };
            _gameTimer.Start();
        }

        private void OnHudExitClick(object sender, EventArgs e)
        {
            if (_gameHudManual)
            {
                if (_gameRuntime != null) _gameRuntime.SetManualPreview(false);
                ExitGameMode(false, null, null);
            }
            else if (_gameHudInfo != null)
            {
                _suppressGamePid = _gameHudInfo.Pid;
                ExitGameMode(false, null, null);
            }
        }

        private void OnHudSettingsClick(object sender, EventArgs e)
        {
            OpenSettings();
        }

        internal void PreviewToggleGameHud()
        {
            ToggleGamePreview();
        }

        private void ToggleGamePreview()
        {
            if (_gameHudActive)
            {
                OnHudExitClick(null, EventArgs.Empty);
                return;
            }
            GameSessionInfo active = _gameRuntime != null ? _gameRuntime.ActiveGame : null;
            if (active != null)
            {
                _suppressGamePid = -1;
                EnterGameMode(active, false);
                return;
            }
            GameSessionInfo manual = new GameSessionInfo();
            manual.Name = "Предпросмотр игрового режима";
            manual.IsManual = true;
            manual.StartedAt = DateTime.UtcNow;
            if (_gameRuntime != null) _gameRuntime.SetManualPreview(true);
            EnterGameMode(manual, true);
        }

        private void OnGameStarted(GameSessionInfo game)
        {
            if (game == null) return;
            Dispatcher.BeginInvoke(new Action<GameSessionInfo>(delegate(GameSessionInfo g)
            {
                if (_settings.GameAutoEnter && _suppressGamePid != g.Pid)
                {
                    EnterGameMode(g, false);
                    ShowToast("Игровой режим: " + g.Name, DesktopPalette.Current != null ? DesktopPalette.Current.Primary : Palette.AccentColor);
                }
            }), game);
        }

        private void OnGameExited(GameSessionInfo game, GameSessionSummary summary)
        {
            Dispatcher.BeginInvoke(new Action<GameSessionInfo, GameSessionSummary>(delegate(GameSessionInfo g, GameSessionSummary s)
            {
                _suppressGamePid = -1;
                if (_gameHudActive && _gameHudInfo != null && _gameHudInfo.Pid == g.Pid)
                {
                    ExitGameMode(false, g, s);
                }
                else if (_settings.GameAutoEnter)
                {
                    ShowGameSummary(s);
                }
            }), game, summary);
        }

        private void UpdateGameHud()
        {
            if (!_gameHudActive || _gameRuntime == null) return;
            if (_gameHudInfo != null && !_gameHudManual)
            {
                TimeSpan elapsed = DateTime.UtcNow - _gameHudInfo.StartedAt;
                if (_hudElapsed != null)
                    _hudElapsed.Text = string.Format(Palette.Ru, "{0:00}:{1:00}", (int)elapsed.TotalMinutes, elapsed.Seconds);
            }
            else if (_hudElapsed != null)
            {
                _hudElapsed.Text = "00:00";
            }

            double fps = _gameRuntime.LatestFps;
            double ping = _gameRuntime.LatestPingMs;
            if (_hudFpsValue != null) _hudFpsValue.Text = double.IsNaN(fps) ? "—" : fps.ToString("0", Palette.Ru);
            if (_hudFpsSub != null) _hudFpsSub.Text = double.IsNaN(fps) ? (_gameRuntime.PresentMonStatus.Length > 0 ? _gameRuntime.PresentMonStatus.ToUpper(Palette.Ru) : "НЕТ ДАННЫХ") : "ПКС · " + FpsTone(fps);
            if (_hudPingValue != null) _hudPingValue.Text = double.IsNaN(ping) ? "—" : ping.ToString("0", Palette.Ru);
            if (_hudPingSub != null) _hudPingSub.Text = "МС · " + (string.IsNullOrEmpty(_gameRuntime.PingTarget) ? "ОЖИДАНИЕ" : _gameRuntime.PingTarget);

            if (_hudFpsGlow != null) _hudFpsGlow.Background = Palette.Grad(FpsColor(fps), Palette.Mix(FpsColor(fps), Colors.White, 0.35), 0);
            if (_hudPingGlow != null) _hudPingGlow.Background = Palette.Grad(PingColor(ping), Palette.Mix(PingColor(ping), Colors.White, 0.35), 0);

            double[] fpsHist, pingHist;
            _gameRuntime.GetHistorySnapshots(out fpsHist, out pingHist);
            if (_hudFpsSpark != null) { _hudFpsSpark.Values = fpsHist; _hudFpsSpark.Stroke = FpsColor(fps); }
            if (_hudPingSpark != null) { _hudPingSpark.Values = pingHist; _hudPingSpark.Stroke = PingColor(ping); }
        }

        private void UpdateGameHudMetrics(TelemetrySnapshot s)
        {
            if (!_gameHudActive) return;
            if (_hudCpuTemp != null) _hudCpuTemp.Text = s.CpuTempAvailable ? s.CpuTemp.ToString("0", Palette.Ru) : "—";
            if (_hudGpuTemp != null) _hudGpuTemp.Text = double.IsNaN(s.GpuTemp) ? "—" : s.GpuTemp.ToString("0", Palette.Ru);
            if (_hudGpuLoad != null) _hudGpuLoad.Text = s.GpuLoad.ToString("0", Palette.Ru);
            if (_hudRam != null) _hudRam.Text = s.RamPercent.ToString("0", Palette.Ru);

            if (_gameHudInfo != null && !_gameHudManual)
            {
                if (s.CpuTempAvailable && (double.IsNaN(_gameMaxCpuTemp) || s.CpuTemp > _gameMaxCpuTemp)) _gameMaxCpuTemp = s.CpuTemp;
                if (!double.IsNaN(s.GpuTemp) && (double.IsNaN(_gameMaxGpuTemp) || s.GpuTemp > _gameMaxGpuTemp)) _gameMaxGpuTemp = s.GpuTemp;
                if (s.GpuLoad > _gameMaxGpuLoad) _gameMaxGpuLoad = s.GpuLoad;
            }
        }

        private void ShowGameSummary(GameSessionSummary s)
        {
            if (s == null || string.IsNullOrEmpty(s.Name)) return;
            string dur = string.Format(Palette.Ru, "{0:0} мин {1:00} с", s.DurationSeconds / 60.0, (int)(s.DurationSeconds % 60));
            string fps = double.IsNaN(s.AvgFps) ? "FPS —" : string.Format(Palette.Ru, "FPS {0:0}", s.AvgFps);
            string ping = double.IsNaN(s.AvgPing) ? "пинг —" : string.Format(Palette.Ru, "пинг {0:0} мс", s.AvgPing);
            string thermal = double.IsNaN(_gameMaxGpuTemp) ? "" : string.Format(Palette.Ru, " · GPU {0:0}°C", _gameMaxGpuTemp);
            string message = string.Format(Palette.Ru, "{0} · {1}\n{2} · {3}{4}", s.Name, dur, fps, ping, thermal);
            ShowToast(message, DesktopPalette.Current != null ? DesktopPalette.Current.Primary : Palette.AccentColor, 5.6);
        }

        private static Color FpsColor(double fps)
        {
            if (double.IsNaN(fps)) return Palette.MutedColor;
            if (fps < 30) return Palette.RedColor;
            if (fps < 60) return Palette.AmberColor;
            return Palette.GreenColor;
        }

        private static string FpsTone(double fps)
        {
            if (double.IsNaN(fps)) return "ОЖИДАНИЕ";
            if (fps < 30) return "НИЗКИЙ";
            if (fps < 60) return "ИГРАБЕЛЬНО";
            return "ПЛАВНО";
        }

        private static Color PingColor(double ping)
        {
            if (double.IsNaN(ping)) return Palette.MutedColor;
            if (ping < 40) return Palette.GreenColor;
            if (ping < 90) return Palette.AmberColor;
            return Palette.RedColor;
        }
    }
}
