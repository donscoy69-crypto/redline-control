using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Drawing = System.Drawing;
using Forms = System.Windows.Forms;

namespace RedlineControl
{
    public partial class MainWindow : Window
    {
        public const string AppVersion = "1.2.1";

        private readonly AppSettings _settings;
        private readonly bool _previewMode;
        private TelemetryService _telemetry;
        private TelemetrySnapshot _snap;
        private DateTime _lastSnapshotAt = DateTime.MinValue;
        private bool _closing;
        private bool _reallyExit;
        private string _currentPage = "overview";
        private readonly Dictionary<string, RButton> _navButtons = new Dictionary<string, RButton>();
        private readonly Dictionary<string, TextBlock> _navTexts = new Dictionary<string, TextBlock>();
        private readonly Dictionary<string, StackPanel> _navPanels = new Dictionary<string, StackPanel>();
        private readonly Dictionary<string, string> _navIcons = new Dictionary<string, string>();
        private readonly Dictionary<string, Grid> _pages = new Dictionary<string, Grid>();
        private Grid _pageHost;
        private Grid _root;
        private Backdrop _backdrop;
        private Grid _modalOverlay;
        private Border _modalPanel;
        private Border _toast;
        private TextBlock _toastText;
        private DispatcherTimer _toastTimer;
        private DispatcherTimer _clockTimer;
        private TextBlock _timeText;
        private TextBlock _dateText;
        private StatePill _headerStatus;
        private Border _liveDot;
        private TextBlock _footerUpdated;
        private TextBlock _footerSource;
        private TextBlock _footerCenter;
        private Border _headerAccent;
        private RButton _pinButton;
        private RButton _settingsHeaderButton;
        private bool _modalOpen;
        private Forms.NotifyIcon _tray;
        private Thread _showEventThread;
        private EventWaitHandle _showEvent;
        private volatile bool _showThreadRunning;
        private int _cpuAlertState;
        private int _gpuAlertState;
        private int _tickCount;
        private int _displayWidthPx = 1920;
        private int _displayHeightPx = 1080;
        private int _displayTopPx = 0;
        private int _workWidthPx = 1920;
        private int _workHeightPx = 1048;
        private int _targetScreenX = 0;
        private int _targetScreenY = 32;
        private int _displayWorkWidthPx = 1920;
        private int _displayWorkHeightPx = 1048;
        private int _displayWorkX = 0;
        private int _displayWorkY = 32;
        private bool _compactLayout;
        private bool _previewCompact;
        private bool _publicPreview;
        private string _displayLabel = "ДИСПЛЕЙ 1";
        private double _navIconSize = 17;
        private double _headerIconSize = 18;
        private Grid _pageCanvas;

        // Control-page state shared with the overview quick controls.
        private AudioInfo _audioInfo = new AudioInfo();
        private List<PowerPlanInfo> _plans = new List<PowerPlanInfo>();
        private DateTime _plansRefreshed = DateTime.MinValue;
        private bool _updatingAudio;
        private RedSlider _ovVolumeSlider;
        private RedSlider _ctlVolumeSlider;
        private TextBlock _ovVolumeText;
        private TextBlock _ctlVolumeText;
        private RButton _ovMuteButton;
        private RButton _ctlMuteButton;
        private TextBlock _ovPlanName;
        private StackPanel _ovPlanPanel;
        private StackPanel _ctlPlanPanel;
        private TextBlock _ctlPlanStatus;
        private ToggleSwitch _swTopmost;
        private ToggleSwitch _swWake;
        private ToggleSwitch _swAutostart;
        private TextBlock _swAutostartHint;
        private TextBlock _ovAudioSub;
        private TextBlock _ctlAudioSub;

        public MainWindow(bool previewMode = false, bool previewCompact = false, bool publicPreview = false)
        {
            _previewMode = previewMode;
            _previewCompact = previewCompact;
            _publicPreview = publicPreview;
            _settings = AppSettings.Load();
            DesktopPalette theme = DesktopPalette.Load();
            if (!_settings.DesktopThemeEnabled)
            {
                theme.Primary = Palette.AccentColor;
                theme.Secondary = Palette.VioletColor;
                theme.Tertiary = Palette.TealColor;
            }
            theme.ShowWallpaper = _settings.WallpaperBackdrop;
            DesktopPalette.Current = theme;
            ConfigureWindow();
            BuildUi();
            if (!previewMode) InitTray();
            Loaded += OnLoaded;
            PreviewKeyDown += OnPreviewKeyDown;
        }

