using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace RedlineControl
{
    public partial class MainWindow
    {
        private StatePill _ctlVolumeState;
        private TextBlock _ctlAppMem;

        private void BuildControlPage()
        {
            Grid page = new Grid();
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(250) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(360) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(246) });

            Grid row1 = new Grid();
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(612) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(612) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border sound = BuildControlSoundCard();
            row1.Children.Add(sound);
            Border plans = BuildControlPlansCard();
            Grid.SetColumn(plans, 2);
            row1.Children.Add(plans);
            Border switches = BuildControlSwitchesCard();
            Grid.SetColumn(switches, 4);
            row1.Children.Add(switches);
            page.Children.Add(row1);

            Border tools = BuildControlToolsCard();
            Grid.SetRow(tools, 2);
            page.Children.Add(tools);

            Grid row3 = new Grid();
            row3.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1260) });
            row3.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            row3.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border power = BuildControlPowerCard();
            row3.Children.Add(power);
            Border app = BuildControlAppCard();
            Grid.SetColumn(app, 2);
            row3.Children.Add(app);
            Grid.SetRow(row3, 4);
            page.Children.Add(row3);
            _pages["control"] = page;
        }

        private Border BuildControlSoundCard()
        {
            Border card = Ui.Card(Palette.AccentColor, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 14);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _ctlVolumeState = new StatePill(10.8);
            inner.Children.Add(CreateCardHeader("volume", Palette.AccentColor, "Звук", "—", out _ctlAudioSub, _ctlVolumeState));
            StackPanel body = new StackPanel();
            body.Margin = new Thickness(0, 10, 0, 0);
            Grid.SetRow(body, 1);
            Grid row = new Grid();
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _ctlMuteButton = new RButton();
            _ctlMuteButton.Width = 52;
            _ctlMuteButton.Height = 52;
            _ctlMuteButton.CornerRadius = new CornerRadius(14);
            _ctlMuteButton.Click += OnMuteClick;
            ApplyMuteButton(_ctlMuteButton, false);
            row.Children.Add(_ctlMuteButton);
            _ctlVolumeSlider = new RedSlider();
            _ctlVolumeSlider.Height = 34;
            _ctlVolumeSlider.VerticalAlignment = VerticalAlignment.Center;
            _ctlVolumeSlider.Margin = new Thickness(16, 0, 16, 0);
            _ctlVolumeSlider.ValueChanged += delegate(double v) { OnVolumeChangedFromSlider(v); };
            Grid.SetColumn(_ctlVolumeSlider, 1);
            row.Children.Add(_ctlVolumeSlider);
            _ctlVolumeText = Ui.Number("—", 40, Palette.Text);
            _ctlVolumeText.Width = 112;
            _ctlVolumeText.TextAlignment = TextAlignment.Right;
            _ctlVolumeText.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_ctlVolumeText, 2);
            row.Children.Add(_ctlVolumeText);
            body.Children.Add(row);

            StackPanel presets = new StackPanel();
            presets.Orientation = Orientation.Horizontal;
            presets.Margin = new Thickness(0, 9, 0, 0);
            double[] values = new double[] { 25, 50, 75, 100 };
            for (int i = 0; i < values.Length; i++)
            {
                double preset = values[i];
                RButton b = Ui.Button(preset.ToString("0", Palette.Ru) + "%", null, delegate { SetVolumePreset(preset); }, false, false, false, 30, 11.6);
                b.Width = 70;
                b.Padding = new Thickness(0);
                b.Margin = new Thickness(0, 0, 8, 0);
                ToolTipService.SetToolTip(b, "Установить громкость " + preset.ToString("0", Palette.Ru) + "%");
                presets.Children.Add(b);
            }
            body.Children.Add(presets);
            TextBlock hint = Ui.Txt("Громкость синхронизируется с системным микшером Windows.", 10.8, FontWeights.Normal, Palette.Dim);
            hint.Margin = new Thickness(0, 8, 0, 0);
            body.Children.Add(hint);
            inner.Children.Add(body);
            card.Child = inner;
            return card;
        }

        private Border BuildControlPlansCard()
        {
            Border card = Ui.Card(Palette.AmberColor, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 12);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("bolt", Palette.AmberColor, "План питания", "Управление энергопотреблением Windows", out sub));
            _ctlPlanPanel = new StackPanel();
            _ctlPlanPanel.Margin = new Thickness(0, 8, 0, 0);
            Grid.SetRow(_ctlPlanPanel, 1);
            inner.Children.Add(_ctlPlanPanel);
            _ctlPlanStatus = Ui.Txt("Загрузка планов питания…", 10.8, FontWeights.Normal, Palette.Dim);
            _ctlPlanStatus.Margin = new Thickness(0, 3, 0, 0);
            Grid.SetRow(_ctlPlanStatus, 2);
            inner.Children.Add(_ctlPlanStatus);
            card.Child = inner;
            return card;
        }

        private Border BuildControlSwitchesCard()
        {
            Border card = Ui.Card(Palette.VioletColor, 18, 0);
            card.Padding = new Thickness(20, 18, 20, 14);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("control", Palette.VioletColor, "Быстрый доступ", "Переключатели состояния панели", out sub));
            StackPanel body = new StackPanel();
            body.Margin = new Thickness(0, 9, 0, 0);
            Grid.SetRow(body, 1);
            _swTopmost = new ToggleSwitch();
            _swTopmost.OnColor = Palette.AccentColor;
            _swTopmost.Toggled += delegate(bool on) { SetTopmost(on); };
            body.Children.Add(BuildSwitchRow("Поверх всех окон", "Закрепить панель над другими окнами", _swTopmost));
            _swWake = new ToggleSwitch();
            _swWake.OnColor = Palette.BlueColor;
            _swWake.Toggled += OnWakeToggle;
            body.Children.Add(BuildSwitchRow("Не выключать экран", "Запретить сон дисплея и системы", _swWake));
            _swAutostart = new ToggleSwitch();
            _swAutostart.OnColor = Palette.GreenColor;
            _swAutostart.Toggled += OnAutostartToggle;
            body.Children.Add(BuildSwitchRow("Автозапуск с Windows", "Плановая задача с правами администратора", _swAutostart));
            _swAutostartHint = Ui.Txt("Проверка автозапуска…", 10.4, FontWeights.Normal, Palette.Dim);
            _swAutostartHint.Margin = new Thickness(0, 4, 0, 0);
            body.Children.Add(_swAutostartHint);
            inner.Children.Add(body);
            card.Child = inner;
            return card;
        }

        private Grid BuildSwitchRow(string title, string subtitle, ToggleSwitch toggle)
        {
            Grid g = new Grid();
            g.Height = 41;
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel sp = new StackPanel();
            sp.VerticalAlignment = VerticalAlignment.Center;
            sp.Children.Add(Ui.Txt(title, 12.4, FontWeights.SemiBold, Palette.Text));
            TextBlock sub = Ui.Txt(subtitle, 10.2, FontWeights.Normal, Palette.Muted);
            sub.Margin = new Thickness(0, 2, 0, 0);
            sp.Children.Add(sub);
            g.Children.Add(sp);
            toggle.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(toggle, 1);
            g.Children.Add(toggle);
            return g;
        }

        private Border BuildControlToolsCard()
        {
            Border card = Ui.Card(null, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 16);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("control", Palette.AccentColor, "Полезные инструменты", "Запуск системных утилит Windows в один клик", out sub));
            Grid grid = new Grid();
            grid.Margin = new Thickness(0, 12, 0, 0);
            for (int c = 0; c < 5; c++) grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(120) });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(134) });
            string[,] titles = new string[,]
            {
                { "Диспетчер задач", "Процессы и производительность", "activity", "taskmgr" },
                { "Проводник", "Файлы, папки и диски", "folder", "explorer" },
                { "PowerShell", "Командная оболочка Windows", "terminal", "terminal" },
                { "Блокнот", "Текст и быстрые заметки", "notepad", "notepad" },
                { "Калькулятор", "Вычисления и конвертация", "calc", "calc" },
                { "Параметры Windows", "Системные настройки", "settings", "settings" },
                { "Диспетчер устройств", "Оборудование и драйверы", "devices", "devmgmt" },
                { "Панель управления", "Классические настройки", "control", "control" },
                { "Сведения о системе", "Полная информация о ПК", "info", "msinfo" },
                { "Очистка диска", "Освобождение места", "storage", "cleanmgr" }
            };
            Color[] colors = new Color[] { Palette.AccentColor, Palette.AmberColor, Palette.TealColor, Palette.VioletColor, Palette.BlueColor };
            for (int i = 0; i < 10; i++)
            {
                string key = titles[i, 3];
                RButton tile = CreateToolTile(titles[i, 2], colors[i % colors.Length], titles[i, 0], titles[i, 1], delegate { LaunchTool(key); });
                int col = i % 5, row = i / 5;
                tile.Margin = new Thickness(col == 0 ? 0 : 7, row == 0 ? 0 : 12, col == 4 ? 0 : 7, 0);
                Grid.SetColumn(tile, col);
                Grid.SetRow(tile, row);
                grid.Children.Add(tile);
            }
            Grid.SetRow(grid, 1);
            inner.Children.Add(grid);
            card.Child = inner;
            return card;
        }

        private RButton CreateToolTile(string icon, Color color, string title, string subtitle, EventHandler onClick)
        {
            RButton b = new RButton();
            b.CornerRadius = new CornerRadius(15);
            b.Padding = new Thickness(14, 0, 12, 0);
            b.SetPalette(Palette.A(255, 255, 255, 10), Palette.A(color, 26), Palette.A(color, 42),
                Palette.A(255, 255, 255, 22), Palette.A(color, 82), Palette.A(color, 112));
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border tile = CreateIconTile(icon, color, 46, 22);
            tile.CornerRadius = new CornerRadius(13);
            tile.VerticalAlignment = VerticalAlignment.Center;
            g.Children.Add(tile);
            StackPanel sp = new StackPanel();
            sp.Margin = new Thickness(12, 0, 0, 0);
            sp.VerticalAlignment = VerticalAlignment.Center;
            TextBlock t = Ui.Txt(title, 13.7, FontWeights.SemiBold, Palette.Text);
            t.LineHeight = 18;
            sp.Children.Add(t);
            TextBlock s = Ui.Txt(subtitle, 10.8, FontWeights.Normal, Palette.Muted);
            s.Margin = new Thickness(0, 4, 0, 0);
            s.TextWrapping = TextWrapping.Wrap;
            s.LineHeight = 14;
            sp.Children.Add(s);
            Grid.SetColumn(sp, 1);
            g.Children.Add(sp);
            b.Child = g;
            b.Click += onClick;
            ToolTipService.SetToolTip(b, "Открыть: " + title);
            return b;
        }

        private Border BuildControlPowerCard()
        {
            Border card = Ui.Card(Palette.RedColor, 18, 0);
            card.Padding = new Thickness(22, 18, 22, 14);
            Grid inner = new Grid();
            inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("power", Palette.RedColor, "Питание компьютера", "Действия с сеансом и системой", out sub));
            Grid grid = new Grid();
            grid.Margin = new Thickness(0, 12, 0, 0);
            for (int i = 0; i < 4; i++) grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            RButton lockBtn = CreatePowerAction("Заблокировать", "Сеанс останется активным", "lock", Palette.BlueColor, delegate { DoLock(); });
            grid.Children.Add(lockBtn);
            RButton sleepBtn = CreatePowerAction("Режим сна", "Низкое энергопотребление", "sleep", Palette.VioletColor, delegate { DoSleep(); });
            sleepBtn.Margin = new Thickness(12, 0, 0, 0);
            Grid.SetColumn(sleepBtn, 1);
            grid.Children.Add(sleepBtn);
            RButton restartBtn = CreatePowerAction("Перезагрузка", "С подтверждением действия", "restart", Palette.AmberColor, delegate { ConfirmPower("restart"); });
            restartBtn.Margin = new Thickness(12, 0, 0, 0);
            Grid.SetColumn(restartBtn, 2);
            grid.Children.Add(restartBtn);
            RButton shutBtn = CreatePowerAction("Выключение", "С подтверждением действия", "power", Palette.RedColor, delegate { ConfirmPower("shutdown"); });
            shutBtn.Margin = new Thickness(12, 0, 0, 0);
            Grid.SetColumn(shutBtn, 3);
            grid.Children.Add(shutBtn);
            Grid.SetRow(grid, 1);
            inner.Children.Add(grid);
            card.Child = inner;
            return card;
        }

        private RButton CreatePowerAction(string title, string subtitle, string icon, Color color, EventHandler onClick)
        {
            RButton b = new RButton();
            b.Height = 126;
            b.CornerRadius = new CornerRadius(16);
            b.Padding = new Thickness(15, 0, 12, 0);
            b.SetPalette(Palette.A(color, 20), Palette.A(color, 36), Palette.A(color, 58),
                Palette.A(color, 64), Palette.A(color, 120), Palette.A(color, 160));
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border tile = CreateIconTile(icon, color, 46, 23);
            tile.CornerRadius = new CornerRadius(13);
            tile.VerticalAlignment = VerticalAlignment.Center;
            g.Children.Add(tile);
            StackPanel sp = new StackPanel();
            sp.Margin = new Thickness(12, 0, 0, 0);
            sp.VerticalAlignment = VerticalAlignment.Center;
            TextBlock t = Ui.Txt(title, 15.2, FontWeights.SemiBold, Palette.Text);
            sp.Children.Add(t);
            TextBlock s = Ui.Txt(subtitle, 10.8, FontWeights.Normal, Palette.Muted);
            s.Margin = new Thickness(0, 5, 0, 0);
            s.TextWrapping = TextWrapping.Wrap;
            s.LineHeight = 14;
            sp.Children.Add(s);
            Grid.SetColumn(sp, 1);
            g.Children.Add(sp);
            b.Child = g;
            b.Click += onClick;
            return b;
        }

        private Border BuildControlAppCard()
        {
            Border card = Ui.Card(null, 18, 0);
            card.Padding = new Thickness(20, 18, 20, 14);
            StackPanel inner = new StackPanel();
            TextBlock sub;
            inner.Children.Add(CreateCardHeader("shield", Palette.AccentColor, "REDLINE Control", "Центр мониторинга и управления ПК", out sub));
            Grid stats = new Grid();
            stats.Margin = new Thickness(0, 12, 0, 0);
            for (int i = 0; i < 4; i++) stats.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            TextBlock tv;
            StackPanel s1 = CreateMiniStat("Версия", out tv, 16.5, null, 9.3);
            tv.Text = AppVersion;
            stats.Children.Add(s1);
            StackPanel s2 = CreateMiniStat("Дисплей", out tv, 16.5, null, 9.3);
            tv.Text = _compactLayout ? "1600×900" : "1920×1080";
            Grid.SetColumn(s2, 1);
            stats.Children.Add(s2);
            StackPanel s3 = CreateMiniStat("Обновление", out tv, 16.5, null, 9.3);
            tv.Text = "1 с";
            Grid.SetColumn(s3, 2);
            stats.Children.Add(s3);
            StackPanel s4 = CreateMiniStat("Память", out tv, 16.5, null, 9.3);
            _ctlAppMem = tv;
            tv.Text = "—";
            Grid.SetColumn(s4, 3);
            stats.Children.Add(s4);
            inner.Children.Add(stats);
            TextBlock desc = Ui.Txt("Панель остаётся в трее и обновляет показатели каждую секунду. История хранится в памяти за последние 90 секунд.", 10.8, FontWeights.Normal, Palette.Muted);
            desc.TextWrapping = TextWrapping.Wrap;
            desc.LineHeight = 15;
            desc.Margin = new Thickness(0, 10, 0, 0);
            inner.Children.Add(desc);
            StackPanel buttons = new StackPanel();
            buttons.Orientation = Orientation.Horizontal;
            buttons.Margin = new Thickness(0, 12, 0, 0);
            RButton settings = Ui.Button("Настройки", "settings", delegate { OpenSettings(); }, false, false, false, 38, 12.2);
            buttons.Children.Add(settings);
            RButton minimize = Ui.Button("Свернуть", "minimize", delegate { WindowState = WindowState.Minimized; }, false, false, false, 38, 12.2);
            minimize.Margin = new Thickness(8, 0, 0, 0);
            buttons.Children.Add(minimize);
            RButton exit = Ui.Button("Выход", "power", delegate { ConfirmExit(); }, false, true, false, 38, 12.2);
            exit.Margin = new Thickness(8, 0, 0, 0);
            buttons.Children.Add(exit);
            inner.Children.Add(buttons);
            card.Child = inner;
            return card;
        }

        private void InitializeControlData()
        {
            _audioInfo = AudioControl.GetInfo();
            UpdateVolumeLabels();
            UpdateSwitches();
        }

        private void ApplyMuteButton(RButton b, bool muted)
        {
            if (b == null) return;
            ButtonState.SetIconButton(b, muted ? "mute" : "volume", muted, 21);
            if (muted)
                b.SetPalette(Palette.A(Palette.RedColor, 34), Palette.A(Palette.RedColor, 56), Palette.A(Palette.RedColor, 76), Palette.A(Palette.RedColor, 90), Palette.A(Palette.RedColor, 160), Palette.A(Palette.RedColor, 190));
            else
                b.SetPalette(Palette.A(255, 255, 255, 14), Palette.A(Palette.RedColor, 26), Palette.A(Palette.RedColor, 42), Palette.A(255, 255, 255, 24), Palette.A(Palette.RedColor, 80), Palette.A(Palette.RedColor, 110));
            ToolTipService.SetToolTip(b, muted ? "Включить звук" : "Выключить звук");
        }

        private void SetBothVolumeSliders(double v)
        {
            if (_ovVolumeSlider != null) _ovVolumeSlider.SetValueSilent(v);
            if (_ctlVolumeSlider != null) _ctlVolumeSlider.SetValueSilent(v);
        }

        private void UpdateVolumeLabels()
        {
            bool available = _audioInfo != null && _audioInfo.Available;
            string pct = "—";
            if (available) pct = _audioInfo.Volume.ToString("0", Palette.Ru) + "%";
            if (_ovVolumeText != null) _ovVolumeText.Text = pct;
            if (_ctlVolumeText != null) _ctlVolumeText.Text = pct;
            ApplyMuteButton(_ovMuteButton, available && _audioInfo.Muted);
            ApplyMuteButton(_ctlMuteButton, available && _audioInfo.Muted);
            if (available)
            {
                if (_ctlVolumeState != null) _ctlVolumeState.Set(_audioInfo.Muted ? "БЕЗ ЗВУКА" : "АКТИВЕН", _audioInfo.Muted ? Palette.AmberColor : Palette.GreenColor);
                if (_ctlVolumeText != null) _ctlVolumeText.Foreground = _audioInfo.Muted ? Palette.Dim : Palette.Text;
                if (_ovVolumeText != null) _ovVolumeText.Foreground = _audioInfo.Muted ? Palette.Dim : Palette.Text;
                if (_ctlAudioSub != null) _ctlAudioSub.Text = "Основное устройство вывода  ·  системный микшер";
                if (_ovAudioSub != null) _ovAudioSub.Text = "системный микшер";
            }
            else
            {
                if (_ctlVolumeState != null) _ctlVolumeState.Set("НЕТ УСТРОЙСТВА", Palette.DimColor);
                if (_ctlAudioSub != null) _ctlAudioSub.Text = string.IsNullOrEmpty(_audioInfo.Error) ? "Устройство воспроизведения не найдено" : _audioInfo.Error;
                if (_ovAudioSub != null) _ovAudioSub.Text = "нет устройства";
            }
            if (_ovVolumeSlider != null) _ovVolumeSlider.Enabled = available;
            if (_ctlVolumeSlider != null) _ctlVolumeSlider.Enabled = available;
        }

        private void RefreshAudioFromSystem(bool force)
        {
            AudioInfo info = AudioControl.GetInfo();
            bool dragging = (_ovVolumeSlider != null && _ovVolumeSlider.IsMouseCaptured) || (_ctlVolumeSlider != null && _ctlVolumeSlider.IsMouseCaptured);
            if (info.Available)
            {
                _audioInfo = info;
                if (!dragging) SetBothVolumeSliders(info.Volume);
            }
            else if (force || _audioInfo == null || !_audioInfo.Available)
            {
                _audioInfo = info;
            }
            UpdateVolumeLabels();
        }

        private void OnMuteClick(object sender, EventArgs e)
        {
            _updatingAudio = true;
            AudioInfo current = AudioControl.GetInfo();
            if (current.Available)
            {
                AudioControl.SetMuted(!current.Muted);
                _audioInfo = AudioControl.GetInfo();
                if (_audioInfo.Available && !_audioInfo.Muted) ShowToast("Звук включён");
                else if (_audioInfo.Available && _audioInfo.Muted) ShowToast("Звук выключен");
            }
            else _audioInfo = current;
            UpdateVolumeLabels();
            _updatingAudio = false;
        }

        private void OnVolumeChangedFromSlider(double value)
        {
            if (_updatingAudio) return;
            if (_audioInfo == null || !_audioInfo.Available) return;
            _audioInfo.Volume = value;
            SetBothVolumeSliders(value);
            AudioControl.SetVolume(value);
            UpdateVolumeLabels();
        }

        private void SetVolumePreset(double value)
        {
            if (_audioInfo == null || !_audioInfo.Available) { ShowToast("Аудиоустройство воспроизведения не найдено", Palette.AmberColor); return; }
            _audioInfo.Volume = value;
            SetBothVolumeSliders(value);
            AudioControl.SetVolume(value);
            UpdateVolumeLabels();
            ShowToast("Громкость: " + value.ToString("0", Palette.Ru) + "%");
        }

        private string ShortPlanName(string guid, string fallback)
        {
            string g = (guid ?? "").ToLowerInvariant();
            if (g == PowerPlanService.Balanced) return "Баланс";
            if (g == PowerPlanService.HighPerformance) return "Максимум";
            if (g == PowerPlanService.PowerSaver) return "Экономия";
            if (g == PowerPlanService.Ultimate) return "Ultimate";
            return string.IsNullOrEmpty(fallback) ? "План" : fallback;
        }

        private string PlanDescription(string guid)
        {
            string g = (guid ?? "").ToLowerInvariant();
            if (g == PowerPlanService.Balanced) return "Оптимальный баланс производительности и энергопотребления";
            if (g == PowerPlanService.HighPerformance) return "Максимальная производительность и частота процессора";
            if (g == PowerPlanService.PowerSaver) return "Минимальное энергопотребление и тихая работа";
            if (g == PowerPlanService.Ultimate) return "Максимальная производительность без ограничений";
            return "Системная схема управления питанием Windows";
        }

        private void RefreshPlans(bool force)
        {
            if (!force && (DateTime.Now - _plansRefreshed).TotalSeconds < 20) return;
            string err;
            List<PowerPlanInfo> plans = PowerPlanService.List(out err);
            _plans = plans;
            _plansRefreshed = DateTime.Now;
            RebuildPlanUi(err);
        }

        private void RebuildPlanUi(string err)
        {
            if (_ovPlanPanel != null)
            {
                _ovPlanPanel.Children.Clear();
                if (_plans.Count == 0)
                {
                    TextBlock none = Ui.Txt(string.IsNullOrEmpty(err) ? "Планы питания не найдены" : "Не удалось получить планы", 11.3, FontWeights.Normal, Palette.Dim);
                    none.VerticalAlignment = VerticalAlignment.Center;
                    _ovPlanPanel.Children.Add(none);
                }
                else
                {
                    foreach (PowerPlanInfo p in _plans)
                    {
                        PowerPlanInfo plan = p;
                        bool active = plan.Active;
                        RButton chip = new RButton();
                        chip.Height = 32;
                        chip.CornerRadius = new CornerRadius(10);
                        chip.Padding = new Thickness(12, 0, 12, 0);
                        chip.Margin = new Thickness(0, 0, 6, 0);
                        if (active)
                            chip.SetPalette(Palette.A(Palette.AmberColor, 36), Palette.A(Palette.AmberColor, 54), Palette.A(Palette.AmberColor, 70), Palette.A(Palette.AmberColor, 110), Palette.A(Palette.AmberColor, 170), Palette.A(Palette.AmberColor, 190));
                        else
                            chip.SetPalette(Palette.A(255, 255, 255, 10), Palette.A(255, 255, 255, 20), Palette.A(255, 255, 255, 30), Palette.A(255, 255, 255, 20), Palette.A(255, 255, 255, 42), Palette.A(255, 255, 255, 60));
                        TextBlock tb = Ui.Txt(ShortPlanName(plan.Guid, plan.Name), 11.7, FontWeights.SemiBold, active ? Palette.Amber : Palette.Muted);
                        tb.VerticalAlignment = VerticalAlignment.Center;
                        tb.TextTrimming = TextTrimming.None;
                        chip.Child = tb;
                        chip.Click += delegate { SelectPowerPlan(plan.Guid); };
                        ToolTipService.SetToolTip(chip, plan.Name + " — " + PlanDescription(plan.Guid));
                        _ovPlanPanel.Children.Add(chip);
                    }
                }
            }
            if (_ctlPlanPanel != null)
            {
                _ctlPlanPanel.Children.Clear();
                if (_plans.Count == 0)
                {
                    TextBlock none = Ui.Txt("Не удалось получить список схем питания Windows.", 11.5, FontWeights.Normal, Palette.Amber);
                    _ctlPlanPanel.Children.Add(none);
                }
                else
                {
                    foreach (PowerPlanInfo p in _plans)
                    {
                        PowerPlanInfo plan = p;
                        bool active = plan.Active;
                        RButton row = new RButton();
                        row.Height = 43;
                        row.CornerRadius = new CornerRadius(12);
                        row.Padding = new Thickness(13, 0, 12, 0);
                        row.Margin = new Thickness(0, 0, 0, 5);
                        if (active)
                            row.SetPalette(Palette.A(Palette.AmberColor, 26), Palette.A(Palette.AmberColor, 40), Palette.A(Palette.AmberColor, 54), Palette.A(Palette.AmberColor, 88), Palette.A(Palette.AmberColor, 140), Palette.A(Palette.AmberColor, 170));
                        else
                            row.SetPalette(Palette.A(255, 255, 255, 7), Palette.A(255, 255, 255, 15), Palette.A(255, 255, 255, 24), Palette.A(255, 255, 255, 14), Palette.A(255, 255, 255, 32), Palette.A(255, 255, 255, 46));
                        Grid g = new Grid();
                        g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                        g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                        Border bullet = new Border();
                        bullet.Width = 10;
                        bullet.Height = 10;
                        bullet.CornerRadius = new CornerRadius(5);
                        bullet.Background = active ? Palette.Amber : Brushes.Transparent;
                        bullet.BorderBrush = active ? Palette.Amber : Palette.A(255, 255, 255, 70);
                        bullet.BorderThickness = new Thickness(1.5);
                        bullet.VerticalAlignment = VerticalAlignment.Center;
                        g.Children.Add(bullet);
                        StackPanel titles = new StackPanel();
                        titles.Margin = new Thickness(11, 0, 8, 0);
                        titles.VerticalAlignment = VerticalAlignment.Center;
                        titles.Children.Add(Ui.Txt(plan.Name, 12.7, FontWeights.SemiBold, active ? Palette.Text : Palette.Muted));
                        TextBlock desc = Ui.Txt(PlanDescription(plan.Guid), 10.1, FontWeights.Normal, Palette.Dim);
                        desc.Margin = new Thickness(0, 1, 0, 0);
                        titles.Children.Add(desc);
                        Grid.SetColumn(titles, 1);
                        g.Children.Add(titles);
                        if (active)
                        {
                            g.Children.Add(Ui.Icon("check", 16, Palette.AmberColor));
                            Grid.SetColumn((UIElement)g.Children[g.Children.Count - 1], 2);
                        }
                        row.Child = g;
                        row.Click += delegate { SelectPowerPlan(plan.Guid); };
                        _ctlPlanPanel.Children.Add(row);
                    }
                }
            }
            if (_ctlPlanStatus != null)
            {
                if (_plans.Count == 0)
                {
                    _ctlPlanStatus.Text = string.IsNullOrEmpty(err) ? "Планы питания не найдены" : err;
                    _ctlPlanStatus.Foreground = Palette.Amber;
                }
                else
                {
                    string activeName = "—";
                    foreach (PowerPlanInfo p in _plans) if (p.Active) { activeName = p.Name; break; }
                    _ctlPlanStatus.Text = "Активная схема: " + activeName;
                    _ctlPlanStatus.Foreground = Palette.Dim;
                }
            }
        }

        private void SelectPowerPlan(string guid)
        {
            string err;
            if (!PowerPlanService.SetActive(guid, out err))
            {
                ShowToast("Не удалось сменить план питания" + (string.IsNullOrEmpty(err) ? "" : ": " + err), Palette.AmberColor);
                return;
            }
            RefreshPlans(true);
            string name = guid;
            foreach (PowerPlanInfo p in _plans) if (p.Guid == guid) { name = p.Name; break; }
            ShowToast("План питания: " + name);
        }

        private void UpdateSwitches()
        {
            if (_swTopmost != null) _swTopmost.SetOnSilent(_settings.Topmost);
            if (_swWake != null) _swWake.SetOnSilent(WakeLockService.Active);
            if (_swAutostart != null)
            {
                bool installed = AutostartService.IsInstalled();
                bool enabled = installed && AutostartService.IsEnabled();
                _swAutostart.SetOnSilent(enabled);
                if (_swAutostartHint != null)
                {
                    _swAutostartHint.Text = enabled ? "Включён  ·  задача «Redline Control» в планировщике" : (installed ? "Выключен  ·  задачу можно включить в любой момент" : "Выключен  ·  запуск вручную или из ярлыка");
                    _swAutostartHint.Foreground = enabled ? Palette.Green : Palette.Dim;
                }
            }
        }

        private void OnWakeToggle(bool on)
        {
            bool ok = WakeLockService.Set(on);
            if (!ok)
            {
                if (_swWake != null) _swWake.SetOnSilent(false);
                ShowToast("Windows не разрешила изменить режим сна", Palette.AmberColor);
                return;
            }
            if (_swWake != null) _swWake.SetOnSilent(WakeLockService.Active);
            ShowToast(on ? "Экран и система не будут засыпать" : "Обычный режим энергосбережения");
        }

        private void OnAutostartToggle(bool on)
        {
            string err;
            bool ok = AutostartService.SetEnabled(on, out err);
            if (!ok)
            {
                if (_swAutostart != null) _swAutostart.SetOnSilent(!on);
                if (_swAutostartHint != null) _swAutostartHint.Text = "Не удалось изменить автозапуск";
                ShowToast("Автозапуск: " + (string.IsNullOrEmpty(err) ? "операция не выполнена" : err), Palette.AmberColor);
                return;
            }
            UpdateSwitches();
            ShowToast(on ? "Автозапуск REDLINE включён" : "Автозапуск REDLINE выключен");
        }

        private void LaunchTool(string key)
        {
            string err;
            if (ToolsLauncher.Launch(key, out err))
            {
                string title = key;
                if (key == "taskmgr") title = "Диспетчер задач";
                else if (key == "explorer") title = "Проводник";
                else if (key == "terminal") title = "PowerShell";
                else if (key == "notepad") title = "Блокнот";
                else if (key == "calc") title = "Калькулятор";
                else if (key == "settings") title = "Параметры Windows";
                else if (key == "devmgmt") title = "Диспетчер устройств";
                else if (key == "control") title = "Панель управления";
                else if (key == "msinfo") title = "Сведения о системе";
                else if (key == "cleanmgr") title = "Очистка диска";
                else if (key == "diskmgmt") title = "Управление дисками";
                else if (key == "networkConnections") title = "Сетевые подключения";
                ShowToast("Запущено: " + title);
            }
            else ShowToast("Не удалось запустить: " + err, Palette.AmberColor);
        }

        private void DoLock()
        {
            string err;
            if (!PowerActions.Lock(out err)) ShowToast("Не удалось заблокировать: " + err, Palette.AmberColor);
        }

        private void DoSleep()
        {
            string err;
            if (!PowerActions.Sleep(out err)) ShowToast("Не удалось перейти в сон: " + err, Palette.AmberColor);
        }

        private void ConfirmPower(string mode)
        {
            string title = mode == "restart" ? "Перезагрузить компьютер?" : "Выключить компьютер?";
            string message = mode == "restart"
                ? "Windows завершит работу всех программ и перезагрузит ПК. Несохранённые данные могут быть потеряны."
                : "Windows завершит работу всех программ и выключит ПК. Несохранённые данные могут быть потеряны.";
            string confirm = mode == "restart" ? "Перезагрузить" : "Выключить";
            string icon = mode == "restart" ? "restart" : "power";
            Color color = mode == "restart" ? Palette.AmberColor : Palette.RedColor;
            string confirmation = mode;
            ShowConfirmModal(title, message, confirm, icon, color, delegate { ExecutePower(confirmation); });
        }

        private void ConfirmExit()
        {
            ShowConfirmModal("Завершить REDLINE Control?", "Панель будет закрыта, мониторинг остановится. Автозапуск и настройки сохранятся.", "Завершить работу", "power", Palette.RedColor, delegate { ExitApplication(); });
        }

        private void ExecutePower(string mode)
        {
            string err;
            if (!PowerActions.Shutdown(mode, out err)) ShowToast("Не удалось выполнить действие: " + err, Palette.AmberColor);
        }

        private void ShowConfirmModal(string title, string message, string confirmLabel, string icon, Color color, Action confirmed)
        {
            StackPanel content = new StackPanel();
            content.Width = 520;
            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border tile = CreateIconTile(icon, color, 46, 23);
            tile.CornerRadius = new CornerRadius(13);
            head.Children.Add(tile);
            StackPanel titles = new StackPanel();
            titles.Margin = new Thickness(13, 0, 0, 0);
            titles.VerticalAlignment = VerticalAlignment.Center;
            titles.Children.Add(Ui.Txt(title, 20, FontWeights.SemiBold, Palette.Text));
            TextBlock sub = Ui.Txt("Подтверждение действия", 11.2, FontWeights.Normal, Palette.Muted);
            sub.Margin = new Thickness(0, 3, 0, 0);
            titles.Children.Add(sub);
            Grid.SetColumn(titles, 1);
            head.Children.Add(titles);
            content.Children.Add(head);
            TextBlock msg = Ui.Txt(message, 12.8, FontWeights.Normal, Palette.Muted);
            msg.TextWrapping = TextWrapping.Wrap;
            msg.LineHeight = 19;
            msg.Margin = new Thickness(0, 18, 0, 0);
            content.Children.Add(msg);
            StackPanel buttons = new StackPanel();
            buttons.Orientation = Orientation.Horizontal;
            buttons.HorizontalAlignment = HorizontalAlignment.Right;
            buttons.Margin = new Thickness(0, 22, 0, 0);
            RButton cancel = Ui.Button("Отмена", null, delegate { CloseModal(); }, false, false, false, 40, 12.5);
            cancel.Width = 118;
            cancel.Padding = new Thickness(0);
            buttons.Children.Add(cancel);
            RButton ok = Ui.Button(confirmLabel, icon, delegate { CloseModal(); Action a = confirmed; if (a != null) a(); }, true, false, false, 40, 12.5);
            ok.MinWidth = 162;
            ok.Margin = new Thickness(10, 0, 0, 0);
            buttons.Children.Add(ok);
            content.Children.Add(buttons);
            _modalPanel.Width = double.NaN;
            _modalPanel.MinWidth = 0;
            OpenModal(content);
        }

        private void UpdateControl(TelemetrySnapshot s)
        {
            if (_ctlAppMem != null) _ctlAppMem.Text = Ui.FormatData((long)(s.AppMemoryMB * 1048576.0));
        }
    }
}
