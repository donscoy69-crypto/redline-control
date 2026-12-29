using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace RedlineControl
{
    public partial class MainWindow
    {
        private void OpenSettings()
        {
            StackPanel root = new StackPanel();
            root.Width = 832;

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Border tile = CreateIconTile("settings", Palette.AccentColor, 44, 22);
            tile.CornerRadius = new CornerRadius(13);
            head.Children.Add(tile);
            StackPanel titles = new StackPanel();
            titles.Margin = new Thickness(13, 0, 0, 0);
            titles.VerticalAlignment = VerticalAlignment.Center;
            titles.Children.Add(Ui.Txt("Настройки REDLINE", 21, FontWeights.SemiBold, Palette.Text));
            TextBlock sub = Ui.Txt("Поведение панели, уведомления и параметры мониторинга", 11.4, FontWeights.Normal, Palette.Muted);
            sub.Margin = new Thickness(0, 3, 0, 0);
            titles.Children.Add(sub);
            Grid.SetColumn(titles, 1);
            head.Children.Add(titles);
            RButton close = Ui.IconButton("close", "Закрыть", delegate { CloseModal(); }, false, 36, 17);
            close.VerticalAlignment = VerticalAlignment.Top;
            Grid.SetColumn(close, 2);
            head.Children.Add(close);
            root.Children.Add(head);
            root.Children.Add(Ui.Divider(16, 16, 12));

            // Behavior
            StackPanel behavior = new StackPanel();
            ToggleSwitch swTop = new ToggleSwitch();
            swTop.OnColor = Palette.AccentColor;
            swTop.IsOn = _settings.Topmost;
            swTop.Toggled += delegate(bool on) { SetTopmost(on); };
            behavior.Children.Add(BuildSettingToggleRow("Поверх всех окон", "Панель остаётся над другими окнами на малом дисплее", swTop));
            ToggleSwitch swWake = new ToggleSwitch();
            swWake.OnColor = Palette.BlueColor;
            swWake.IsOn = WakeLockService.Active;
            swWake.Toggled += delegate(bool on)
            {
                bool ok = WakeLockService.Set(on);
                if (!ok)
                {
                    swWake.SetOnSilent(false);
                    ShowToast("Windows не разрешила изменить режим сна", Palette.AmberColor);
                    return;
                }
                if (_swWake != null) _swWake.SetOnSilent(WakeLockService.Active);
                ShowToast(on ? "Экран и система не будут засыпать" : "Обычный режим энергосбережения");
            };
            behavior.Children.Add(BuildSettingToggleRow("Не выключать экран", "Блокировать автоматический сон дисплея и системы, пока REDLINE запущен", swWake));
            root.Children.Add(BuildSettingsSection("ПОВЕДЕНИЕ ПАНЕЛИ", behavior));

            // Game mode and desktop-adaptive appearance
            StackPanel game = new StackPanel();
            ToggleSwitch swGameAuto = new ToggleSwitch();
            swGameAuto.OnColor = Palette.GreenColor;
            swGameAuto.IsOn = _settings.GameAutoEnter;
            swGameAuto.Toggled += delegate(bool on)
            {
                _settings.GameAutoEnter = on;
                _settings.Save();
                ShowToast(on ? "Игровой режим будет включаться при запуске игры" : "Автозапуск игрового режима выключен");
            };
            game.Children.Add(BuildSettingToggleRow("Автоматически включать игровой режим", "При запуске игры панель переключится в минималистичный HUD с FPS, пингом и температурами", swGameAuto));

            ToggleSwitch swGameDnd = new ToggleSwitch();
            swGameDnd.OnColor = Palette.VioletColor;
            swGameDnd.IsOn = _settings.GameDoNotDisturb;
            swGameDnd.Toggled += delegate(bool on)
            {
                _settings.GameDoNotDisturb = on;
                _settings.Save();
                ShowToast(on ? "Уведомления не будут мешать во время игры" : "Уведомления снова активны во время игры");
            };
            game.Children.Add(BuildSettingToggleRow("Не беспокоить во время игры", "Не показывать всплывающие оповещения о температуре, пока активен игровой режим", swGameDnd));

            ToggleSwitch swTheme = new ToggleSwitch();
            swTheme.OnColor = Palette.TealColor;
            swTheme.IsOn = _settings.DesktopThemeEnabled;
            swTheme.Toggled += delegate(bool on)
            {
                _settings.DesktopThemeEnabled = on;
                _settings.Save();
                ApplyDesktopSettings();
            };
            game.Children.Add(BuildSettingToggleRow("Подстраиваться под обои", "Акцентные цвета фона подбираются по текущим обоям рабочего стола", swTheme));

            ToggleSwitch swWall = new ToggleSwitch();
            swWall.OnColor = Palette.BlueColor;
            swWall.IsOn = _settings.WallpaperBackdrop;
            swWall.Toggled += delegate(bool on)
            {
                _settings.WallpaperBackdrop = on;
                _settings.Save();
                ApplyDesktopSettings();
            };
            game.Children.Add(BuildSettingToggleRow("Обои на фоне панели", "Показывать затемнённые обои за интерфейсом, чтобы панель сочеталась с рабочим столом", swWall));

            root.Children.Add(BuildSettingsSection("ИГРОВОЙ РЕЖИМ И ОФОРМЛЕНИЕ", game));

            // Notifications
            StackPanel alerts = new StackPanel();
            ToggleSwitch swAlerts = new ToggleSwitch();
            swAlerts.OnColor = Palette.AmberColor;
            swAlerts.IsOn = _settings.AlertsEnabled;
            swAlerts.Toggled += delegate(bool on)
            {
                _settings.AlertsEnabled = on;
                _settings.Save();
                _cpuAlertState = 0;
                _gpuAlertState = 0;
                ShowToast(on ? "Оповещения о перегреве включены" : "Оповещения о перегреве выключены");
                if (on && _snap != null) ProcessAlerts(_snap);
            };
            alerts.Children.Add(BuildSettingToggleRow("Оповещать о перегреве", "Всплывающее уведомление Windows при превышении порога температуры", swAlerts));
            alerts.Children.Add(BuildThresholdRow("Порог температуры CPU", "Пакет процессора; критический уровень на 8°C выше", _settings.CpuWarn, true, 60, 95));
            alerts.Children.Add(BuildThresholdRow("Порог температуры GPU", "Ядро видеокарты; критический уровень на 8°C выше", _settings.GpuWarn, false, 60, 92));
            root.Children.Add(BuildSettingsSection("ОПОВЕЩЕНИЯ О ПЕРЕГРЕВЕ", alerts));

            // Privacy / data
            Border info = new Border();
            info.CornerRadius = new CornerRadius(13);
            info.Background = Palette.A(Palette.GreenColor, 18);
            info.BorderBrush = Palette.A(Palette.GreenColor, 64);
            info.BorderThickness = new Thickness(1);
            info.Padding = new Thickness(14, 11, 14, 12);
            Grid infoContent = new Grid();
            infoContent.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            infoContent.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid icon = new Grid();
            icon.Width = 20;
            icon.Height = 20;
            icon.VerticalAlignment = VerticalAlignment.Top;
            icon.Children.Add(Ui.Icon("shield", 18, Palette.GreenColor));
            infoContent.Children.Add(icon);
            StackPanel texts = new StackPanel();
            texts.Margin = new Thickness(10, 0, 0, 0);
            TextBlock infoTitle = Ui.Txt("Данные остаются на этом компьютере", 12.2, FontWeights.SemiBold, Palette.Text);
            texts.Children.Add(infoTitle);
            TextBlock infoText = Ui.Txt("REDLINE не отправляет показатели ПК в интернет и не использует облачные сервисы. Сетевой запрос выполняется только по нажатию «Проверить соединение» на вкладке «Сеть».", 11.2, FontWeights.Normal, Palette.Muted);
            infoText.TextWrapping = TextWrapping.Wrap;
            infoText.LineHeight = 16;
            infoText.Margin = new Thickness(0, 3, 0, 0);
            texts.Children.Add(infoText);
            Grid.SetColumn(texts, 1);
            infoContent.Children.Add(texts);
            info.Child = infoContent;
            root.Children.Add(info);
            string settingsPath = _publicPreview ? @"%LOCALAPPDATA%\RedlineControl\settings.ini" : AppSettings.FilePath;
            TextBlock path = Ui.Txt("Настройки сохраняются автоматически  ·  " + settingsPath, 10.1, FontWeights.Normal, Palette.Dim);
            path.Margin = new Thickness(2, 8, 0, 0);
            root.Children.Add(path);

            Grid footer = new Grid();
            footer.Margin = new Thickness(0, 16, 0, 0);
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            TextBlock source = Ui.Txt("Источник датчиков: " + (_snap != null ? _snap.SensorSource : "LibreHardwareMonitor 0.9.6 · PawnIO 2.2.0"), 10.6, FontWeights.Normal, Palette.Dim);
            source.VerticalAlignment = VerticalAlignment.Center;
            footer.Children.Add(source);
            RButton done = Ui.Button("Готово", "check", delegate { CloseModal(); }, true, false, false, 40, 12.5);
            done.MinWidth = 132;
            Grid.SetColumn(done, 1);
            footer.Children.Add(done);
            root.Children.Add(footer);

            _modalPanel.Width = 900;
            _modalPanel.MinWidth = 0;
            ScrollViewer scroll = new ScrollViewer();
            scroll.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            scroll.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
            scroll.MaxHeight = 740;
            scroll.Content = root;
            OpenModal(scroll);
        }

        private Border BuildSettingsSection(string title, UIElement content)
        {
            Border section = new Border();
            section.CornerRadius = new CornerRadius(15);
            section.Background = Palette.A(255, 255, 255, 6);
            section.BorderBrush = Palette.A(255, 255, 255, 14);
            section.BorderThickness = new Thickness(1);
            section.Padding = new Thickness(16, 12, 16, 10);
            section.Margin = new Thickness(0, 0, 0, 11);
            StackPanel sp = new StackPanel();
            TextBlock h = Ui.Txt(title, 9.7, FontWeights.SemiBold, Palette.Muted);
            h.Margin = new Thickness(0, 0, 0, 4);
            sp.Children.Add(h);
            sp.Children.Add(content);
            section.Child = sp;
            return section;
        }

        private Grid BuildSettingToggleRow(string title, string subtitle, ToggleSwitch toggle)
        {
            Grid g = new Grid();
            g.Height = 46;
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel sp = new StackPanel();
            sp.VerticalAlignment = VerticalAlignment.Center;
            sp.Children.Add(Ui.Txt(title, 12.9, FontWeights.SemiBold, Palette.Text));
            TextBlock sub = Ui.Txt(subtitle, 10.7, FontWeights.Normal, Palette.Muted);
            sub.Margin = new Thickness(0, 2, 0, 0);
            sp.Children.Add(sub);
            g.Children.Add(sp);
            toggle.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(toggle, 1);
            g.Children.Add(toggle);
            return g;
        }

        private Grid BuildThresholdRow(string title, string subtitle, double initial, bool isCpu, double min, double max)
        {
            Grid g = new Grid();
            g.Height = 53;
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(230) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(62) });
            StackPanel sp = new StackPanel();
            sp.VerticalAlignment = VerticalAlignment.Center;
            sp.Children.Add(Ui.Txt(title, 12.3, FontWeights.SemiBold, Palette.Text));
            TextBlock sub = Ui.Txt(subtitle, 10.2, FontWeights.Normal, Palette.Muted);
            sub.Margin = new Thickness(0, 2, 0, 0);
            sub.TextWrapping = TextWrapping.Wrap;
            sub.MaxWidth = 218;
            sp.Children.Add(sub);
            g.Children.Add(sp);
            RedSlider slider = new RedSlider();
            slider.Min = min;
            slider.Max = max;
            slider.Step = 1;
            slider.Height = 32;
            slider.VerticalAlignment = VerticalAlignment.Center;
            slider.Margin = new Thickness(12, 0, 14, 0);
            slider.FillColor = isCpu ? Palette.AccentColor : Palette.AmberColor;
            slider.FillColor2 = isCpu ? Palette.AccentHotColor : Color.FromRgb(255, 208, 112);
            slider.SetValueSilent(initial);
            Grid.SetColumn(slider, 1);
            g.Children.Add(slider);
            TextBlock valueText = Ui.Number(initial.ToString("0", Palette.Ru) + "°C", 19, isCpu ? Palette.Accent : Palette.Amber);
            valueText.TextAlignment = TextAlignment.Right;
            valueText.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(valueText, 2);
            g.Children.Add(valueText);
            slider.ValueChanged += delegate(double v)
            {
                if (isCpu) _settings.CpuWarn = v; else _settings.GpuWarn = v;
                _settings.Save();
                valueText.Text = v.ToString("0", Palette.Ru) + "°C";
                if (!isCpu) valueText.Foreground = Palette.Amber;
                _cpuAlertState = 0;
                _gpuAlertState = 0;
                if (_snap != null) ProcessAlerts(_snap);
            };
            return g;
        }
    }
}