        private void ConfigureWindow()
        {
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            AllowsTransparency = false;
            Background = Palette.B(8, 9, 12);
            Topmost = _previewMode ? false : _settings.Topmost;
            ShowInTaskbar = !_previewMode;
            ShowActivated = !_previewMode;
            UseLayoutRounding = true;
            SnapsToDevicePixels = true;
            WindowStartupLocation = WindowStartupLocation.Manual;
            FontFamily = Palette.FamilyText;
            if (_previewMode)
            {
                _compactLayout = _previewCompact;
                _displayWidthPx = _compactLayout ? 1600 : 1920;
                _displayHeightPx = _compactLayout ? 900 : 1080;
                _displayWorkWidthPx = _compactLayout ? 1600 : 1920;
                _displayWorkHeightPx = _compactLayout ? 868 : 1048;
                _displayWorkX = _compactLayout ? 309 : 0;
                _displayWorkY = _compactLayout ? -868 : 32;
                _workWidthPx = _compactLayout ? 1600 : 1920;
                _workHeightPx = _compactLayout ? 900 : 1048;
                _targetScreenX = _compactLayout ? 309 : 0;
                _targetScreenY = _compactLayout ? -900 : 32;
                _displayLabel = _compactLayout ? "МАЛЫЙ ДИСПЛЕЙ" : "ДИСПЛЕЙ 1";
                Title = "REDLINE Control — " + (_compactLayout ? "малый дисплей 1600×900" : "дисплей 1 1920×1080");
                Ui.TextMode = _compactLayout ? TextFormattingMode.Ideal : TextFormattingMode.Display;
                Left = -6000;
                Top = 0;
                Width = _workWidthPx;
                Height = _workHeightPx;
                return;
            }
            try
            {
                Forms.Screen target = SelectTargetScreen();
                Drawing.Rectangle bounds = target.Bounds;
                Drawing.Rectangle wa = target.WorkingArea;
                double dpi = 96.0;
                using (Drawing.Graphics g = Drawing.Graphics.FromHwnd(IntPtr.Zero)) { dpi = g.DpiX; }
                double scale = dpi / 96.0;
                _displayWidthPx = bounds.Width;
                _displayHeightPx = bounds.Height;
                _displayTopPx = wa.Top;
                _compactLayout = wa.Width < 1800 || wa.Height < 1000;
                _displayLabel = _compactLayout ? "МАЛЫЙ ДИСПЛЕЙ" : "ДИСПЛЕЙ 1";
                _displayWorkWidthPx = wa.Width;
                _displayWorkHeightPx = wa.Height;
                _displayWorkX = wa.Left;
                _displayWorkY = wa.Top;
                // On the small display the dashboard is a true full-screen panel:
                // it also covers the 32 px shell bar, so no strip remains above it.
                Drawing.Rectangle placement = _compactLayout ? bounds : wa;
                _workWidthPx = placement.Width;
                _workHeightPx = placement.Height;
                _targetScreenX = placement.Left;
                _targetScreenY = placement.Top;
                Title = _compactLayout
                    ? string.Format(Palette.Ru, "REDLINE Control — малый дисплей {0}×{1}", bounds.Width, bounds.Height)
                    : string.Format(Palette.Ru, "REDLINE Control — дисплей 1 {0}×{1}", bounds.Width, bounds.Height);
                Ui.TextMode = _compactLayout ? TextFormattingMode.Ideal : TextFormattingMode.Display;
                Left = placement.Left / scale;
                Top = placement.Top / scale;
                Width = placement.Width / scale;
                Height = placement.Height / scale;
            }
            catch
            {
                _compactLayout = false;
                _displayLabel = "ДИСПЛЕЙ 1";
                _displayWidthPx = 1920;
                _displayHeightPx = 1080;
                _workWidthPx = 1920;
                _workHeightPx = 1048;
                _targetScreenX = 0;
                _targetScreenY = 32;
                _displayWorkWidthPx = 1920;
                _displayWorkHeightPx = 1048;
                _displayWorkX = 0;
                _displayWorkY = 32;
                Ui.TextMode = TextFormattingMode.Display;
                Title = "REDLINE Control — дисплей 1";
                Left = 0;
                Top = 32;
                Width = 1920;
                Height = 1048;
            }
        }

        private static Forms.Screen SelectTargetScreen()
        {
            Forms.Screen[] screens = Forms.Screen.AllScreens;
            if (screens == null || screens.Length == 0) return Forms.Screen.PrimaryScreen;
            Forms.Screen smallest = screens[0];
            long bestArea = (long)smallest.Bounds.Width * smallest.Bounds.Height;
            foreach (Forms.Screen sc in screens)
            {
                long area = (long)sc.Bounds.Width * sc.Bounds.Height;
                if (area < bestArea)
                {
                    bestArea = area;
                    smallest = sc;
                }
            }
            return smallest;
        }

