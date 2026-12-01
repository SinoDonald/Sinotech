using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Sinotech_2025.SpeedTool
{
    public partial class AutoJoinWindow : Window
    {
        private readonly RadioButton[] hosts;
        private readonly CheckBox[] targets;

        internal AutoJoinWindow(string viewName)
        {
            InitializeComponent();
            hosts = new[] { HostColumns, HostFraming, HostWalls, HostFloors };
            targets = new[] { TargetColumns, TargetFraming, TargetWalls, TargetFloors };
            string scope = $"目前視圖　{viewName}";
            ViewScope.Text = scope;
            ViewScope.ToolTip = scope;

            var assembly = typeof(AutoJoinWindow).Assembly;
            using (var icon = assembly.GetManifestResourceStream("Sinotech.BatchExport.Sinotech.ico"))
                Icon = BitmapFrame.Create(icon, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            JoinArtwork.Source = Icon;
            ModeChanged(this, new RoutedEventArgs());
            UpdateSelection();
        }

        private static readonly string[] Categories = { "柱", "樑", "牆", "板" };
        internal string HostCategory => Categories[Array.FindIndex(hosts, row => row.IsChecked == true)];
        internal System.Collections.Generic.List<string> TargetCategories => Categories
            .Where((name, index) => targets[index].IsChecked == true).ToList();
        internal bool Unjoin => UnjoinMode.IsChecked == true;

        private void ModeChanged(object sender, RoutedEventArgs e)
        {
            if (RunButton == null)
                return;

            RunButton.Content = Unjoin ? "解除接合" : "開始接合";
            RunButton.Background = Unjoin ? System.Windows.Media.Brushes.Firebrick
                : (System.Windows.Media.Brush)FindResource("Accent");
            ModeHint.Text = Unjoin ? "解除目前視圖內所選品類的既有接合。" : "依目前視圖與所選品類建立幾何接合。";
        }

        private void SelectAll(object sender, RoutedEventArgs e) => SetAllTargets(true);
        private void ClearAll(object sender, RoutedEventArgs e) => SetAllTargets(false);
        private void TargetChanged(object sender, RoutedEventArgs e) => UpdateSelection();

        private void SetAllTargets(bool selected)
        {
            foreach (var row in targets)
                row.IsChecked = selected;
            UpdateSelection();
        }

        private void UpdateSelection()
        {
            int count = targets.Count(row => row.IsChecked == true);
            SelectionCount.Text = count == 0 ? "請至少選擇一個品類" : $"已選 {count} 個品類";
            RunButton.IsEnabled = count > 0;
        }

        private void Run(object sender, RoutedEventArgs e) => DialogResult = true;
    }
}
