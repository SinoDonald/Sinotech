using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Point = System.Windows.Point;
using Forms = System.Windows.Forms;
using Batch = Sinotech.SpeedTool.LandPattern.Batch;

namespace Sinotech.SpeedTool
{
    [Transaction(TransactionMode.Manual)]
    public class LandBoundary : IExternalCommand
    {
        const string Title = "用地畫線";
        const string DefaultStyle = "用地_十字線";
        const GraphicsStyleType Projection = GraphicsStyleType.Projection;
        private sealed class Owner : Forms.IWin32Window
        {
            public IntPtr Handle { get; }
            internal Owner(IntPtr handle) => Handle = handle;
        }

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                var doc = commandData.Application.ActiveUIDocument.Document;
                if (doc.IsFamilyDocument || !(doc.ActiveView is ViewPlan view) || view.GenLevel == null || view.Scale <= 0)
                {
                    TaskDialog.Show(Title, "請在專案的平面視圖執行。");
                    return Result.Cancelled;
                }
                var links = new FilteredElementCollector(doc, view.Id).OfClass(typeof(ImportInstance))
                    .Cast<ImportInstance>().Where(x => x.IsLinked).OrderBy(x => doc.GetElement(x.GetTypeId()).Name).ToArray();
                if (links.Length == 0)
                {
                    TaskDialog.Show(Title, "目前視圖找不到連結的 CAD，請確認連結及可見性。");
                    return Result.Cancelled;
                }
                var owner = new Owner(commandData.Application.MainWindowHandle);
                var existing = doc.Settings.Categories.get_Item(BuiltInCategory.OST_Lines).SubCategories
                    .Cast<Category>().ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);
                var defaults = DefaultSettings(existing);
                Dictionary<string, List<IList<Point>>> data = null;
                var dialog = new LandBoundaryWindow($"{view.Name}　比例 1:{view.Scale}",
                    links.Select(link => $"{doc.GetElement(link.GetTypeId()).Name}   [ID {link.Id.Value}]").ToArray(),
                    index => (data = Read(view, links[index])).Keys, defaults, settings => Validate(existing, settings));
                new System.Windows.Interop.WindowInteropHelper(dialog).Owner = owner.Handle;
                List<Batch> batches;
                LandLineSettings settings;
                try
                {
                    while (true)
                    {
                        if (!dialog.RequestPreview()) return Result.Cancelled;
                        settings = dialog.Settings;
                        var layers = dialog.SelectedLayers;
                        batches = LandPattern.Plan(data, layers, dialog.Separate, view.Scale,
                            doc.Application.ShortCurveTolerance * 1.05);
                        if (batches.Count == 0)
                        {
                            TaskDialog.Show(Title, "所選圖層沒有可繪製的線段。");
                            continue;
                        }
                        var summary = $"已選 {layers.Length} 個圖層　" + (dialog.Separate ? "依連續路徑分組" : "全部合為一組");
                        summary += $"\n{(existing.ContainsKey(settings.Name) ? "沿用既有" : "建立新")}品類「{settings.Name}」" +
                            $"\n線粗 {settings.Weight}　RGB {settings.R}, {settings.G}, {settings.B}";
                        summary += $"\n\n共 {batches.Sum(b => b.Lines.Count):N0} 條詳圖線，{batches.Count} 個詳圖群組。\n要在目前視圖繪製嗎？";
                        if (Forms.MessageBox.Show(owner, summary, "用地畫線｜預覽", Forms.MessageBoxButtons.YesNo,
                            Forms.MessageBoxIcon.Question) == Forms.DialogResult.Yes) break;
                    }
                }
                finally { dialog.Close(); }
                using var tx = new Transaction(doc, Title);
                tx.Start();
                Write(view, batches, SolidStyle(doc, existing, settings));
                if (tx.Commit() != TransactionStatus.Committed) return Result.Failed;
                TaskDialog.Show(Title, $"已在「{view.Name}」建立 {batches.Sum(b => b.Lines.Count):N0} 條詳圖線，共 {batches.Count} 個詳圖群組。");
                return Result.Succeeded;
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException) { return Result.Cancelled; }
            catch (Exception ex)
            {
                message = "用地畫線失敗。\n" + ex.Message;
                return Result.Failed;
            }
        }

        internal static Dictionary<string, List<IList<Point>>> Read(ViewPlan view, ImportInstance link)
        {
            var layers = new Dictionary<string, List<IList<Point>>>();
            var names = new Dictionary<ElementId, string>();
            void Visit(GeometryElement geometry)
            {
                if (geometry == null) return;
                foreach (var obj in geometry)
                {
                    if (obj is GeometryInstance instance)
                    {
                        Visit(instance.GetInstanceGeometry());
                        continue;
                    }
                    if (!(obj is PolyLine) && !(obj is Curve)) continue;
                    if (!names.TryGetValue(obj.GraphicsStyleId, out var name))
                        names[obj.GraphicsStyleId] = name = (view.Document.GetElement(obj.GraphicsStyleId) as GraphicsStyle)?.GraphicsStyleCategory?.Name;
                    if (string.IsNullOrEmpty(name)) continue;
                    var points = obj is PolyLine poly ? poly.GetCoordinates() : ((Curve)obj).Tessellate();
                    if (!layers.TryGetValue(name, out var paths)) layers[name] = paths = new List<IList<Point>>();
                    paths.Add(points.Select(p => new Point(p.X, p.Y)).ToArray());
                }
            }
            using var options = new Options { View = view };
            Visit(link.get_Geometry(options));
            return layers;
        }

        static LandLineSettings DefaultSettings(Dictionary<string, Category> existing)
        {
            existing.TryGetValue("用地", out var source);
            string name = DefaultStyle;
            for (int i = 1; existing.TryGetValue(name, out var found); i++)
            {
                if (found.GetLinePatternId(Projection) == LinePatternElement.GetSolidPatternId())
                {
                    source = found;
                    break;
                }
                name = DefaultStyle + "_實線" + i;
            }
            var color = source?.LineColor ?? new Color(255, 128, 64);
            return new LandLineSettings(name, source?.GetLineWeight(Projection) ?? 3, color.Red, color.Green, color.Blue);
        }

        static (bool Valid, string Hint) Validate(Dictionary<string, Category> existing, LandLineSettings settings)
        {
            if (!existing.TryGetValue(settings.Name, out var found))
                return NamingUtils.IsValidName(settings.Name)
                    ? (true, "確認繪製時會建立新的實線品類。")
                    : (false, "品類名稱含 Revit 不允許的字元，請更名。");
            if (found.Id.Value < 0 || found.GetLinePatternId(Projection) != LinePatternElement.GetSolidPatternId())
                return (false, "品類已存在且為系統品類或非實線，請使用其他名稱。");
            var color = found.LineColor;
            if (found.GetLineWeight(Projection) != settings.Weight || color.Red != settings.R ||
                color.Green != settings.G || color.Blue != settings.B)
                return (false, "同名品類的線粗或顏色不同，請更名後建立，以免影響既有線條。");
            return (true, "同名實線品類已存在，將沿用相同設定。");
        }

        static Category SolidStyle(Document doc, Dictionary<string, Category> existing, LandLineSettings settings)
        {
            if (existing.TryGetValue(settings.Name, out var found)) return found;
            var categories = doc.Settings.Categories;
            var lines = categories.get_Item(BuiltInCategory.OST_Lines);
            var style = categories.NewSubcategory(lines, settings.Name);
            style.LineColor = new Color(settings.R, settings.G, settings.B);
            style.SetLineWeight(settings.Weight, Projection);
            style.SetLinePatternId(LinePatternElement.GetSolidPatternId(), Projection);
            return style;
        }

        internal static void Write(ViewPlan view, List<Batch> batches, Category category)
        {
            var doc = view.Document;
            var style = category.GetGraphicsStyle(Projection);
            var names = new HashSet<string>(new FilteredElementCollector(doc).OfClass(typeof(GroupType)).Select(g => g.Name),
                StringComparer.OrdinalIgnoreCase);
            var stamp = DateTime.Now.ToString("MMddHHmm");
            double z = view.GenLevel.Elevation;
            XYZ Project(Point p) => new XYZ(p.X, p.Y, z);
            var pending = new List<(string Layer, List<ElementId> Ids)>();
            foreach (var batch in batches)
            {
                var ids = new List<ElementId>();
                foreach (var (a, b) in batch.Lines)
                {
                    using var line = Line.CreateBound(Project(a), Project(b));
                    var curve = doc.Create.NewDetailCurve(view, line);
                    curve.LineStyle = style;
                    ids.Add(curve.Id);
                }
                pending.Add((batch.Layer, ids));
            }
            // Finish updating curve styles before Revit locks members into groups.
            doc.Regenerate();
            foreach (var batch in pending)
            {
                var group = doc.Create.NewGroup(batch.Ids);
                string layer = Regex.Replace(batch.Layer, @"[{}\[\]|;<>?~:`\\/*""]", "_");
                if (layer.Length > 180) layer = layer.Substring(0, 180);
                string prefix = $"用地十字線_{layer}_1-{view.Scale}_{stamp}";
                string name = prefix;
                for (int i = 2; !names.Add(name); i++) name = prefix + "_" + i;
                group.GroupType.Name = name;
            }
        }
    }
}
