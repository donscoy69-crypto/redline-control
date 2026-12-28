using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace RedlineControl
{
    public class StatePill : Border
    {
        private Border _dot;
        private TextBlock _text;

        public StatePill(double fontSize = 11.5)
        {
            CornerRadius = new CornerRadius(20);
            BorderThickness = new Thickness(1);
            Padding = new Thickness(10, 4, 11, 5);
            HorizontalAlignment = HorizontalAlignment.Left;
            VerticalAlignment = VerticalAlignment.Center;
            StackPanel sp = new StackPanel();
            sp.Orientation = Orientation.Horizontal;
            sp.VerticalAlignment = VerticalAlignment.Center;
            _dot = new Border();
            _dot.Width = 7;
            _dot.Height = 7;
            _dot.CornerRadius = new CornerRadius(4);
            _dot.Margin = new Thickness(0, 0, 7, 0);
            _dot.VerticalAlignment = VerticalAlignment.Center;
            _text = Ui.Txt("", fontSize, FontWeights.SemiBold, Palette.Text);
            _text.TextTrimming = TextTrimming.None;
            _text.VerticalAlignment = VerticalAlignment.Center;
            sp.Children.Add(_dot);
            sp.Children.Add(_text);
            Child = sp;
            Set("—", Palette.DimColor);
        }

        public string Text { get { return _text.Text; } }

        public void Set(string text, Color color)
        {
            _text.Text = text ?? "";
            _text.Foreground = Palette.B(color);
            _dot.Background = Palette.B(color);
            Background = Palette.A(color, 26);
            BorderBrush = Palette.A(color, 76);
        }
    }

    public static class ButtonState
    {
        public static void SetIconButton(RButton b, string icon, bool active, double iconSize = 18)
        {
            if (active)
                b.SetPalette(Palette.A(Palette.AccentColor, 44), Palette.A(Palette.AccentColor, 78), Palette.A(Palette.AccentColor, 96), Palette.A(Palette.AccentColor, 120), Palette.A(Palette.AccentColor, 200), Palette.A(Palette.AccentColor, 220));
            else
                b.SetPalette(Brushes.Transparent, Palette.A(255, 255, 255, 18), Palette.A(255, 255, 255, 32), Brushes.Transparent, Palette.A(255, 255, 255, 30), Palette.A(255, 255, 255, 50));
            Grid g = new Grid();
            g.Children.Add(Ui.Icon(icon, iconSize, active ? Palette.AccentHotColor : Palette.MutedColor));
            b.Child = g;
        }
    }
}
