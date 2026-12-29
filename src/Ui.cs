using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace RedlineControl
{
    public static class Palette
    {
        public static readonly CultureInfo Ru = CultureInfo.GetCultureInfo("ru-RU");
        public static readonly Color BgColor = Color.FromRgb(7, 8, 11);
        public static readonly Color AccentColor = Color.FromRgb(255, 52, 72);
        public static readonly Color AccentHotColor = Color.FromRgb(255, 122, 89);
        public static readonly Color AccentDarkColor = Color.FromRgb(201, 25, 54);
        public static readonly Color AmberColor = Color.FromRgb(255, 168, 74);
        public static readonly Color TealColor = Color.FromRgb(42, 211, 192);
        public static readonly Color VioletColor = Color.FromRgb(171, 134, 255);
        public static readonly Color BlueColor = Color.FromRgb(89, 157, 255);
        public static readonly Color GreenColor = Color.FromRgb(81, 221, 146);
        public static readonly Color RedColor = Color.FromRgb(255, 78, 92);
        public static readonly Color TextColor = Color.FromRgb(242, 244, 249);
        public static readonly Color MutedColor = Color.FromRgb(147, 153, 170);
        public static readonly Color DimColor = Color.FromRgb(100, 106, 124);
        public static readonly Color CardTopColor = Color.FromRgb(21, 24, 32);
        public static readonly Color CardBottomColor = Color.FromRgb(13, 15, 21);

        public static readonly SolidColorBrush Text = B(TextColor);
        public static readonly SolidColorBrush Muted = B(MutedColor);
        public static readonly SolidColorBrush Dim = B(DimColor);
        public static readonly SolidColorBrush Accent = B(AccentColor);
        public static readonly SolidColorBrush AccentHot = B(AccentHotColor);
        public static readonly SolidColorBrush Amber = B(AmberColor);
        public static readonly SolidColorBrush Teal = B(TealColor);
        public static readonly SolidColorBrush Violet = B(VioletColor);
        public static readonly SolidColorBrush Blue = B(BlueColor);
        public static readonly SolidColorBrush Green = B(GreenColor);
        public static readonly SolidColorBrush Red = B(RedColor);
        public static readonly SolidColorBrush White = B(255, 255, 255);
        public static readonly SolidColorBrush Transparent = Brushes.Transparent;

        public static FontFamily FamilyText = new FontFamily("Segoe UI");
        public static FontFamily FamilyDisplay = new FontFamily("Bahnschrift");
        public static FontFamily FamilyMono = new FontFamily("Consolas");
        public static FontFamily FamilyIcons = new FontFamily("Segoe MDL2 Assets");

        public static SolidColorBrush B(byte r, byte g, byte b)
        {
            SolidColorBrush br = new SolidColorBrush(Color.FromRgb(r, g, b));
            br.Freeze();
            return br;
        }

        public static SolidColorBrush B(Color c)
        {
            SolidColorBrush br = new SolidColorBrush(c);
            br.Freeze();
            return br;
        }

        public static SolidColorBrush A(Color c, byte alpha)
        {
            SolidColorBrush br = new SolidColorBrush(Color.FromArgb(alpha, c.R, c.G, c.B));
            br.Freeze();
            return br;
        }

        public static SolidColorBrush A(byte r, byte g, byte b, byte alpha)
        {
            SolidColorBrush br = new SolidColorBrush(Color.FromArgb(alpha, r, g, b));
            br.Freeze();
            return br;
        }

        public static Color Mix(Color a, Color b, double t)
        {
            t = TelemetryService.Clamp(t, 0, 1);
            return Color.FromRgb((byte)(a.R + (b.R - a.R) * t), (byte)(a.G + (b.G - a.G) * t), (byte)(a.B + (b.B - a.B) * t));
        }

        public static LinearGradientBrush Grad(Color from, Color to, double angle = 90)
        {
            LinearGradientBrush br = new LinearGradientBrush(from, to, angle);
            br.Freeze();
            return br;
        }

        public static LinearGradientBrush GradStops(Color[] colors, double[] positions, double angle = 0)
        {
            LinearGradientBrush br = new LinearGradientBrush();
            br.StartPoint = new Point(0, 0);
            br.EndPoint = new Point(1, 0);
            br.MappingMode = BrushMappingMode.RelativeToBoundingBox;
            br.GradientStops.Add(new GradientStop(colors[0], positions[0]));
            br.GradientStops.Add(new GradientStop(colors[1], positions[1]));
            if (colors.Length > 2) br.GradientStops.Add(new GradientStop(colors[2], positions[2]));
            if (colors.Length > 3) br.GradientStops.Add(new GradientStop(colors[3], positions[3]));
            br.Freeze();
            return br;
        }

        public static LinearGradientBrush Grad(Color[] colors, double[] positions, double angle = 0)
        {
            LinearGradientBrush br = new LinearGradientBrush();
            br.StartPoint = new Point(0, 0);
            br.EndPoint = new Point(1, 0);
            for (int i = 0; i < colors.Length; i++) br.GradientStops.Add(new GradientStop(colors[i], positions[i]));
            br.Freeze();
            return br;
        }
    }

    public static class Ui
    {
        public static TextFormattingMode TextMode = TextFormattingMode.Display;
        public static readonly Brush Text = Palette.Text;
        public static readonly Brush Muted = Palette.Muted;
        public static readonly Brush Dim = Palette.Dim;

        public static TextBlock Txt(string text, double size, FontWeight weight, Brush brush, string family = "Segoe UI")
        {
            TextBlock tb = new TextBlock();
            tb.Text = text ?? "";
            tb.FontFamily = new FontFamily(family);
            tb.FontSize = size;
            tb.FontWeight = weight;
            tb.Foreground = brush;
            tb.TextTrimming = TextTrimming.CharacterEllipsis;
            TextOptions.SetTextFormattingMode(tb, TextMode);
            Typography.SetNumeralAlignment(tb, FontNumeralAlignment.Tabular);
            return tb;
        }

        public static TextBlock Label(string text, double size = 11, Brush brush = null, bool bold = true, bool caps = false)
        {
            TextBlock tb = Txt(caps ? text.ToUpper(Palette.Ru) : text, size, bold ? FontWeights.SemiBold : FontWeights.Normal, brush ?? Palette.Muted);
            return tb;
        }

        public static TextBlock Number(string text, double size = 32, Brush brush = null, double spacing = 0)
        {
            TextBlock tb = Txt(text, size, FontWeights.SemiBold, brush ?? Palette.Text, "Bahnschrift");
            tb.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
            tb.LineHeight = size * 1.04;
            return tb;
        }

        public static void SetText(TextBlock tb, string text)
        {
            if (tb != null) tb.Text = text ?? "";
        }

        public static Border Card(Color? accent = null, double radius = 18, double padding = 0)
        {
            Border b = new Border();
            b.CornerRadius = new CornerRadius(radius);
            b.Padding = new Thickness(padding);
            b.BorderThickness = new Thickness(1);
            if (accent.HasValue)
            {
                Color a = accent.Value;
                b.BorderBrush = Palette.A(Palette.Mix(a, Colors.White, 0.22), 120);
                LinearGradientBrush bg = new LinearGradientBrush();
                bg.StartPoint = new Point(0, 0);
                bg.EndPoint = new Point(1, 1);
                bg.GradientStops.Add(new GradientStop(Color.FromArgb(255, (byte)(18 + a.R * 0.22), (byte)(20 + a.G * 0.22), (byte)(30 + a.B * 0.22)), 0));
                bg.GradientStops.Add(new GradientStop(Color.FromArgb(255, (byte)(14 + a.R * 0.11), (byte)(15 + a.G * 0.11), (byte)(22 + a.B * 0.11)), 0.55));
                bg.GradientStops.Add(new GradientStop(Palette.Mix(Palette.CardBottomColor, a, 0.10), 1));
                bg.Freeze();
                b.Background = bg;
            }
            else
            {
                b.BorderBrush = Palette.A(Palette.Mix(Palette.VioletColor, Colors.White, 0.08), 34);
                b.Background = Palette.Grad(
                    Palette.Mix(Palette.CardTopColor, Palette.VioletColor, 0.12),
                    Palette.Mix(Palette.CardBottomColor, Palette.VioletColor, 0.07), 90);
            }
            b.SnapsToDevicePixels = true;
            b.UseLayoutRounding = true;
            return b;
        }

        public static DropShadowEffect IosShadow(Color color, double opacity = 0.34, double blur = 12, double depth = 2)
        {
            DropShadowEffect e = new DropShadowEffect();
            e.Color = color;
            e.BlurRadius = blur;
            e.ShadowDepth = depth;
            e.Direction = 270;
            e.Opacity = opacity;
            e.RenderingBias = RenderingBias.Performance;
            e.Freeze();
            return e;
        }

        public static Border Pill(string text, Color color, double fontSize = 11)
        {
            Border b = new Border();
            b.CornerRadius = new CornerRadius(20);
            b.Background = Palette.A(color, 28);
            b.BorderBrush = Palette.A(color, 76);
            b.BorderThickness = new Thickness(1);
            b.Padding = new Thickness(9, 3, 9, 4);
            TextBlock tb = Txt(text, fontSize, FontWeights.SemiBold, Palette.B(color));
            tb.TextTrimming = TextTrimming.None;
            b.Child = tb;
            b.HorizontalAlignment = HorizontalAlignment.Left;
            b.VerticalAlignment = VerticalAlignment.Center;
            return b;
        }

        public static Border Dot(Color color, double size = 7)
        {
            Border b = new Border();
            b.Width = size;
            b.Height = size;
            b.CornerRadius = new CornerRadius(size / 2);
            b.Background = Palette.B(color);
            b.VerticalAlignment = VerticalAlignment.Center;
            return b;
        }

        public static Border Divider(double opacity = 16, double marginTop = 0, double marginBottom = 0)
        {
            Border b = new Border();
            b.Height = 1;
            b.Background = Palette.A(255, 255, 255, (byte)opacity);
            b.Margin = new Thickness(0, marginTop, 0, marginBottom);
            b.SnapsToDevicePixels = true;
            return b;
        }

        public static Grid Icon(string name, double size, Color color, double thickness = 2.0)
        {
            string data;
            if (!Icons.Map.TryGetValue(name, out data)) data = Icons.Map["overview"];
            Path path = new Path();
            path.Data = Geometry.Parse(data);
            path.Stroke = Palette.B(color);
            path.StrokeThickness = thickness;
            path.StrokeStartLineCap = PenLineCap.Round;
            path.StrokeEndLineCap = PenLineCap.Round;
            path.StrokeLineJoin = PenLineJoin.Round;
            path.Fill = Brushes.Transparent;
            path.SnapsToDevicePixels = true;
            Canvas canvas = new Canvas();
            canvas.Width = 24;
            canvas.Height = 24;
            canvas.Children.Add(path);
            Viewbox vb = new Viewbox();
            vb.Width = size;
            vb.Height = size;
            vb.Stretch = Stretch.Uniform;
            vb.Child = canvas;
            vb.HorizontalAlignment = HorizontalAlignment.Center;
            vb.VerticalAlignment = VerticalAlignment.Center;
            vb.IsHitTestVisible = false;
            Grid holder = new Grid();
            holder.Children.Add(vb);
            holder.Width = size;
            holder.Height = size;
            holder.VerticalAlignment = VerticalAlignment.Center;
            holder.HorizontalAlignment = HorizontalAlignment.Center;
            return holder;
        }

        public static RButton Button(string text, string icon, EventHandler onClick, bool primary = false, bool danger = false, bool ghost = false, double height = 40, double fontSize = 13.0, string tooltip = null)
        {
            RButton b = new RButton();
            b.Height = height;
            b.Padding = new Thickness(text == null ? 0 : 16, 0, text == null ? 0 : 16, 0);
            b.CornerRadius = new CornerRadius(14);
            Color shadowColor = Color.FromRgb(0, 0, 0);
            double shadowOpacity = 0.16;
            if (primary)
            {
                Color hot = Color.FromRgb(255, 146, 62);
                Color mid = Color.FromRgb(255, 61, 154);
                Color dark = Color.FromRgb(164, 75, 255);
                b.SetPalette(
                    Palette.Grad(new Color[] { Palette.Mix(hot, Colors.White, 0.15), mid, dark }, new double[] { 0, 0.52, 1 }, 0),
                    Palette.Grad(new Color[] { Palette.Mix(hot, Colors.White, 0.32), Palette.Mix(mid, Colors.White, 0.10), dark }, new double[] { 0, 0.52, 1 }, 0),
                    Palette.Grad(mid, Palette.Mix(dark, Colors.Black, 0.10), 0),
                    Palette.A(255, 255, 255, 70), Palette.A(255, 255, 255, 150), Palette.A(255, 255, 255, 90));
                shadowColor = mid;
                shadowOpacity = 0.42;
            }
            else if (danger)
            {
                b.SetPalette(
                    Palette.A(255, 62, 78, 34), Palette.A(255, 62, 78, 64), Palette.A(255, 62, 78, 88),
                    Palette.A(255, 78, 92, 96), Palette.A(255, 78, 92, 180), Palette.A(255, 78, 92, 210));
                shadowColor = Palette.RedColor;
                shadowOpacity = 0.30;
            }
            else if (ghost)
            {
                b.SetPalette(
                    Palette.A(255, 255, 255, 12), Palette.A(255, 255, 255, 22), Palette.A(255, 255, 255, 34),
                    Palette.A(255, 255, 255, 20), Palette.A(255, 255, 255, 44), Palette.A(255, 255, 255, 56));
            }
            else
            {
                b.SetPalette(
                    Palette.Grad(Color.FromArgb(255, 46, 49, 62), Color.FromArgb(255, 28, 30, 40), 90),
                    Palette.Grad(Color.FromArgb(255, 62, 66, 84), Color.FromArgb(255, 36, 38, 50), 90),
                    Palette.Grad(Color.FromArgb(255, 32, 34, 44), Color.FromArgb(255, 22, 24, 33), 90),
                    Palette.A(255, 255, 255, 40), Palette.A(255, 255, 255, 80), Palette.A(255, 255, 255, 60));
            }
            Color fg = primary ? Colors.White : (danger ? Palette.RedColor : Palette.TextColor);
            StackPanel sp = new StackPanel();
            sp.Orientation = Orientation.Horizontal;
            sp.VerticalAlignment = VerticalAlignment.Center;
            sp.HorizontalAlignment = HorizontalAlignment.Center;
            if (icon != null)
            {
                sp.Children.Add(Icon(icon, Math.Max(14, fontSize + 3), fg));
                if (text != null) sp.Children.Add(new Border { Width = 8 });
            }
            if (text != null)
            {
                TextBlock tb = Txt(text, fontSize, FontWeights.SemiBold, Palette.B(fg));
                tb.VerticalAlignment = VerticalAlignment.Center;
                tb.TextTrimming = TextTrimming.None;
                sp.Children.Add(tb);
            }
            b.Child = sp;
            b.Effect = IosShadow(shadowColor, shadowOpacity, 12, 2);
            if (onClick != null) b.Click += onClick;
            if (tooltip != null) ToolTipService.SetToolTip(b, tooltip);
            return b;
        }

        public static RButton IconButton(string icon, string tooltip, EventHandler onClick, bool active = false, double size = 36, double iconSize = 18)
        {
            RButton b = new RButton();
            b.Width = size;
            b.Height = size;
            b.CornerRadius = new CornerRadius(12);
            if (active)
            {
                b.SetPalette(
                    Palette.Grad(Palette.Mix(Palette.AccentColor, Colors.White, 0.14), Palette.AccentColor, 0),
                    Palette.Grad(Palette.Mix(Palette.AccentHotColor, Colors.White, 0.22), Palette.AccentHotColor, 0),
                    Palette.Grad(Palette.AccentColor, Palette.AccentDarkColor, 0),
                    Palette.A(Palette.AccentHotColor, 150), Palette.A(255, 255, 255, 190), Palette.A(Palette.AccentDarkColor, 150));
            }
            else
                b.SetPalette(
                    Palette.A(255, 255, 255, 12), Palette.A(255, 255, 255, 24), Palette.A(255, 255, 255, 36),
                    Palette.A(255, 255, 255, 26), Palette.A(255, 255, 255, 52), Palette.A(255, 255, 255, 64));
            Grid g = new Grid();
            UIElement ic = Icon(icon, iconSize, active ? Colors.White : Palette.MutedColor);
            g.Children.Add(ic);
            b.Child = g;
            b.Effect = active ? IosShadow(Palette.AccentColor, 0.38, 10, 2) : IosShadow(Color.FromRgb(0, 0, 0), 0.14, 8, 1);
            if (onClick != null) b.Click += onClick;
            if (tooltip != null) ToolTipService.SetToolTip(b, tooltip);
            return b;
        }

        public static SolidColorBrush Fg(Color c)
        {
            return Palette.B(c);
        }

        public static string FormatRate(double bytesPerSec)
        {
            if (double.IsNaN(bytesPerSec) || bytesPerSec < 0) return "—";
            if (bytesPerSec >= 1048576.0) return (bytesPerSec / 1048576.0).ToString("0.00", Palette.Ru) + " МБ/с";
            if (bytesPerSec >= 1024.0) return (bytesPerSec / 1024.0).ToString("0.0", Palette.Ru) + " КБ/с";
            return bytesPerSec.ToString("0", Palette.Ru) + " Б/с";
        }

        public static string FormatData(long bytes)
        {
            if (bytes >= 1099511627776L) return (bytes / 1099511627776.0).ToString("0.00", Palette.Ru) + " ТБ";
            if (bytes >= 1073741824L) return (bytes / 1073741824.0).ToString("0.0", Palette.Ru) + " ГБ";
            if (bytes >= 1048576L) return (bytes / 1048576.0).ToString("0.0", Palette.Ru) + " МБ";
            if (bytes >= 1024L) return (bytes / 1024.0).ToString("0", Palette.Ru) + " КБ";
            return bytes.ToString(Palette.Ru) + " Б";
        }

        public static string FormatSpeedMBs(double bytesPerSec)
        {
            if (double.IsNaN(bytesPerSec)) return "—";
            if (bytesPerSec >= 1048576.0) return (bytesPerSec / 1048576.0).ToString("0.00", Palette.Ru) + " МБ/с";
            if (bytesPerSec >= 1024.0) return (bytesPerSec / 1024.0).ToString("0.0", Palette.Ru) + " КБ/с";
            return bytesPerSec.ToString("0", Palette.Ru) + " Б/с";
        }

        public static string FormatTemp(double v)
        {
            if (double.IsNaN(v)) return "—";
            return v.ToString("0", Palette.Ru) + "°C";
        }

        public static string FormatTempNumber(double v)
        {
            if (double.IsNaN(v)) return "—";
            return v.ToString("0", Palette.Ru);
        }

        public static string FormatPercent(double v)
        {
            if (double.IsNaN(v)) return "—";
            return v.ToString("0", Palette.Ru) + "%";
        }

        public static string FormatFreq(double mhz)
        {
            if (double.IsNaN(mhz)) return "—";
            if (mhz >= 1000) return (mhz / 1000.0).ToString("0.00", Palette.Ru) + " ГГц";
            return mhz.ToString("0", Palette.Ru) + " МГц";
        }

        public static string FormatGHz(double mhz)
        {
            if (double.IsNaN(mhz)) return "—";
            return (mhz / 1000.0).ToString("0.00", Palette.Ru) + " ГГц";
        }

        public static string FormatGB(double gb)
        {
            if (double.IsNaN(gb)) return "—";
            return gb.ToString("0.0", Palette.Ru) + " ГБ";
        }

        public static string FormatUptime(long seconds)
        {
            if (seconds < 0) seconds = 0;
            long days = seconds / 86400;
            long hours = (seconds % 86400) / 3600;
            long mins = (seconds % 3600) / 60;
            if (days > 0) return string.Format(Palette.Ru, "{0} д {1:00} ч {2:00} мин", days, hours, mins);
            if (hours > 0) return string.Format(Palette.Ru, "{0} ч {1:00} мин", hours, mins);
            return string.Format(Palette.Ru, "{0} мин", mins);
        }

        public static string RuDate(DateTime time)
        {
            return time.ToString("d MMMM, dddd", Palette.Ru).Replace(".", "");
        }

        public static Color TempColor(double t, double warn, double critical)
        {
            if (double.IsNaN(t)) return Palette.DimColor;
            if (t >= critical) return Palette.RedColor;
            if (t >= warn) return Palette.AmberColor;
            return Palette.GreenColor;
        }

        public static double NiceCeil(double v)
        {
            if (v <= 0 || double.IsNaN(v) || double.IsInfinity(v)) return 1;
            double exp = Math.Pow(10, Math.Floor(Math.Log10(v)));
            double f = v / exp;
            double nf;
            if (f <= 1) nf = 1; else if (f <= 2) nf = 2; else if (f <= 5) nf = 5; else nf = 10;
            return nf * exp;
        }
    }

    public static class Icons
    {
        public static readonly Dictionary<string, string> Map = new Dictionary<string, string>
        {
            { "overview", "M4 4 L10 4 L10 10 L4 10 Z M14 4 L20 4 L20 10 L14 10 Z M4 14 L10 14 L10 20 L4 20 Z M14 14 L20 14 L20 20 L14 20 Z" },
            { "cooling", "M14 14.7 L14 5 A2 2 0 0 0 10 5 L10 14.7 A4 4 0 1 0 14 14.7 Z M12 9 L12 17" },
            { "system", "M7 7 L17 7 L17 17 L7 17 Z M10 10 L14 10 L14 14 L10 14 Z M9 3 L9 7 M15 3 L15 7 M9 17 L9 21 M15 17 L15 21 M3 9 L7 9 M3 15 L7 15 M17 9 L21 9 M17 15 L21 15" },
            { "storage", "M4 5 L20 5 L20 19 L4 19 Z M4 11 L20 11 M7 15 L8 15 M11 15 L17 15" },
            { "network", "M12 3 A9 9 0 1 0 12 21 A9 9 0 1 0 12 3 Z M3 12 L21 12 M12 3 C15.5 6.5 15.5 17.5 12 21 M12 3 C8.5 6.5 8.5 17.5 12 21" },
            { "control", "M4 7 L12 7 M16 7 L20 7 M14 4 L14 10 M4 17 L8 17 M12 17 L20 17 M10 14 L10 20" },
            { "settings", "M12 8.5 A3.5 3.5 0 1 0 12 15.5 A3.5 3.5 0 1 0 12 8.5 M12 2 L12 4 M12 20 L12 22 M2 12 L4 12 M20 12 L22 12 M4.9 4.9 L6.3 6.3 M17.7 17.7 L19.1 19.1 M19.1 4.9 L17.7 6.3 M6.3 17.7 L4.9 19.1" },
            { "pin", "M9 3 L15 3 L14 9 L18 12 L18 14 L6 14 L6 12 L10 9 Z M12 14 L12 21" },
            { "minimize", "M5 12 L19 12" },
            { "close", "M6 6 L18 18 M18 6 L6 18" },
            { "volume", "M4 9 L8 9 L13 5 L13 19 L8 15 L4 15 Z M16 9 A4 4 0 0 1 16 15 M18 6.5 A8 8 0 0 1 18 17.5" },
            { "mute", "M4 9 L8 9 L13 5 L13 19 L8 15 L4 15 Z M16 9 L21 15 M21 9 L16 15" },
            { "power", "M12 3 L12 11 M7.2 6.2 A8 8 0 1 0 16.8 6.2" },
            { "lock", "M6 11 L18 11 L18 20 L6 20 Z M8.5 11 L8.5 8 A3.5 3.5 0 0 1 15.5 8 L15.5 11 M12 14 L12 17" },
            { "sleep", "M20 15.5 A8.5 8.5 0 0 1 8.5 4 A8.5 8.5 0 1 0 20 15.5 Z" },
            { "restart", "M20 12 A8 8 0 1 1 17.7 6.3 M20 4 L20 10 L14 10" },
            { "folder", "M3 6 L8 6 L10 8 L21 8 L21 19 L3 19 Z" },
            { "terminal", "M3 5 L21 5 L21 19 L3 19 Z M7 9 L10 12 L7 15 M12 15 L17 15" },
            { "notepad", "M6 3 L18 3 L18 21 L6 21 Z M9 8 L15 8 M9 12 L15 12 M9 16 L13 16" },
            { "calc", "M5 3 L19 3 L19 21 L5 21 Z M8 7 L16 7 M8 11 L8.01 11 M12 11 L12.01 11 M16 11 L16.01 11 M8 15 L8.01 15 M12 15 L12.01 15 M16 15 L16.01 15 M8 18 L8.01 18 M12 18 L12.01 18 M16 18 L16.01 18" },
            { "devices", "M6 6 L18 6 L18 18 L6 18 Z M9.5 9.5 L14.5 9.5 L14.5 14.5 L9.5 14.5 Z M9 3 L9 6 M15 3 L15 6 M9 18 L9 21 M15 18 L15 21 M3 9 L6 9 M3 15 L6 15 M18 9 L21 9 M18 15 L21 15" },
            { "info", "M12 3 A9 9 0 1 0 12 21 A9 9 0 1 0 12 3 Z M12 11 L12 17 M12 7.5 L12.01 7.5" },
            { "gpu", "M3 7 L21 7 L21 17 L3 17 Z M7 17 L7 20 M17 17 L17 20 M6 10 L10 10 L10 14 L6 14 Z M14 10 L18 10 M14 13 L18 13" },
            { "ram", "M3 7 L21 7 L21 16 L3 16 Z M6 10 L6 13 M10 10 L10 13 M14 10 L14 13 M18 10 L18 13 M6 16 L6 19 M18 16 L18 19" },
            { "wifi", "M3 9 C7 5 17 5 21 9 M6.5 12.5 C9.5 9.5 14.5 9.5 17.5 12.5 M10 16 C11.2 15 12.8 15 14 16 M12 19.5 L12.01 19.5" },
            { "check", "M5 12.5 L10 17.5 L19 7" },
            { "warning", "M12 3 L22 21 L2 21 Z M12 9 L12 14 M12 17.5 L12.01 17.5" },
            { "refresh", "M20 12 A8 8 0 1 1 17.7 6.3 M20 4 L20 10 L14 10" },
            { "arrowDown", "M12 4 L12 20 M6 14 L12 20 L18 14" },
            { "arrowUp", "M12 20 L12 4 M6 10 L12 4 L18 10" },
            { "shield", "M12 3 L20 6 L20 11 C20 16 16.5 20 12 22 C7.5 20 4 16 4 11 L4 6 Z M8.5 12 L11 14.5 L15.5 9.5" },
            { "clock", "M12 3 A9 9 0 1 0 12 21 A9 9 0 1 0 12 3 Z M12 7 L12 12 L15.5 14" },
            { "bolt", "M13 2 L4 14 L11 14 L10 22 L20 9 L13 9 Z" },
            { "activity", "M2 12 L6 12 L9 4 L14 20 L17 12 L22 12" },
            { "display", "M3 4 L21 4 L21 17 L3 17 Z M8 21 L16 21 M12 17 L12 21" },
            { "search", "M10.5 4 A6.5 6.5 0 1 0 10.5 17 A6.5 6.5 0 1 0 10.5 4 Z M15.5 15.5 L21 21" },
            { "gamepad", "M7 7 L17 7 A2 2 0 0 1 19 9 L19 15 A2 2 0 0 1 17 17 L15 17 L15 19 L9 19 L9 17 L7 17 A2 2 0 0 1 5 15 L5 9 A2 2 0 0 1 7 7 Z M8.5 10.5 L8.5 13.5 M7 12 L10 12 M15.5 10.5 L15.5 13.5 M14 12 L17 12" }
        };
    }

    public class RButton : Border
    {
        public event EventHandler Click;
        private Brush _normal = Brushes.Transparent;
        private Brush _hover = Brushes.Transparent;
        private Brush _pressed = Brushes.Transparent;
        private Brush _normalBorder = Brushes.Transparent;
        private Brush _hoverBorder = Brushes.Transparent;
        private Brush _pressedBorder = Brushes.Transparent;
        private bool _isPressed;
        private bool _hoverEnabled = true;

        public RButton()
        {
            Cursor = Cursors.Hand;
            Focusable = false;
            SnapsToDevicePixels = true;
            UseLayoutRounding = true;
            BorderThickness = new Thickness(1);
            Background = Brushes.Transparent;
            MouseEnter += delegate { if (!_hoverEnabled) UpdateVisual(); };
            MouseLeave += delegate { UpdateVisual(); };
            IsEnabledChanged += HandleIsEnabledChanged;
        }

        private void HandleIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            Opacity = IsEnabled ? 1.0 : 0.42;
            UpdateVisual();
        }

        public void SetHoverEnabled(bool enabled)
        {
            _hoverEnabled = enabled;
            UpdateVisual();
        }

        public void SetPalette(Brush normal, Brush hover, Brush pressed, Brush normalBorder = null, Brush hoverBorder = null, Brush pressedBorder = null)
        {
            _normal = normal ?? Brushes.Transparent;
            _hover = hover ?? _normal;
            _pressed = pressed ?? _hover;
            _normalBorder = normalBorder ?? Brushes.Transparent;
            _hoverBorder = hoverBorder ?? _normalBorder;
            _pressedBorder = pressedBorder ?? _hoverBorder;
            UpdateVisual();
        }

        public void SetNormal(Brush normal)
        {
            _normal = normal ?? Brushes.Transparent;
            UpdateVisual();
        }

        private void UpdateVisual()
        {
            if (!_hoverEnabled)
            {
                Background = _normal;
                BorderBrush = _normalBorder;
                return;
            }
            if (!IsEnabled)
            {
                Background = _normal;
                BorderBrush = _normalBorder;
                return;
            }
            if (_isPressed)
            {
                Background = _pressed;
                BorderBrush = _pressedBorder;
            }
            else if (IsMouseOver)
            {
                Background = _hover;
                BorderBrush = _hoverBorder;
            }
            else
            {
                Background = _normal;
                BorderBrush = _normalBorder;
            }
        }

        protected override void OnMouseEnter(MouseEventArgs e)
        {
            base.OnMouseEnter(e);
            UpdateVisual();
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            UpdateVisual();
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            if (!IsEnabled) return;
            _isPressed = true;
            CaptureMouse();
            UpdateVisual();
            e.Handled = true;
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            if (!_isPressed) return;
            bool fire = IsMouseOver && IsEnabled;
            _isPressed = false;
            if (IsMouseCaptured) ReleaseMouseCapture();
            UpdateVisual();
            e.Handled = true;
            if (fire)
            {
                EventHandler handler = Click;
                if (handler != null) handler(this, EventArgs.Empty);
            }
        }

        protected override void OnLostMouseCapture(MouseEventArgs e)
        {
            base.OnLostMouseCapture(e);
            _isPressed = false;
            UpdateVisual();
        }

    }

    public class RedSlider : FrameworkElement
    {
        public event Action<double> ValueChanged;
        private double _value;
        private bool _dragging;
        public double Min = 0;
        public double Max = 100;
        public double Step = 1;
        public Color FillColor = Palette.AccentColor;
        public Color FillColor2 = Palette.AccentHotColor;
        public Color TrackColor = Color.FromArgb(40, 255, 255, 255);
        public double TrackHeight = 6;
        public bool Enabled = true;

        public RedSlider()
        {
            Height = 30;
            MinHeight = 28;
            Cursor = Cursors.Hand;
            Focusable = false;
            IsHitTestVisible = true;
            SnapsToDevicePixels = true;
        }

        public double Value
        {
            get { return _value; }
            set
            {
                double v = Clamp(value);
                if (Math.Abs(v - _value) > 1e-9)
                {
                    _value = v;
                    InvalidateVisual();
                }
            }
        }

        public void SetValueSilent(double value)
        {
            _value = Clamp(value);
            InvalidateVisual();
        }

        private double Clamp(double v)
        {
            if (double.IsNaN(v)) return Min;
            if (v < Min) v = Min;
            if (v > Max) v = Max;
            if (Step > 0) v = Math.Round((v - Min) / Step) * Step + Min;
            if (v < Min) v = Min;
            if (v > Max) v = Max;
            return v;
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            double w = ActualWidth, h = ActualHeight;
            if (w <= 0 || h <= 0) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            double pad = 10;
            double left = pad, right = w - pad;
            double cy = h / 2.0;
            double th = TrackHeight;
            double trackRadius = th / 2.0;
            double frac = Max > Min ? (Value - Min) / (Max - Min) : 0;
            double x = left + (right - left) * TelemetryService.Clamp(frac, 0, 1);
            dc.DrawRoundedRectangle(new SolidColorBrush(TrackColor), null, new Rect(left, cy - th / 2, right - left, th), trackRadius, trackRadius);
            double fillWidth = Math.Max(0, x - left);
            if (fillWidth > 0.5 && Enabled)
            {
                Pen none = null;
                LinearGradientBrush fill = new LinearGradientBrush(Color.FromArgb(255, FillColor.R, FillColor.G, FillColor.B), Color.FromArgb(255, FillColor2.R, FillColor2.G, FillColor2.B), 0);
                fill.Freeze();
                dc.DrawRoundedRectangle(fill, none, new Rect(left, cy - th / 2, fillWidth, th), trackRadius, trackRadius);
            }
            Color gl = FillColor;
            double glowR = 13;
            dc.DrawEllipse(Palette.A(gl, Enabled ? (byte)36 : (byte)12), null, new Point(x, cy), glowR, glowR);
            dc.DrawEllipse(Palette.B(Enabled ? Colors.White : Color.FromRgb(160, 164, 176)), new Pen(Palette.B(Enabled ? gl : Color.FromRgb(110, 115, 128)), 2.5), new Point(x, cy), 7, 7);
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            if (!Enabled) return;
            _dragging = true;
            CaptureMouse();
            UpdateFromX(e.GetPosition(this).X);
            e.Handled = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging && IsMouseCaptured) UpdateFromX(e.GetPosition(this).X);
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            if (!_dragging) return;
            _dragging = false;
            if (IsMouseCaptured) ReleaseMouseCapture();
            e.Handled = true;
        }

        protected override void OnLostMouseCapture(MouseEventArgs e)
        {
            base.OnLostMouseCapture(e);
            _dragging = false;
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            base.OnMouseWheel(e);
            if (!Enabled) return;
            double delta = e.Delta > 0 ? Step : -Step;
            SetAndNotify(_value + delta);
            e.Handled = true;
        }

        private void UpdateFromX(double px)
        {
            double w = ActualWidth;
            if (w <= 20) return;
            double frac = (px - 10) / (w - 20);
            SetAndNotify(Min + (Max - Min) * TelemetryService.Clamp(frac, 0, 1));
        }

        private void SetAndNotify(double v)
        {
            double clamped = Clamp(v);
            if (Math.Abs(clamped - _value) > 1e-9)
            {
                _value = clamped;
                InvalidateVisual();
                Action<double> h = ValueChanged;
                if (h != null) h(_value);
            }
        }
    }
}
