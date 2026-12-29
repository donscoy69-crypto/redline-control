using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace RedlineControl
{
    public partial class MainWindow
    {
        private static readonly Dictionary<string, Color> SectionAccentColors = new Dictionary<string, Color>
        {
            { "overview", Palette.RedColor },
            { "cooling", Palette.AmberColor },
            { "system", Palette.VioletColor },
            { "storage", Palette.BlueColor },
            { "network", Palette.TealColor },
            { "control", Palette.GreenColor }
        };

        private void ApplySectionAccent(string id)
        {
            if (_headerAccent == null) return;
            Color color;
            if (!SectionAccentColors.TryGetValue(id, out color)) color = Palette.AccentColor;
            Color second = DesktopPalette.Current != null ? DesktopPalette.Current.Secondary : Palette.VioletColor;
            _headerAccent.Background = Palette.Grad(
                Palette.Mix(color, Colors.White, 0.10),
                Palette.Mix(color, second, 0.42), 0);
        }

        private static Color SectionColor(string id)
        {
            Color color;
            if (!SectionAccentColors.TryGetValue(id, out color)) color = Palette.AccentColor;
            return color;
        }
    }
}
