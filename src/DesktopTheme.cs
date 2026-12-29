using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using Microsoft.Win32;
using WpfColor = System.Windows.Media.Color;
using WpfBitmap = System.Windows.Media.Imaging.BitmapImage;

namespace RedlineControl
{
    /// <summary>
    /// Builds a small desktop-derived palette from the current wallpaper (or the
    /// Windows accent color) and keeps the ambient background in sync with the
    /// desktop without reading personal files beyond the wallpaper itself.
    /// </summary>
    public sealed class DesktopPalette
    {
        public static volatile DesktopPalette Current;

        public WpfColor Primary;
        public WpfColor Secondary;
        public WpfColor Tertiary;
        public WpfColor DarkBase;
        public string WallpaperPath = "";
        public bool HasWallpaper;
        public bool ShowWallpaper = true;
        public WpfBitmap WallpaperImage;

        private DesktopPalette() { }

        public static DesktopPalette Load()
        {
            DesktopPalette p = new DesktopPalette();
            try
            {
                string wall = FindWallpaper();
                p.WallpaperPath = wall ?? "";
                p.HasWallpaper = !string.IsNullOrEmpty(p.WallpaperPath) && File.Exists(p.WallpaperPath);
                if (p.HasWallpaper)
                {
                    ExtractWallpaperColors(p);
                    try
                    {
                        WpfBitmap bmp = new WpfBitmap();
                        bmp.BeginInit();
                        bmp.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                        bmp.UriSource = new Uri(p.WallpaperPath, UriKind.Absolute);
                        bmp.EndInit();
                        bmp.Freeze();
                        p.WallpaperImage = bmp;
                    }
                    catch { p.WallpaperImage = null; }
                }
            }
            catch { }

            if (!p.HasWallpaper || (p.Primary == default(WpfColor)))
            {
                p.Primary = FromWindowsAccent();
                p.Secondary = Mix(p.Primary, WpfColor.FromRgb(124, 86, 255), 0.45);
                p.Tertiary = Mix(p.Primary, WpfColor.FromRgb(42, 211, 192), 0.5);
            }
            if (p.Primary == default(WpfColor))
            {
                p.Primary = WpfColor.FromRgb(255, 52, 72);
                p.Secondary = WpfColor.FromRgb(124, 86, 255);
                p.Tertiary = WpfColor.FromRgb(42, 211, 192);
            }
            p.DarkBase = Blend(WpfColor.FromRgb(7, 8, 11), p.Primary, 0.14);
            p.ShowWallpaper = true;
            Current = p;
            return p;
        }

        public static void Refresh()
        {
            DesktopPalette p = Load();
            Current = p;
        }

