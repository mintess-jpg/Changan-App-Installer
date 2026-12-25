using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ChanganApp
{
    /// <summary>
    /// Hand drawn country flags (Windows does not render emoji flag glyphs).
    /// </summary>
    public static class FlagIcons
    {
        private const double W = 24;
        private const double H = 16;

        public static FrameworkElement Create(string lang)
        {
            var canvas = new Canvas
            {
                Width = W,
                Height = H,
                Clip = new RectangleGeometry(new Rect(0, 0, W, H), 3, 3)
            };

            if (lang == "az") BuildAzerbaijan(canvas);
            else if (lang == "ru") BuildRussia(canvas);
            else BuildUnitedKingdom(canvas);

            return new Border
            {
                Child = canvas,
                BorderBrush = new SolidColorBrush(Color.FromRgb(0x33, 0x3A, 0x55)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(3),
                Margin = new Thickness(0, 0, 9, 0),
                VerticalAlignment = VerticalAlignment.Center,
                SnapsToDevicePixels = true,
                UseLayoutRounding = true
            };
        }

        private static void BuildAzerbaijan(Canvas c)
        {
            double third = H / 3.0;
            c.Children.Add(Band("#00B5E2", 0, third));
            c.Children.Add(Band("#EF3340", third, third));
            c.Children.Add(Band("#509E2F", third * 2, H - third * 2));

            var crescent = new Ellipse
            {
                Width = 7.5,
                Height = 7.5,
                Fill = Brushes.White
            };
            Canvas.SetLeft(crescent, 4.6);
            Canvas.SetTop(crescent, H / 2 - 3.75);
            c.Children.Add(crescent);

            var cut = new Ellipse
            {
                Width = 6.4,
                Height = 6.4,
                Fill = new SolidColorBrush(Color.FromRgb(0xEF, 0x33, 0x40))
            };
            Canvas.SetLeft(cut, 6.6);
            Canvas.SetTop(cut, H / 2 - 3.2);
            c.Children.Add(cut);

            c.Children.Add(Star(12.4, H / 2, 2.0, 2.8));
        }

        private static void BuildRussia(Canvas c)
        {
            double third = H / 3.0;
            c.Children.Add(Band("#FFFFFF", 0, third));
            c.Children.Add(Band("#0039A6", third, third));
            c.Children.Add(Band("#D52B1E", third * 2, H - third * 2));
        }

        private static void BuildUnitedKingdom(Canvas c)
        {
            c.Children.Add(Band("#012169", 0, H));

            AddLine(c, 0, 0, W, H, "#FFFFFF", 3.4);
            AddLine(c, W, 0, 0, H, "#FFFFFF", 3.4);
            AddLine(c, 0, 0, W, H, "#C8102E", 1.6);
            AddLine(c, W, 0, 0, H, "#C8102E", 1.6);

            var vBar = new Rectangle { Width = 5.2, Height = H, Fill = Brushes.White };
            Canvas.SetLeft(vBar, W / 2 - 2.6);
            c.Children.Add(vBar);
            var hBar = new Rectangle { Width = W, Height = 5.2, Fill = Brushes.White };
            Canvas.SetTop(hBar, H / 2 - 2.6);
            c.Children.Add(hBar);

            var vRed = new Rectangle { Width = 3.0, Height = H, Fill = new SolidColorBrush(Color.FromRgb(0xC8, 0x10, 0x2E)) };
            Canvas.SetLeft(vRed, W / 2 - 1.5);
            c.Children.Add(vRed);
            var hRed = new Rectangle { Width = W, Height = 3.0, Fill = new SolidColorBrush(Color.FromRgb(0xC8, 0x10, 0x2E)) };
            Canvas.SetTop(hRed, H / 2 - 1.5);
            c.Children.Add(hRed);
        }

        private static Rectangle Band(string hex, double top, double height)
        {
            var r = new Rectangle { Width = W, Height = height, Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)) };
            Canvas.SetTop(r, top);
            return r;
        }

        private static void AddLine(Canvas c, double x1, double y1, double x2, double y2, string hex, double thickness)
        {
            c.Children.Add(new Line
            {
                X1 = x1,
                Y1 = y1,
                X2 = x2,
                Y2 = y2,
                Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)),
                StrokeThickness = thickness
            });
        }

        private static Polygon Star(double cx, double cy, double inner, double outer)
        {
            var points = new PointCollection();
            for (int i = 0; i < 16; i++)
            {
                double r = (i % 2 == 0) ? outer : inner;
                double a = -Math.PI / 2 + i * Math.PI / 8;
                points.Add(new Point(cx + r * Math.Cos(a), cy + r * Math.Sin(a)));
            }
            return new Polygon { Points = points, Fill = Brushes.White };
        }
    }
}