        private void BuildUi()
        {
            _root = new Grid();
            _root.Background = Palette.B(8, 9, 12);
            _backdrop = new Backdrop();
            _root.Children.Add(_backdrop);

            Grid main = new Grid();
            main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(_compactLayout ? 64 : 86) });
            main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(_compactLayout ? 32 : 46) });
            _root.Children.Add(main);
            main.Children.Add(BuildHeader());
            _pageHost = new Grid();
            _pageHost.Margin = _compactLayout ? new Thickness(16, 12, 16, 12) : new Thickness(28, 14, 28, 10);
            Grid.SetRow(_pageHost, 1);
            main.Children.Add(_pageHost);
            main.Children.Add(BuildFooter());

            BuildOverview();
            BuildCoolingPage();
            BuildSystemPage();
            BuildStoragePage();
            BuildNetworkPage();
            BuildControlPage();
            _pageCanvas = new Grid();
            _pageCanvas.Width = 1864;
            _pageCanvas.Height = 892;
            _pageCanvas.HorizontalAlignment = HorizontalAlignment.Left;
            _pageCanvas.VerticalAlignment = VerticalAlignment.Top;
            foreach (KeyValuePair<string, Grid> kv in _pages)
            {
                kv.Value.Visibility = kv.Key == _currentPage ? Visibility.Visible : Visibility.Collapsed;
                _pageCanvas.Children.Add(kv.Value);
            }
            Viewbox pageView = new Viewbox();
            pageView.Stretch = Stretch.Uniform;
            pageView.StretchDirection = StretchDirection.DownOnly;
            pageView.HorizontalAlignment = HorizontalAlignment.Center;
            pageView.VerticalAlignment = VerticalAlignment.Center;
            pageView.Child = _pageCanvas;
            _pageHost.Children.Add(pageView);

            BuildModalLayer();
            BuildToast();
            BuildGameLayer();
            Content = _root;
            UpdateHeaderText();
            SetActiveNav("overview", false);
            _headerStatus.Set("Ожидание данных", Palette.AmberColor);
        }

        private Border BuildHeader()
        {
            bool c = _compactLayout;
            Border header = new Border();
            header.Height = c ? 64 : 86;
            DesktopPalette th = DesktopPalette.Current;
            Color headerTop = th != null ? Palette.Mix(th.DarkBase, th.Primary, 0.18) : Color.FromRgb(15, 16, 23);
            header.Background = Palette.Grad(headerTop, Color.FromArgb(226, 10, 12, 17), 90);
            header.BorderBrush = Palette.A(255, 255, 255, 22);
            header.BorderThickness = new Thickness(0, 0, 0, 1);
            Grid.SetRow(header, 0);
            Grid g = new Grid();
            g.Margin = c ? new Thickness(16, 0, 12, 0) : new Thickness(28, 0, 22, 0);
            // Equal star side columns keep navigation exactly centered on the screen.
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Brand
            StackPanel brand = new StackPanel();
            brand.Orientation = Orientation.Horizontal;
            brand.VerticalAlignment = VerticalAlignment.Center;
            brand.HorizontalAlignment = HorizontalAlignment.Left;
            Border logo = new Border();
            logo.Width = c ? 34 : 43;
            logo.Height = c ? 34 : 43;
            logo.CornerRadius = new CornerRadius(c ? 10 : 13);
            logo.Background = Palette.Grad(new Color[] { Color.FromRgb(255, 82, 93), Color.FromRgb(255, 45, 70), Color.FromRgb(192, 19, 48) }, new double[] { 0, 0.55, 1 }, 45);
            logo.BorderBrush = Palette.A(255, 120, 120, 80);
            logo.BorderThickness = new Thickness(1);
            logo.Effect = null;
            Grid logoGrid = new Grid();
            TextBlock r = Ui.Txt("R", c ? 21.5 : 27, FontWeights.Bold, Palette.White, "Bahnschrift");
            r.FontStyle = FontStyles.Italic;
            r.HorizontalAlignment = HorizontalAlignment.Center;
            r.VerticalAlignment = VerticalAlignment.Center;
            r.Margin = new Thickness(0, c ? -2 : -3, 0, 0);
            logoGrid.Children.Add(r);
            Border slash = new Border();
            slash.Width = c ? 3 : 4;
            slash.Height = c ? 22 : 28;
            slash.Background = Palette.A(255, 255, 255, 150);
            slash.CornerRadius = new CornerRadius(2);
            slash.RenderTransform = new RotateTransform(24);
            slash.HorizontalAlignment = HorizontalAlignment.Right;
            slash.VerticalAlignment = VerticalAlignment.Bottom;
            slash.Margin = new Thickness(0, 0, c ? 7 : 9, c ? 3 : 4);
            logoGrid.Children.Add(slash);
            logo.Child = logoGrid;
            brand.Children.Add(logo);
            StackPanel brandText = new StackPanel();
            brandText.Margin = new Thickness(c ? 10 : 12, 0, 0, 0);
            brandText.VerticalAlignment = VerticalAlignment.Center;
            TextBlock brandName = Ui.Txt("REDLINE", c ? 18.5 : 21.5, FontWeights.SemiBold, Palette.Text, "Bahnschrift");
            brandName.LineHeight = c ? 20 : 23;
            brandText.Children.Add(brandName);
            TextBlock brandSub = Ui.Txt("CONTROL CENTER", c ? 8.3 : 9.2, FontWeights.SemiBold, Palette.Muted);
            brandSub.Margin = new Thickness(1, c ? 1 : 2, 0, 0);
            brandText.Children.Add(brandSub);
            brand.Children.Add(brandText);
            Grid.SetColumn(brand, 0);
            g.Children.Add(brand);

            // Navigation
            StackPanel nav = new StackPanel();
            nav.Orientation = Orientation.Horizontal;
            nav.HorizontalAlignment = HorizontalAlignment.Center;
            nav.VerticalAlignment = VerticalAlignment.Center;
            string[,] items = new string[,]
            {
                { "overview", "Обзор", "overview" },
                { "cooling", "Охлаждение", "cooling" },
                { "system", "Система", "system" },
                { "storage", "Накопители", "storage" },
                { "network", "Сеть", "network" },
                { "control", "Управление", "control" }
            };
            _navIconSize = c ? 15 : 17;
            for (int i = 0; i < items.GetLength(0); i++)
            {
                string id = items[i, 0];
                RButton nb = BuildNavButton(id, items[i, 1], items[i, 2]);
                nb.Margin = new Thickness(c ? 1.5 : 2, 0, c ? 1.5 : 2, 0);
                nav.Children.Add(nb);
                _navButtons[id] = nb;
            }
            Grid.SetColumn(nav, 1);
            g.Children.Add(nav);

            // Right cluster: status, time, window actions
            StackPanel right = new StackPanel();
            right.Orientation = Orientation.Horizontal;
            right.VerticalAlignment = VerticalAlignment.Center;
            right.HorizontalAlignment = HorizontalAlignment.Right;
            _headerStatus = new StatePill(c ? 10.3 : 11.5);
            _headerStatus.Margin = new Thickness(0, 0, c ? 11 : 18, 0);
            right.Children.Add(_headerStatus);

            StackPanel clock = new StackPanel();
            clock.VerticalAlignment = VerticalAlignment.Center;
            clock.Margin = new Thickness(0, 0, c ? 11 : 16, 0);
            _timeText = Ui.Number("00:00", c ? 23 : 26, Palette.Text);
            _timeText.TextAlignment = TextAlignment.Right;
            _timeText.LineHeight = c ? 24 : 27;
            _timeText.Height = c ? 26 : 29;
            _dateText = Ui.Txt("", c ? 9.4 : 10.5, FontWeights.Normal, Palette.Muted);
            _dateText.TextAlignment = TextAlignment.Right;
            _dateText.Margin = new Thickness(0, c ? 0 : 1, 0, 0);
            clock.Children.Add(_timeText);
            clock.Children.Add(_dateText);
            right.Children.Add(clock);

            _headerIconSize = c ? 15 : 18;
            double buttonSize = c ? 31 : 36;
            _pinButton = Ui.IconButton("pin", "Поверх всех окон", OnPinClick, _settings.Topmost, buttonSize, _headerIconSize);
            _pinButton.Margin = new Thickness(c ? 1 : 2, 0, c ? 1 : 2, 0);
            right.Children.Add(_pinButton);
            _settingsHeaderButton = Ui.IconButton("settings", "Настройки", OnSettingsClick, false, buttonSize, _headerIconSize);
            _settingsHeaderButton.Margin = new Thickness(c ? 1 : 2, 0, c ? 1 : 2, 0);
            right.Children.Add(_settingsHeaderButton);
            RButton game = Ui.IconButton("gamepad", "Игровой режим", delegate { ToggleGamePreview(); }, false, buttonSize, _headerIconSize);
            game.Margin = new Thickness(c ? 1 : 2, 0, c ? 1 : 2, 0);
            right.Children.Add(game);
            RButton minimize = Ui.IconButton("minimize", "Свернуть в трей", OnMinimizeClick, false, buttonSize, _headerIconSize);
            minimize.Margin = new Thickness(c ? 1 : 2, 0, 0, 0);
            right.Children.Add(minimize);
            Grid.SetColumn(right, 2);
            g.Children.Add(right);

            _headerAccent = new Border();
            _headerAccent.Height = 3;
            _headerAccent.VerticalAlignment = VerticalAlignment.Bottom;
            _headerAccent.HorizontalAlignment = HorizontalAlignment.Stretch;
            _headerAccent.IsHitTestVisible = false;
            Grid.SetColumnSpan(_headerAccent, 3);
            g.Children.Add(_headerAccent);
            header.Child = g;
            ApplySectionAccent(_currentPage);
            return header;
        }

        private RButton BuildNavButton(string id, string title, string icon)
        {
            bool c = _compactLayout;
            RButton b = new RButton();
            b.Height = c ? 34 : 42;
            b.CornerRadius = new CornerRadius(c ? 11 : 13);
            b.Padding = c ? new Thickness(11, 0, 12, 0) : new Thickness(14, 0, 15, 0);
            b.SetPalette(Brushes.Transparent, Palette.A(255, 255, 255, 14), Palette.A(255, 255, 255, 26), Brushes.Transparent, Palette.A(255, 255, 255, 18), Palette.A(255, 255, 255, 30));
            StackPanel sp = new StackPanel();
            sp.Orientation = Orientation.Horizontal;
            sp.VerticalAlignment = VerticalAlignment.Center;
            sp.Children.Add(Ui.Icon(icon, _navIconSize, Palette.MutedColor));
            sp.Children.Add(new Border { Width = c ? 6 : 8 });
            TextBlock tb = Ui.Txt(title, c ? 12.0 : 13.0, FontWeights.SemiBold, Palette.Muted);
            tb.VerticalAlignment = VerticalAlignment.Center;
            tb.TextTrimming = TextTrimming.None;
            sp.Children.Add(tb);
            b.Child = sp;
            b.Click += delegate { Navigate(id); };
            _navPanels[id] = sp;
            _navTexts[id] = tb;
            _navIcons[id] = icon;
            return b;
        }

        private Border BuildFooter()
        {
            bool c = _compactLayout;
            Border footer = new Border();
            footer.Height = c ? 32 : 46;
            DesktopPalette ft = DesktopPalette.Current;
            Color footerTop = ft != null ? Palette.Mix(ft.DarkBase, ft.Tertiary, 0.12) : Color.FromRgb(9, 11, 17);
            footer.Background = Palette.Grad(Color.FromArgb(232, 7, 9, 13), footerTop, 90);
            footer.BorderBrush = Palette.A(255, 255, 255, 16);
            footer.BorderThickness = new Thickness(0, 1, 0, 0);
            Grid.SetRow(footer, 2);
            Grid g = new Grid();
            g.Margin = c ? new Thickness(16, 0, 16, 0) : new Thickness(28, 0, 28, 0);
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel left = new StackPanel();
            left.Orientation = Orientation.Horizontal;
            left.VerticalAlignment = VerticalAlignment.Center;
            _liveDot = Ui.Dot(Palette.GreenColor, c ? 6 : 7);
            _liveDot.Margin = new Thickness(0, 0, c ? 6 : 8, 0);
            left.Children.Add(_liveDot);
            TextBlock live = Ui.Txt("LIVE", c ? 9.3 : 10.5, FontWeights.SemiBold, Palette.Green);
            live.VerticalAlignment = VerticalAlignment.Center;
            left.Children.Add(live);
            _footerUpdated = Ui.Txt("обновление…", c ? 9.7 : 11, FontWeights.Normal, Palette.Dim);
            _footerUpdated.Margin = new Thickness(c ? 9 : 12, 0, 0, 0);
            _footerUpdated.VerticalAlignment = VerticalAlignment.Center;
            left.Children.Add(_footerUpdated);
            Grid.SetColumn(left, 0);
            g.Children.Add(left);

            _footerCenter = Ui.Txt(string.Format(Palette.Ru, "{0}  ·  {1} × {2}  ·  REDLINE CONTROL {3}", _displayLabel, _displayWidthPx, _displayHeightPx, AppVersion), c ? 8.7 : 10, FontWeights.SemiBold, Palette.Dim);
            _footerCenter.HorizontalAlignment = HorizontalAlignment.Center;
            _footerCenter.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_footerCenter, 1);
            g.Children.Add(_footerCenter);

            StackPanel right = new StackPanel();
            right.Orientation = Orientation.Horizontal;
            right.HorizontalAlignment = HorizontalAlignment.Right;
            right.VerticalAlignment = VerticalAlignment.Center;
            right.Children.Add(Ui.Icon("shield", c ? 12.5 : 14, Palette.DimColor));
            _footerSource = Ui.Txt("Источник данных: ожидание", c ? 9.5 : 11, FontWeights.Normal, Palette.Dim);
            _footerSource.Margin = new Thickness(c ? 6 : 7, 0, 0, 0);
            _footerSource.VerticalAlignment = VerticalAlignment.Center;
            right.Children.Add(_footerSource);
            Grid.SetColumn(right, 2);
            g.Children.Add(right);
            footer.Child = g;
            return footer;
        }

        private void BuildModalLayer()
        {
            _modalOverlay = new Grid();
            _modalOverlay.Background = new SolidColorBrush(Color.FromArgb(184, 4, 5, 8));
            _modalOverlay.Visibility = Visibility.Collapsed;
            Panel.SetZIndex(_modalOverlay, 50);
            _modalOverlay.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.OriginalSource == _modalOverlay) CloseModal();
            };
            _modalPanel = new Border();
            _modalPanel.CornerRadius = new CornerRadius(22);
            _modalPanel.BorderBrush = Palette.A(255, 255, 255, 36);
            _modalPanel.BorderThickness = new Thickness(1);
            _modalPanel.Background = Palette.Grad(Color.FromRgb(24, 27, 36), Color.FromRgb(12, 14, 20), 90);
            _modalPanel.Padding = new Thickness(28, 26, 28, 24);
            _modalPanel.HorizontalAlignment = HorizontalAlignment.Center;
            _modalPanel.VerticalAlignment = VerticalAlignment.Center;
            _modalPanel.MinWidth = 720;
            _modalOverlay.Children.Add(_modalPanel);
            _root.Children.Add(_modalOverlay);
        }

        private void BuildToast()
        {
            _toast = new Border();
            _toast.CornerRadius = new CornerRadius(13);
            _toast.Background = new SolidColorBrush(Color.FromArgb(245, 22, 25, 34));
            _toast.BorderBrush = Palette.A(255, 255, 255, 44);
            _toast.BorderThickness = new Thickness(1);
            _toast.Padding = new Thickness(16, 11, 16, 12);
            _toast.HorizontalAlignment = HorizontalAlignment.Right;
            _toast.VerticalAlignment = VerticalAlignment.Bottom;
            _toast.Margin = new Thickness(0, 0, 32, 62);
            _toast.Visibility = Visibility.Collapsed;
            _toast.IsHitTestVisible = false;
            Panel.SetZIndex(_toast, 80);
            _toastText = Ui.Txt("", 12.5, FontWeights.SemiBold, Palette.Text);
            _toast.Child = _toastText;
            _root.Children.Add(_toast);
            _toastTimer = new DispatcherTimer();
            _toastTimer.Interval = TimeSpan.FromSeconds(3.2);
            _toastTimer.Tick += delegate { _toastTimer.Stop(); _toast.Visibility = Visibility.Collapsed; };
        }

        private void InitTray()
        {
            try
            {
                _tray = new Forms.NotifyIcon();
                try { _tray.Icon = Drawing.Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location); } catch { _tray.Icon = Drawing.SystemIcons.Application; }
                _tray.Text = "REDLINE Control";
                Forms.ContextMenuStrip menu = new Forms.ContextMenuStrip();
                Forms.ToolStripMenuItem open = new Forms.ToolStripMenuItem("Открыть REDLINE Control");
                open.Font = new Drawing.Font(open.Font, Drawing.FontStyle.Bold);
                open.Click += delegate { Dispatcher.BeginInvoke(new Action(ShowFromTray)); };
                menu.Items.Add(open);
                Forms.ToolStripMenuItem settings = new Forms.ToolStripMenuItem("Настройки…");
                settings.Click += delegate { Dispatcher.BeginInvoke(new Action(delegate { ShowFromTray(); OpenSettings(); })); };
                menu.Items.Add(settings);
                menu.Items.Add(new Forms.ToolStripSeparator());
                Forms.ToolStripMenuItem exit = new Forms.ToolStripMenuItem("Выход из REDLINE");
                exit.Click += delegate { Dispatcher.BeginInvoke(new Action(ExitApplication)); };
                menu.Items.Add(exit);
                _tray.ContextMenuStrip = menu;
                _tray.DoubleClick += delegate { Dispatcher.BeginInvoke(new Action(ShowFromTray)); };
                _tray.Visible = true;
            }
            catch { }
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\RedlineControlShow");
                _showThreadRunning = true;
                _showEventThread = new Thread(ShowEventLoop);
                _showEventThread.IsBackground = true;
                _showEventThread.Name = "RedlineShowListener";
                _showEventThread.Start();
            }
            catch { }
            InitializeControlData();
            RefreshAudioFromSystem(true);
            RefreshPlans(true);
            StartTelemetry();
            CleanupOrphanPresentMon();
            StartGameMetrics();
            _clockTimer = new DispatcherTimer();
            _clockTimer.Interval = TimeSpan.FromMilliseconds(500);
            _clockTimer.Tick += delegate
            {
                UpdateHeaderText();
                if (_lastSnapshotAt != DateTime.MinValue && (DateTime.Now - _lastSnapshotAt).TotalSeconds > 5)
                {
                    _headerStatus.Set("Данные устарели", Palette.AmberColor);
                    _liveDot.Background = Palette.Amber;
                }
            };
            _clockTimer.Start();
            UpdateSwitches();
            if (!_previewMode) EnsureAboveShellBars();
        }

        private void StartTelemetry()
        {
            _telemetry = new TelemetryService();
            _telemetry.SnapshotUpdated += OnTelemetrySnapshot;
            _telemetry.Start();
        }

        private void OnTelemetrySnapshot(TelemetrySnapshot s)
        {
            if (_closing) return;
            try
            {
                Dispatcher.BeginInvoke(new Action<TelemetrySnapshot>(ApplySnapshot), s);
            }
            catch { }
        }

        private void ApplySnapshot(TelemetrySnapshot s)
        {
            if (_closing) return;
            if (_publicPreview) ApplyPublicMask(s);
            _snap = s;
            _lastSnapshotAt = DateTime.Now;
            _tickCount++;
            if (_gameRuntime != null) _gameRuntime.SetGateway(s.NetGateway);
            UpdateClocks();
            UpdateChromeFromSnapshot(s);
            UpdateOverview(s);
            UpdateOverviewHero(s);
            UpdateCooling(s);
            UpdateSystemPage(s);
            UpdateStorage(s);
            UpdateNetwork(s);
            UpdateControl(s);
            UpdateGameHudMetrics(s);
            ProcessAlerts(s);
            if (_tickCount % 2 == 0) RefreshAudioFromSystem(false);
            if ((DateTime.Now - _plansRefreshed).TotalSeconds > 20) RefreshPlans(false);
            UpdateTray(s);
            if (_tickCount % 5 == 0) WriteHeartbeat(s);
        }

        private static void ApplyPublicMask(TelemetrySnapshot s)
        {
            // Documentation screenshots must never expose the real local network identity.
            s.NetIPv4 = "192.168.1.42";
            s.NetGateway = "192.168.1.1";
            s.NetDns = "192.168.1.1";
            s.NetMac = "A4:5E:60:11:22:33";
            s.MachineName = "WORKSTATION";
            s.UserName = "user";
            foreach (NetworkAdapterInfo a in s.NetworkAdapters)
            {
                a.IPv4 = "192.168.1.42";
                a.Gateway = "192.168.1.1";
                a.Mac = "A4:5E:60:11:22:33";
            }
        }

        private void WriteHeartbeat(TelemetrySnapshot s)
        {
            if (_previewMode) return;
            try
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RedlineControl");
                Directory.CreateDirectory(dir);
                List<string> lines = new List<string>();
                lines.Add("app=REDLINE Control " + AppVersion);
                lines.Add("pid=" + Process.GetCurrentProcess().Id);
                lines.Add("time=" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", Palette.Ru));
                lines.Add("sample_time=" + s.Time.ToString("yyyy-MM-dd HH:mm:ss", Palette.Ru));
                lines.Add("sensor_source=" + s.SensorSource);
                lines.Add("elevated=" + s.IsElevated);
                lines.Add("window_left=" + Left.ToString("0.#", Palette.Ru) + " window_top=" + Top.ToString("0.#", Palette.Ru) + " window_width=" + ActualWidth.ToString("0.#", Palette.Ru) + " window_height=" + ActualHeight.ToString("0.#", Palette.Ru));
                lines.Add("window_state=" + WindowState + " topmost=" + Topmost + " visibility=" + Visibility);
                lines.Add("target_display=" + _displayLabel + " resolution=" + _displayWidthPx + "x" + _displayHeightPx + " px");
                lines.Add("target_window_rect=" + _targetScreenX + "," + _targetScreenY + " " + _workWidthPx + "x" + _workHeightPx + " px");
                lines.Add("desktop_working_area=" + _displayWorkX + "," + _displayWorkY + " " + _displayWorkWidthPx + "x" + _displayWorkHeightPx + " px");
                lines.Add("layout_mode=" + (_compactLayout ? (_workHeightPx == _displayHeightPx && _workWidthPx == _displayWidthPx ? "compact-fullscreen" : "compact-scaled") : "full"));
                GameSessionInfo game = _gameRuntime != null ? _gameRuntime.ActiveGame : null;
                lines.Add("game_mode=" + (_gameHudActive ? (_gameHudManual ? "manual" : "auto") : "off"));
                lines.Add("game_name=" + (game != null ? game.Name : (_gameHudManual ? "preview" : "none")));
                lines.Add("game_fps=" + (_gameRuntime != null && !double.IsNaN(_gameRuntime.LatestFps) ? _gameRuntime.LatestFps.ToString("0", Palette.Ru) : "—"));
                lines.Add("game_ping_ms=" + (_gameRuntime != null && !double.IsNaN(_gameRuntime.LatestPingMs) ? _gameRuntime.LatestPingMs.ToString("0", Palette.Ru) : "—"));
                lines.Add("desktop_theme=" + (DesktopPalette.Current != null && DesktopPalette.Current.HasWallpaper ? "wallpaper" : "accent"));
                lines.Add("cpu_temp_c=" + Ui.FormatTempNumber(s.CpuTemp) + " cpu_load_pct=" + s.CpuLoad.ToString("0.0", Palette.Ru) + " cpu_power_w=" + s.CpuPowerW.ToString("0.00", Palette.Ru));
                lines.Add("gpu_temp_c=" + Ui.FormatTempNumber(s.GpuTemp) + " gpu_load_pct=" + s.GpuLoad.ToString("0.0", Palette.Ru));
                lines.Add("ram_used_pct=" + s.RamPercent.ToString("0.0", Palette.Ru) + " processes=" + s.ProcessCount);
                lines.Add("top_process_samples=" + s.TopProcesses.Count + " history_samples=" + s.HistCpuLoad.Length);
                File.WriteAllText(Path.Combine(dir, "status.txt"), string.Join("\r\n", lines.ToArray()) + "\r\n", System.Text.Encoding.UTF8);
            }
            catch { }
        }

        private void UpdateHeaderText()
        {
            DateTime now = DateTime.Now;
            if (_timeText != null) _timeText.Text = now.ToString("HH:mm", Palette.Ru);
            if (_dateText != null)
            {
                string d = now.ToString("d MMMM, dddd", Palette.Ru);
                d = d.Replace(".", "");
                if (d.Length > 0) d = char.ToUpper(d[0], Palette.Ru) + d.Substring(1);
                _dateText.Text = d;
            }
        }

        private void UpdateClocks()
        {
            UpdateHeaderText();
        }

        private void UpdateChromeFromSnapshot(TelemetrySnapshot s)
        {
            double cpuCrit = Math.Min(100, _settings.CpuWarn + 8);
            double gpuCrit = Math.Min(100, _settings.GpuWarn + 8);
            bool cpuHot = s.CpuTempAvailable && s.CpuTemp >= _settings.CpuWarn;
            bool cpuCritHot = s.CpuTempAvailable && s.CpuTemp >= cpuCrit;
            bool gpuHot = !double.IsNaN(s.GpuTemp) && s.GpuTemp >= _settings.GpuWarn;
            bool gpuCritHot = !double.IsNaN(s.GpuTemp) && s.GpuTemp >= gpuCrit;
            if (cpuCritHot || gpuCritHot) _headerStatus.Set("Критический нагрев", Palette.RedColor);
            else if (cpuHot || gpuHot) _headerStatus.Set("Повышенная температура", Palette.AmberColor);
            else if (s.CpuTempAvailable) _headerStatus.Set("Система в норме", Palette.GreenColor);
            else _headerStatus.Set("Ограниченный мониторинг", Palette.AmberColor);
            _liveDot.Background = Palette.Green;
            _footerUpdated.Text = "обновлено " + s.Time.ToString("HH:mm:ss", Palette.Ru) + "  ·  интервал 1 с";
            _footerSource.Text = "Источник: " + s.SensorSource;
            if (!string.IsNullOrEmpty(s.SensorHint))
            {
                _footerSource.Text = "Внимание: " + s.SensorHint;
                _footerSource.Foreground = Palette.Amber;
            }
            else _footerSource.Foreground = Palette.Dim;
        }

        private void OnPinClick(object sender, EventArgs e)
        {
            SetTopmost(!_settings.Topmost);
        }

        private void SetTopmost(bool top)
        {
            _settings.Topmost = top;
            _settings.Save();
            Topmost = top;
            EnsureAboveShellBars();
            ButtonState.SetIconButton(_pinButton, "pin", top, _headerIconSize);
            if (_swTopmost != null) _swTopmost.SetOnSilent(top);
            ShowToast(top ? "Окно закреплено поверх всех окон" : "Закрепление снято");
        }

        private void OnSettingsClick(object sender, EventArgs e)
        {
            OpenSettings();
        }

        private void OnMinimizeClick(object sender, EventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                if (_modalOpen)
                {
                    CloseModal();
                    e.Handled = true;
                }
                else if (_gameHudActive)
                {
                    OnHudExitClick(null, EventArgs.Empty);
                    e.Handled = true;
                }
            }
        }

        public void ShowFromTray()
        {
            if (_closing) return;
            if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
            Show();
            Activate();
            Topmost = _settings.Topmost;
            EnsureAboveShellBars();
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

        private void EnsureAboveShellBars()
        {
            if (_previewMode || !Topmost) return;
            try
            {
                IntPtr hwnd = new WindowInteropHelper(this).Handle;
                if (hwnd == IntPtr.Zero) return;
                // Put the topmost dashboard at the head of the topmost band. On the
                // small full-screen display this covers the 32 px shell toolbar;
                // other displays and their toolbars are not touched.
                SetWindowPos(hwnd, new IntPtr(-1), 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0010 | 0x0040);
            }
            catch { }
        }

        private void ShowEventLoop()
        {
            try
            {
                while (_showThreadRunning)
                {
                    if (_showEvent.WaitOne(500))
                    {
                        Dispatcher.BeginInvoke(new Action(ShowFromTray));
                    }
                }
            }
            catch { }
        }

        private void ExitApplication()
        {
            _reallyExit = true;
            Close();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            _closing = true;
            base.OnClosing(e);
        }

        protected override void OnClosed(EventArgs e)
        {
            _showThreadRunning = false;
            try { if (_showEvent != null) _showEvent.Set(); } catch { }
            try { if (_showEventThread != null) _showEventThread.Join(600); } catch { }
            try { if (_telemetry != null) { _telemetry.SnapshotUpdated -= OnTelemetrySnapshot; _telemetry.Dispose(); } } catch { }
            try { if (_tray != null) { _tray.Visible = false; _tray.Dispose(); } } catch { }
            try { if (_clockTimer != null) _clockTimer.Stop(); } catch { }
            try { if (_toastTimer != null) _toastTimer.Stop(); } catch { }
            try { if (_gameTimer != null) _gameTimer.Stop(); } catch { }
            try { if (_gameRuntime != null) { _gameRuntime.GameStarted -= OnGameStarted; _gameRuntime.GameExited -= OnGameExited; _gameRuntime.Dispose(); } } catch { }
            try { WakeLockService.Set(false); } catch { }
            base.OnClosed(e);
        }

        private void Navigate(string id)
        {
            if (!_pages.ContainsKey(id)) return;
            _currentPage = id;
            foreach (KeyValuePair<string, Grid> kv in _pages) kv.Value.Visibility = kv.Key == id ? Visibility.Visible : Visibility.Collapsed;
            SetActiveNav(id, true);
            ApplySectionAccent(id);
            if (id == "control")
            {
                RefreshAudioFromSystem(true);
                RefreshPlans(true);
            }
        }

        private void SetActiveNav(string id, bool animate)
        {
            foreach (string key in _navButtons.Keys)
            {
                bool active = key == id;
                RButton b = _navButtons[key];
                if (active)
                {
                    Color sc = SectionColor(key);
                    Color scHot = Palette.Mix(sc, Colors.White, 0.22);
                    Color scDark = Palette.Mix(sc, Colors.Black, 0.18);
                    b.SetPalette(
                        Palette.Grad(sc, scHot, 0),
                        Palette.Grad(scHot, Palette.Mix(sc, Colors.White, 0.42), 0),
                        Palette.Grad(scDark, Palette.Mix(sc, Colors.Black, 0.30), 0),
                        Palette.A(sc, 120), Palette.A(sc, 160), Palette.A(sc, 180));
                    b.Effect = Ui.IosShadow(sc, 0.30, 10, 1);
                }
                else
                {
                    b.SetPalette(Brushes.Transparent, Palette.A(255, 255, 255, 14), Palette.A(255, 255, 255, 26), Brushes.Transparent, Palette.A(255, 255, 255, 18), Palette.A(255, 255, 255, 30));
                    b.Effect = null;
                }
                TextBlock tb = _navTexts[key];
                tb.Foreground = active ? Palette.White : Palette.Muted;
                StackPanel sp = _navPanels[key];
                if (sp.Children.Count > 0)
                {
                    sp.Children.RemoveAt(0);
                    sp.Children.Insert(0, Ui.Icon(_navIcons[key], _navIconSize, active ? Colors.White : Palette.MutedColor));
                }
            }
        }

        private void ShowToast(string message, Color? color = null, double seconds = 3.2)
        {
            if (_toast == null || _toastText == null) return;
            _toastText.Text = message ?? "";
            Color c = color ?? Palette.AccentColor;
            _toast.BorderBrush = Palette.A(c, 130);
            _toastText.Foreground = Palette.B(Palette.Mix(c, Colors.White, 0.48));
            _toast.Visibility = Visibility.Visible;
            _toastTimer.Stop();
            _toastTimer.Interval = TimeSpan.FromSeconds(seconds);
            _toastTimer.Start();
        }

        private void CloseModal()
        {
            _modalOpen = false;
            _modalOverlay.Visibility = Visibility.Collapsed;
            _modalPanel.Child = null;
        }

        private void OpenModal(UIElement content)
        {
            _modalOpen = true;
            _modalPanel.Child = content;
            _modalOverlay.Visibility = Visibility.Visible;
        }

        private void UpdateTray(TelemetrySnapshot s)
        {
            if (_tray == null) return;
            try
            {
                string tip = "REDLINE";
                if (s.CpuTempAvailable) tip += string.Format(Palette.Ru, " · CPU {0:0}°C", s.CpuTemp);
                if (!double.IsNaN(s.GpuTemp)) tip += string.Format(Palette.Ru, " · GPU {0:0}°C", s.GpuTemp);
                if (tip.Length > 62) tip = tip.Substring(0, 62);
                _tray.Text = tip;
            }
            catch { }
        }

        private void ProcessAlerts(TelemetrySnapshot s)
        {
            if (!_settings.AlertsEnabled)
            {
                _cpuAlertState = 0;
                _gpuAlertState = 0;
                return;
            }
            if (_gameHudActive && _settings.GameDoNotDisturb)
            {
                _cpuAlertState = 0;
                _gpuAlertState = 0;
                return;
            }
            double cpuCrit = Math.Min(100, _settings.CpuWarn + 8);
            double gpuCrit = Math.Min(100, _settings.GpuWarn + 8);
            if (s.CpuTempAvailable)
            {
                int newState = s.CpuTemp >= cpuCrit ? 2 : (s.CpuTemp >= _settings.CpuWarn ? 1 : 0);
                if (newState > _cpuAlertState)
                {
                    string title = newState == 2 ? "REDLINE · перегрев CPU" : "REDLINE · высокая температура CPU";
                    string msg = string.Format(Palette.Ru, "Пакет CPU: {0:0}°C при пороге {1:0}°C. Проверьте вентиляцию и нагрузку.", s.CpuTemp, _settings.CpuWarn);
                    NotifyAlert(title, msg, newState == 2);
                }
                _cpuAlertState = newState;
            }
            if (!double.IsNaN(s.GpuTemp))
            {
                int newState = s.GpuTemp >= gpuCrit ? 2 : (s.GpuTemp >= _settings.GpuWarn ? 1 : 0);
                if (newState > _gpuAlertState)
                {
                    string title = newState == 2 ? "REDLINE · перегрев GPU" : "REDLINE · высокая температура GPU";
                    string msg = string.Format(Palette.Ru, "Ядро GPU: {0:0}°C при пороге {1:0}°C. Проверьте охлаждение видеокарты.", s.GpuTemp, _settings.GpuWarn);
                    NotifyAlert(title, msg, newState == 2);
                }
                _gpuAlertState = newState;
            }
        }

        private void NotifyAlert(string title, string message, bool critical)
        {
            ShowToast(message, critical ? Palette.RedColor : Palette.AmberColor);
            try
            {
                if (_tray != null) _tray.ShowBalloonTip(6000, title, message, critical ? Forms.ToolTipIcon.Error : Forms.ToolTipIcon.Warning);
            }
            catch { }
        }

        internal TelemetrySnapshot CurrentSnapshot { get { return _snap; } }
        internal AudioInfo AudioInfoForPreview { get { return _audioInfo; } }
        internal int PlanCountForPreview { get { return _plans.Count; } }
        internal void PreviewNavigate(string id) { Navigate(id); }
        internal void PreviewOpenSettings() { OpenSettings(); }
        internal void PreviewCloseModal() { CloseModal(); }
        internal void PreviewConfirmPower(string mode) { ConfirmPower(mode); }

        internal void RenderToPng(string path)
        {
            _root.UpdateLayout();
            int w = Math.Max(1, (int)Math.Round(_root.ActualWidth));
            int h = Math.Max(1, (int)Math.Round(_root.ActualHeight));
            RenderTargetBitmap bitmap = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(_root);
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                encoder.Save(fs);
            }
        }
    }
}
