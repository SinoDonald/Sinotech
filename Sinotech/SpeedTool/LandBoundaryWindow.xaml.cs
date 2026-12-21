using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using Forms = System.Windows.Forms;

namespace Sinotech.SpeedTool
{
    internal sealed class LandLineSettings
    {
        public string Name { get; }
        public int Weight { get; }
        public byte R { get; }
        public byte G { get; }
        public byte B { get; }

        public LandLineSettings(string name, int weight, byte r, byte g, byte b)
        {
            Name = name;
            Weight = weight;
            R = r;
            G = g;
            B = b;
        }
    }

    public partial class LandBoundaryWindow : Window
    {
        private readonly LandLineSettings defaults;
        private readonly Func<LandLineSettings, (bool Valid, string Hint)> validate;
        private Color color;
        internal LandLineSettings Settings => new LandLineSettings(StyleName.Text.Trim(), Weight.SelectedIndex + 1, color.R, color.G, color.B);
        private readonly Func<int, IEnumerable<string>> readLayers;
        private IEnumerable<CheckBox> Rows => Layers.Children.Cast<CheckBox>();
        internal string[] SelectedLayers => Rows.Where(c => c.IsChecked == true).Select(c => (string)c.DataContext).ToArray();
        internal bool Separate => Split.IsChecked == true;
        private bool preview;

        internal LandBoundaryWindow(string scope, string[] links, Func<int, IEnumerable<string>> readLayers,
            LandLineSettings defaults, Func<LandLineSettings, (bool Valid, string Hint)> validate)
        {
            InitializeComponent();
            this.readLayers = readLayers;
            this.defaults = defaults;
            this.validate = validate;
            Weight.ItemsSource = Enumerable.Range(1, 16);
            ResetStyle(this, null);
            StyleName.TextChanged += (source, args) => UpdateSelection();
            Weight.SelectionChanged += (source, args) => UpdateSelection();
            using var icon = typeof(LandBoundaryWindow).Assembly.GetManifestResourceStream("Sinotech.BatchExport.Sinotech.ico");
            Artwork.Source = Icon = BitmapFrame.Create(icon, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            ViewScope.ToolTip = ViewScope.Text = $"目前視圖　{scope}";
            Cad.ItemsSource = links;
            Cad.SelectedIndex = 0;
        }

        private void LoadLayers(object sender, SelectionChangedEventArgs e)
        {
            Layers.Children.Clear();
            Search.Clear();
            LayerScroll.ScrollToTop();
            try
            {
                Cursor = Cursors.Wait;
                foreach (var name in readLayers(Cad.SelectedIndex).OrderByDescending(n => n.Contains("用地")).ThenBy(n => n))
                {
                    var row = new CheckBox
                    {
                        DataContext = name, ToolTip = name, Content = new TextBlock { Text = name, TextTrimming = TextTrimming.CharacterEllipsis },
                        IsChecked = Layers.Children.Count == 0 && name.Contains("用地")
                    };
                    row.Click += (source, args) => SortLayers();
                    Layers.Children.Add(row);
                }
                SortLayers();
            }
            catch (Exception ex)
            {
                Layers.Children.Clear();
                UpdateSelection();
                MessageBox.Show(this, ex.Message, "讀取 CAD 失敗");
            }
            finally { Cursor = null; }
        }

        private void FilterLayers(object sender, TextChangedEventArgs e)
        {
            foreach (var row in Rows)
                row.Visibility = ((string)row.DataContext).IndexOf(Search.Text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0
                    ? Visibility.Visible : Visibility.Collapsed;
            UpdateSelection();
        }

        private void SelectAll(object sender, RoutedEventArgs e) => SetVisible(true);
        private void ClearAll(object sender, RoutedEventArgs e) => SetVisible(false);
        private void SetVisible(bool selected)
        {
            foreach (var row in Rows.Where(c => c.Visibility == Visibility.Visible)) row.IsChecked = selected;
            SortLayers();
        }

        private void SortLayers()
        {
            var sorted = Rows.OrderByDescending(c => c.IsChecked == true)
                .ThenBy(c => (string)c.DataContext, StringComparer.CurrentCultureIgnoreCase).ToArray();
            Layers.Children.Clear();
            foreach (var row in sorted) Layers.Children.Add(row);
            LayerScroll.ScrollToTop();
            UpdateSelection();
        }

        private void ResetStyle(object sender, RoutedEventArgs e)
        {
            StyleName.Text = defaults.Name;
            Weight.SelectedIndex = defaults.Weight - 1;
            SetColor(Color.FromRgb(defaults.R, defaults.G, defaults.B));
        }

        private sealed class ColorDialogOwner : Forms.IWin32Window
        {
            public IntPtr Handle { get; }
            internal ColorDialogOwner(IntPtr handle) => Handle = handle;
        }

        private void ChooseColor(object sender, RoutedEventArgs e)
        {
            using var picker = new Forms.ColorDialog
            {
                FullOpen = true, Color = System.Drawing.Color.FromArgb(color.R, color.G, color.B)
            };
            if (picker.ShowDialog(new ColorDialogOwner(new System.Windows.Interop.WindowInteropHelper(this).Handle)) == Forms.DialogResult.OK)
                SetColor(Color.FromRgb(picker.Color.R, picker.Color.G, picker.Color.B));
        }

        private void SetColor(Color value)
        {
            color = value;
            Swatch.Background = new SolidColorBrush(color);
            Rgb.Text = $"RGB {color.R}, {color.G}, {color.B}";
            UpdateSelection();
        }

        private (bool Valid, string Hint) CheckStyle()
        {
            var settings = Settings;
            if (settings.Name.Length == 0) return (false, "請輸入品類名稱。");
            if (settings.Name.Length > 255) return (false, "品類名稱不可超過 255 個字元。");
            if (settings.Name.Any(c => char.IsControl(c) || "{}[]|;<>?~:`\\".Contains(c)))
                return (false, "品類名稱含不允許的特殊字元，請更名。");
            if (settings.Weight < 1 || settings.Weight > 16) return (false, "請選擇 1 至 16 的線粗。");
            return validate(settings);
        }

        private void UpdateSelection()
        {
            int count = SelectedLayers.Length;
            int shown = Rows.Count(c => c.Visibility == Visibility.Visible);
            SelectionCount.Text = Layers.Children.Count == 0 ? "找不到線段，請切換 CAD。"
                : $"已選 {count} / {Layers.Children.Count} 個圖層" + (shown < Layers.Children.Count ? $"　搜尋結果 {shown} 個" : "");
            var check = CheckStyle();
            StyleHint.Text = check.Hint;
            StyleHint.Foreground = (Brush)FindResource(check.Valid ? "Muted" : "Accent");
            RunButton.IsEnabled = count > 0 && check.Valid;
        }

        internal bool RequestPreview()
        {
            preview = false;
            ShowDialog();
            return preview;
        }

        private void Run(object sender, RoutedEventArgs e)
        {
            if (!RunButton.IsEnabled) return;
            preview = true;
            Hide();
        }
    }
}
