using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Sinotech.SpeedTool
{
    public partial class LandBoundaryWindow : Window
    {
        private readonly Func<int, IEnumerable<string>> readLayers;
        private IEnumerable<CheckBox> Rows => Layers.Children.Cast<CheckBox>();
        internal string[] SelectedLayers => Rows.Where(c => c.IsChecked == true).Select(c => (string)c.DataContext).ToArray();
        internal bool Separate => Split.IsChecked == true;
        private bool preview;

        internal LandBoundaryWindow(string scope, string[] links, Func<int, IEnumerable<string>> readLayers)
        {
            InitializeComponent();
            this.readLayers = readLayers;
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
                    row.Click += (source, args) => UpdateSelection();
                    Layers.Children.Add(row);
                }
                UpdateSelection();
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
            UpdateSelection();
        }

        private void UpdateSelection()
        {
            int count = SelectedLayers.Length;
            int shown = Rows.Count(c => c.Visibility == Visibility.Visible);
            SelectionCount.Text = Layers.Children.Count == 0 ? "找不到線段，請切換 CAD。"
                : $"已選 {count} / {Layers.Children.Count} 個圖層" + (shown < Layers.Children.Count ? $"　搜尋結果 {shown} 個" : "");
            RunButton.IsEnabled = count > 0;
        }

        internal bool RequestPreview()
        {
            preview = false;
            ShowDialog();
            return preview;
        }

        private void Run(object sender, RoutedEventArgs e)
        {
            preview = true;
            Hide();
        }
    }
}
