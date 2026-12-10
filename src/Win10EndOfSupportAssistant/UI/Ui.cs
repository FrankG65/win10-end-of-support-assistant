using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using Win10EndOfSupportAssistant.Core;

namespace Win10EndOfSupportAssistant.UI
{
    /// <summary>Kleine Bausteine für eine einheitliche Oberfläche.</summary>
    public static class Ui
    {
        public static Brush B(string hex) { var b = (SolidColorBrush)new BrushConverter().ConvertFromString(hex); b.Freeze(); return b; }
        public static readonly Brush Bg = B("#F3F5F8"), CardBg = Brushes.White, Line = B("#DDE3EA"), Ink = B("#1B2430"), Muted = B("#5B6675"),
            Accent = B("#1F6FEB"), Side = B("#14213D"), SideSel = B("#24365F"), Ok = B("#1A7F37"), Info = B("#1F6FEB"), Warn = B("#B26A00"), Bad = B("#C62828"),
            OkBg = B("#E6F4EA"), InfoBg = B("#E8F0FE"), WarnBg = B("#FFF4DB"), BadBg = B("#FDE8E8");

        public static Brush Fg(Level l) { return l == Level.Ok ? Ok : l == Level.Info ? Info : l == Level.Warn ? Warn : Bad; }
        public static Brush Back(Level l) { return l == Level.Ok ? OkBg : l == Level.Info ? InfoBg : l == Level.Warn ? WarnBg : BadBg; }
        public static string Symbol(Level l) { return l == Level.Ok ? "✓" : l == Level.Info ? "i" : "!"; }

        public static TextBlock Txt(string text, double size = 14, bool bold = false, Brush color = null, double top = 0, double bottom = 0)
        {
            return new TextBlock { Text = text, FontSize = size, FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal, Foreground = color ?? Ink,
                TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, top, 0, bottom), LineHeight = size * 1.45 };
        }
        public static TextBlock H1(string text) { return Txt(text, 26, true, null, 0, 4); }
        public static TextBlock H2(string text) { return Txt(text, 18, true, null, 22, 8); }
        public static TextBlock Lead(string text) { return Txt(text, 15, false, Muted, 0, 14); }

        public static Border Card(UIElement child, double pad = 18, Brush bg = null, Brush border = null)
        {
            return new Border { Child = child, Background = bg ?? CardBg, BorderBrush = border ?? Line, BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10), Padding = new Thickness(pad), Margin = new Thickness(0, 0, 0, 10) };
        }

        public static Border Pill(string text, Brush fg, Brush bg)
        {
            return new Border { Background = bg, CornerRadius = new CornerRadius(10), Padding = new Thickness(9, 2, 9, 3), VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Left, Child = new TextBlock { Text = text, Foreground = fg, FontSize = 12, FontWeight = FontWeights.SemiBold } };
        }

        public static Border Dot(Level l, double size = 30)
        {
            return new Border { Width = size, Height = size, CornerRadius = new CornerRadius(size / 2), Background = Fg(l), VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 2, 14, 0), Child = new TextBlock { Text = Symbol(l), Foreground = Brushes.White, FontWeight = FontWeights.Bold, FontSize = size * 0.55,
                    HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center } };
        }

        static ControlTemplate _btn;
        static ControlTemplate BtnTemplate()
        {
            if (_btn != null) return _btn;
            const string x = "<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'>" +
                "<Border x:Name='b' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' CornerRadius='6' Padding='{TemplateBinding Padding}'>" +
                "<ContentPresenter HorizontalAlignment='{TemplateBinding HorizontalContentAlignment}' VerticalAlignment='Center'/></Border>" +
                "<ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='b' Property='Opacity' Value='0.85'/></Trigger>" +
                "<Trigger Property='IsEnabled' Value='False'><Setter TargetName='b' Property='Opacity' Value='0.45'/></Trigger></ControlTemplate.Triggers></ControlTemplate>";
            return _btn = (ControlTemplate)XamlReader.Parse(x);
        }

        public static Button Btn(string text, bool primary, Action click)
        {
            var b = new Button { Content = text, Template = BtnTemplate(), Padding = new Thickness(16, 8, 16, 8), FontSize = 14, Cursor = System.Windows.Input.Cursors.Hand,
                Background = primary ? Accent : Brushes.White, Foreground = primary ? Brushes.White : Ink, BorderBrush = primary ? Accent : Line,
                BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 8, 0), HorizontalAlignment = HorizontalAlignment.Left, FontWeight = FontWeights.SemiBold };
            b.Click += (s, e) => click();
            return b;
        }

        public static TextBlock Link(string text, string target, double top = 0)
        {
            var h = new Hyperlink(new Run(text)) { Foreground = Accent };
            h.Click += (s, e) => Open(target);
            return new TextBlock(h) { FontSize = 14, Margin = new Thickness(0, top, 0, 0), TextWrapping = TextWrapping.Wrap, ToolTip = target };
        }

        public static StackPanel Row(params UIElement[] items)
        {
            var p = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 10, 0, 0) };
            foreach (var i in items) p.Children.Add(i);
            return p;
        }

        public static StackPanel Col(params UIElement[] items)
        {
            var p = new StackPanel();
            foreach (var i in items) if (i != null) p.Children.Add(i);
            return p;
        }

        /// <summary>Öffnet eine Einstellungsseite, ein Programm oder eine Webseite.</summary>
        public static void Open(string target)
        {
            try { Process.Start(new ProcessStartInfo(target) { UseShellExecute = true }); }
            catch (Exception ex) { MessageBox.Show(ex.Message, Program.AppName); }
        }

        /// <summary>Zeile mit farbigem Punkt, Titel, Text und optionaler Schaltfläche.</summary>
        public static Border FindingCard(Finding f)
        {
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.Children.Add(Dot(f.Level));
            var c = Col(Txt(f.Title, 15, true), Txt(f.Text, 14, false, Muted, 3));
            if (f.ActionTarget != null) c.Children.Add(Row(Btn(f.ActionLabel, false, () => Open(f.ActionTarget))));
            Grid.SetColumn(c, 1); g.Children.Add(c);
            return Card(g, 16);
        }
    }
}