        private static string FindWallpaper()
        {
            try
            {
                string transcoded = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    @"Microsoft\Windows\Themes\TranscodedWallpaper");
                if (File.Exists(transcoded)) return transcoded;
            }
            catch { }
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop"))
                {
                    if (k != null)
                    {
                        object v = k.GetValue("Wallpaper");
                        if (v != null)
                        {
                            string s = v.ToString();
                            if (!string.IsNullOrEmpty(s) && File.Exists(s)) return s;
                        }
                    }
                }
            }
            catch { }
            return "";
        }

        private static void ExtractWallpaperColors(DesktopPalette p)
        {
            using (Bitmap src = new Bitmap(p.WallpaperPath))
            using (Bitmap small = new Bitmap(src, 64, Math.Max(1, 64 * src.Height / Math.Max(1, src.Width))))
            {
                List<Bucket> buckets = new List<Bucket>();
                for (int i = 0; i < 24; i++) buckets.Add(new Bucket());
                for (int y = 0; y < small.Height; y++)
                {
                    for (int x = 0; x < small.Width; x++)
                    {
                        Color c = small.GetPixel(x, y);
                        float sat = c.GetSaturation();
                        float bri = c.GetBrightness();
                        if (sat < 0.16f || bri < 0.12f || bri > 0.94f) continue;
                        int bin = (int)(c.GetHue() / 360f * 24f) % 24;
                        double w = 0.5 + sat * 1.4 + (bri > 0.28 && bri < 0.82 ? 0.6 : 0.0);
                        buckets[bin].R += c.R * w;
                        buckets[bin].G += c.G * w;
                        buckets[bin].B += c.B * w;
                        buckets[bin].W += w;
                    }
                }
                List<Bucket> top = buckets.Where(b => b.W > 0.1).OrderByDescending(b => b.W).ToList();
                if (top.Count == 0)
                {
                    p.Primary = WpfColor.FromRgb(255, 52, 72);
                    p.Secondary = WpfColor.FromRgb(124, 86, 255);
                    p.Tertiary = WpfColor.FromRgb(42, 211, 192);
                    return;
                }
                WpfColor first = top[0].Average();
                p.Primary = EnsureSaturated(first);
                p.Secondary = PickDistinct(top, p.Primary, 0);
                p.Tertiary = PickDistinct(top, p.Primary, p.Secondary == p.Primary ? 0 : 1);
                if (p.Secondary == p.Primary) p.Secondary = Mix(p.Primary, WpfColor.FromRgb(124, 86, 255), 0.5);
                if (p.Tertiary == p.Primary || p.Tertiary == p.Secondary) p.Tertiary = Mix(p.Primary, WpfColor.FromRgb(42, 211, 192), 0.55);
            }
        }

        private static WpfColor PickDistinct(List<Bucket> top, WpfColor primary, int skip)
        {
            int skipped = 0;
            foreach (Bucket b in top)
            {
                WpfColor c = b.Average();
                if (HueDistance(c, primary) < 42.0) continue;
                if (skip > 0 && skipped < skip) { skipped++; continue; }
                return EnsureSaturated(c);
            }
            return primary;
        }

        private static double HueDistance(WpfColor a, WpfColor b)
        {
            double ha = Hue(a), hb = Hue(b);
            double d = Math.Abs(ha - hb);
            if (d > 180.0) d = 360.0 - d;
            return d;
        }

        private static double Hue(WpfColor c)
        {
            double r = c.R / 255.0, g = c.G / 255.0, b = c.B / 255.0;
            double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b));
            if (max - min < 1e-6) return 0;
            double h = 0;
            if (max == r) h = (g - b) / (max - min);
            else if (max == g) h = 2.0 + (b - r) / (max - min);
            else h = 4.0 + (r - g) / (max - min);
            h *= 60.0;
            if (h < 0) h += 360.0;
            return h;
        }

        private static WpfColor EnsureSaturated(WpfColor c)
        {
            float max = Math.Max(c.R, Math.Max(c.G, c.B));
            float min = Math.Min(c.R, Math.Min(c.G, c.B));
            if (max - min < 26) return Mix(c, WpfColor.FromRgb(255, 52, 72), 0.25);
            return c;
        }

        private static WpfColor FromWindowsAccent()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\DWM"))
                {
                    if (k != null)
                    {
                        object v = k.GetValue("AccentColor");
                        if (v != null)
                        {
                            int argb;
                            if (int.TryParse(v.ToString(), out argb))
                            {
                                byte a = (byte)((argb >> 24) & 0xff);
                                byte r = (byte)((argb >> 16) & 0xff);
                                byte g = (byte)((argb >> 8) & 0xff);
                                byte b = (byte)(argb & 0xff);
                                if (a > 0) return WpfColor.FromRgb(r, g, b);
                            }
                        }
                    }
                }
            }
            catch { }
            return WpfColor.FromRgb(255, 52, 72);
        }

        public static WpfColor Mix(WpfColor a, WpfColor b, double t)
        {
            t = TelemetryService.Clamp(t, 0, 1);
            return WpfColor.FromRgb(
                (byte)(a.R + (b.R - a.R) * t),
                (byte)(a.G + (b.G - a.G) * t),
                (byte)(a.B + (b.B - a.B) * t));
        }

        public static WpfColor Blend(WpfColor a, WpfColor b, double t)
        {
            t = TelemetryService.Clamp(t, 0, 1);
            return WpfColor.FromRgb(
                (byte)(a.R + (b.R - a.R) * t),
                (byte)(a.G + (b.G - a.G) * t),
                (byte)(a.B + (b.B - a.B) * t));
        }

        public static WpfColor Lighten(WpfColor c, double t)
        {
            return Blend(c, WpfColor.FromRgb(255, 255, 255), t);
        }

        public static WpfColor Darken(WpfColor c, double t)
        {
            return Blend(c, WpfColor.FromRgb(0, 0, 0), t);
        }

        private sealed class Bucket
        {
            public double R, G, B, W;
            public WpfColor Average()
            {
                if (W <= 0) return WpfColor.FromRgb(255, 52, 72);
                return WpfColor.FromRgb(
                    (byte)Math.Min(255, R / W),
                    (byte)Math.Min(255, G / W),
                    (byte)Math.Min(255, B / W));
            }
        }
    }
}
