using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace RedlineControl
{
    public partial class MainWindow
    {
        private Border CreateIconTile(string icon, Color color, double size = 40, double iconSize = 20)
        {
            Border tile = new Border();
            tile.Width = size;
            tile.Height = size;
            tile.CornerRadius = new CornerRadius(11);
            tile.Background = Palette.A(color, 28);
            tile.BorderBrush = Palette.A(color, 66);
            tile.BorderThickness = new Thickness(1);
            tile.VerticalAlignment = VerticalAlignment.Center;
            Grid g = new Grid();
            g.Children.Add(Ui.Icon(icon, iconSize, color));
            tile.Child = g;
            return tile;
        }

        private Grid CreateCardHeader(string icon, Color color, string title, string subtitleText, out TextBlock subtitle, UIElement rightElement = null)
        {
            Grid header = new Grid();
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Border tile = CreateIconTile(icon, color);
            Grid.SetColumn(tile, 0);
            header.Children.Add(tile);
            StackPanel titles = new StackPanel();
            titles.Margin = new Thickness(12, 0, 0, 0);
            titles.VerticalAlignment = VerticalAlignment.Center;
            TextBlock titleTb = Ui.Txt(title, 16.5, FontWeights.SemiBold, Palette.Text);
            titleTb.LineHeight = 20;
            titles.Children.Add(titleTb);
            subtitle = Ui.Txt(subtitleText ?? "", 11.2, FontWeights.Normal, Palette.Muted);
            subtitle.Margin = new Thickness(0, 3, 0, 0);
            subtitle.LineHeight = 14;
            titles.Children.Add(subtitle);
            Grid.SetColumn(titles, 1);
            header.Children.Add(titles);
            if (rightElement != null)
            {
                if (rightElement is FrameworkElement) ((FrameworkElement)rightElement).VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(rightElement, 2);
                header.Children.Add(rightElement);
            }
            return header;
        }

        private StackPanel CreateMiniStat(string label, out TextBlock value, double valueSize = 17.5, Brush valueBrush = null, double labelSize = 9.8)
        {
            StackPanel sp = new StackPanel();
            TextBlock l = Ui.Txt(label.ToUpper(Palette.Ru), labelSize, FontWeights.SemiBold, Palette.Muted);
            sp.Children.Add(l);
            value = Ui.Number("—", valueSize, valueBrush ?? Palette.Text);
            value.Margin = new Thickness(0, 3, 0, 0);
            value.LineHeight = valueSize * 1.07;
            sp.Children.Add(value);
            return sp;
        }

        private StackPanel CreateLegend(Color color, string label, out TextBlock valueText, double valueSize = 12.5)
        {
            StackPanel sp = new StackPanel();
            sp.Orientation = Orientation.Horizontal;
            sp.VerticalAlignment = VerticalAlignment.Center;
            Border dot = Ui.Dot(color, 7);
            dot.Margin = new Thickness(0, 0, 6, 0);
            sp.Children.Add(dot);
            TextBlock lab = Ui.Txt(label, 11.2, FontWeights.Normal, Palette.Muted);
            lab.VerticalAlignment = VerticalAlignment.Center;
            sp.Children.Add(lab);
            valueText = Ui.Txt("—", valueSize, FontWeights.SemiBold, Palette.Text, "Bahnschrift");
            valueText.Margin = new Thickness(6, 0, 0, 0);
            valueText.VerticalAlignment = VerticalAlignment.Center;
            sp.Children.Add(valueText);
            return sp;
        }

        private RButton CreateVerticalAction(string label, string icon, Color color, EventHandler onClick, double height = 56, double fontSize = 10.5, string tooltip = null)
        {
            RButton b = new RButton();
            b.Height = height;
            b.CornerRadius = new CornerRadius(12);
            b.Padding = new Thickness(4, 0, 4, 0);
            b.SetPalette(Palette.A(255, 255, 255, 12), Palette.A(color, 30), Palette.A(color, 52),
                Palette.A(255, 255, 255, 24), Palette.A(color, 92), Palette.A(color, 130));
            StackPanel sp = new StackPanel();
            sp.Orientation = Orientation.Vertical;
            sp.HorizontalAlignment = HorizontalAlignment.Center;
            sp.VerticalAlignment = VerticalAlignment.Center;
            sp.Children.Add(Ui.Icon(icon, 18, Palette.Mix(color, Colors.White, 0.15)));
            TextBlock tb = Ui.Txt(label, fontSize, FontWeights.SemiBold, Palette.Muted);
            tb.HorizontalAlignment = HorizontalAlignment.Center;
            tb.Margin = new Thickness(0, 4, 0, 0);
            tb.TextTrimming = TextTrimming.None;
            sp.Children.Add(tb);
            b.Child = sp;
            if (onClick != null) b.Click += onClick;
            if (tooltip != null) ToolTipService.SetToolTip(b, tooltip);
            return b;
        }
    }
}
