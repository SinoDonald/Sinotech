using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;
using View = Autodesk.Revit.DB.View;
using ComboBox = System.Windows.Forms.ComboBox;
using TextBox = System.Windows.Forms.TextBox;

namespace Sinotech_2025.Plotting
{
    public partial class ChooseView : Sinotech_2025.Common.SinotechForm
    {
        public class ViewInfo
        {
            public View view = null; // 視圖
            public string vftName = string.Empty; // 圖框
            public string name = string.Empty; // 名稱
            public int levelId = 0; // LevelId
            public string picNumber = string.Empty; // 電腦圖號
        }
        public class FormatOption
        {
            public string format { get; set; } // 格式類型
            public List<string> options = new List<string>(); // 格式類型選項
        }
        UIApplication formUIApp = null;
        Autodesk.Revit.ApplicationServices.Application formApp = null;
        Document formDoc = null;
        List<ViewInfo> viewInfoList = new List<ViewInfo>(); // 儲存所有的View
        List<ViewInfo> chooseViewSheets = new List<ViewInfo>(); // 選擇要匯出的圖紙
        List<FormatOption> formatOptionList = new List<FormatOption>(); // 格式類型與選項
        List<string> checkedNodesList = new List<string>(); // 儲存選取的視圖節點
        private readonly ComboBox[] nameParameters = new ComboBox[3];
        private readonly TextBox[] nameSeparators = new TextBox[2];
        private Label namePreview;
        private const string DefaultNameParameter = "圖框-電腦圖號";

        private void InitializeFileNaming()
        {
            SuspendLayout();
            ClientSize = new System.Drawing.Size(620, 650 + formGuide.Height);
            MinimumSize = Size;
            label3.Text = "匯出檔名（最多三個圖紙參數）";
            label3.Location = new System.Drawing.Point(139, 13);

            string[] names = { DefaultNameParameter, "專案編號", "圖紙號碼", "圖框-版次" };
            for (int i = 0; i < 3; i++)
            {
                var label = new Label { Text = "參數 " + (i + 1), AutoSize = true,
                    Location = new System.Drawing.Point(13 + i * 200, 70) };
                var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList,
                    Location = new System.Drawing.Point(13 + i * 200, 92), Width = 190 };
                if (i > 0) combo.Items.Add("（不使用）");
                combo.Items.AddRange(names.Cast<object>().ToArray());
                combo.SelectedItem = i == 0 ? DefaultNameParameter : "（不使用）";
                nameParameters[i] = combo;
                combo.SelectedIndexChanged += (sender, args) => UpdateNamePreview();
                formBody.Controls.Add(label);
                formBody.Controls.Add(combo);
                if (i < 2)
                {
                    var separatorLabel = new Label { Text = "連接 " + (i + 1), AutoSize = true,
                        Location = new System.Drawing.Point(13 + i * 200, 128) };
                    var separator = new TextBox { Text = "-", Width = 130, MaxLength = 30,
                        Location = new System.Drawing.Point(70 + i * 200, 124) };
                    nameSeparators[i] = separator;
                    separator.TextChanged += (sender, args) => UpdateNamePreview();
                    formBody.Controls.Add(separatorLabel);
                    formBody.Controls.Add(separator);
                }
            }
            namePreview = new Label { AutoEllipsis = true, Width = 590, Height = 45,
                Location = new System.Drawing.Point(13, 155) };
            formBody.Controls.Add(namePreview);
            treeView1.AfterSelect += (sender, args) => UpdateNamePreview();
            UpdateNamePreview();
            ResumeLayout(false);
            LayoutExportControls();
            formBody.ClientSizeChanged += (sender, args) => LayoutExportControls();
        }

        private void LayoutExportControls()
        {
            // 明確依 ClientSize 配置，避免 SuspendLayout 期間變更視窗尺寸
            // 造成設計工具的 Anchor 基準仍停留在原始窄版視窗。
            const int margin = 13;
            const int listTop = 205;
            int footerTop = formBody.ClientSize.Height - margin - 33;
            treeView1.SetBounds(margin, listTop, formBody.ClientSize.Width - margin * 2,
                Math.Max(100, footerTop - listTop - 12));
            treeView1.BorderStyle = BorderStyle.FixedSingle;
            treeView1.FullRowSelect = true;
            treeView1.HideSelection = false;
            optionCB.SetBounds(margin, footerTop + 4, 200, 25);
            cancel.SetBounds(formBody.ClientSize.Width - margin - 72, footerTop, 72, 33);
            sure.SetBounds(cancel.Left - 12 - 72, footerTop, 72, 33);
            if (namePreview != null) namePreview.Width = formBody.ClientSize.Width - margin * 2;
        }

        private string BuildFileName(ViewInfo info)
        {
            string result = "";
            for (int i = 0; i < nameParameters.Length; i++)
            {
                if (i > 0 && nameParameters[i].SelectedIndex == 0) continue;
                string parameterName = nameParameters[i].Text;
                string value = ReadNameParameter(info.view, parameterName);
                if (string.IsNullOrWhiteSpace(value))
                    value = (info.view as ViewSheet)?.SheetNumber ?? "Sheet_" + info.view.Id.Value;
                if (result.Length > 0) result += nameSeparators[i - 1].Text;
                result += value;
            }
            return SanitizeFileName(result, "Sheet_" + info.view.Id.Value);
        }

        private static string ParameterText(Parameter parameter)
        {
            if (parameter == null) return null;
            return parameter.StorageType == StorageType.String
                ? parameter.AsString() : parameter.AsValueString();
        }

        private string ReadNameParameter(View sheet, string parameterName)
        {
            // 使用內建參數取得圖紙號碼，避免語系或同名參數影響結果。
            if (parameterName == "圖紙號碼")
                return (sheet as ViewSheet)?.SheetNumber;

            string value = ParameterText(sheet.LookupParameter(parameterName));
            if (!string.IsNullOrWhiteSpace(value)) return value;

            if (parameterName == "專案編號")
            {
                value = ParameterText(formDoc.ProjectInformation.get_Parameter(BuiltInParameter.PROJECT_NUMBER));
                if (!string.IsNullOrWhiteSpace(value)) return value;
            }

            // 圖框參數可能設在圖框實例或類型，而非圖紙本身。
            foreach (Element titleBlock in new FilteredElementCollector(formDoc, sheet.Id)
                .OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType()
                .OrderBy(element => element.Id.Value))
            {
                value = ParameterText(titleBlock.LookupParameter(parameterName));
                if (!string.IsNullOrWhiteSpace(value)) return value;
                Element type = formDoc.GetElement(titleBlock.GetTypeId());
                value = ParameterText(type?.LookupParameter(parameterName));
                if (!string.IsNullOrWhiteSpace(value)) return value;
            }
            return null;
        }
        private static string SanitizeFileName(string value, string fallback)
        {
            var invalid = Path.GetInvalidFileNameChars();
            string name = new string(value.Select(c => invalid.Contains(c) || char.IsControl(c) ? '_' : c).ToArray());
            name = name.Trim().TrimEnd('.', ' ');
            if (name.Length == 0) name = fallback;
            string stem = name.Split('.')[0].TrimEnd(' ');
            string[] reserved = { "CON", "PRN", "AUX", "NUL", "CONIN$", "CONOUT$",
                "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
                "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9",
                "COM¹", "COM²", "COM³", "LPT¹", "LPT²", "LPT³" };
            if (reserved.Contains(stem, StringComparer.OrdinalIgnoreCase)) name = "_" + name;
            return name;
        }

        private void UpdateNamePreview()
        {
            if (namePreview == null) return;
            var info = viewInfoList.FirstOrDefault(x => x.name == treeView1.SelectedNode?.Text)
                ?? viewInfoList.FirstOrDefault();
            namePreview.Text = info == null ? "沒有可匯出的圖紙" : "檔名預覽：" + BuildFileName(info)
                + "\n非法字元自動替換為 _；參數缺值使用圖紙號碼；重名自動加流水號。";
        }

        private static string ReserveFileName(string folder, string name, HashSet<string> usedNames)
        {
            // 保留副檔名、流水號及 Revit 附屬輸出檔名所需空間。
            int limit = Math.Min(160, 240 - folder.Length - 1 - 16);
            if (limit < 20) throw new IOException("匯出路徑太長，請選擇較短的資料夾路徑。");
            if (name.Length > limit) name = name.Substring(0, limit).TrimEnd('.', ' ');
            string candidate = name;
            int index = 2;
            while (usedNames.Contains(candidate) || Directory.EnumerateFileSystemEntries(folder)
                .Any(file => string.Equals(Path.GetFileNameWithoutExtension(file), candidate, StringComparison.OrdinalIgnoreCase)
                    || Path.GetFileName(file).StartsWith(candidate + "-", StringComparison.OrdinalIgnoreCase)))
                candidate = name + "_" + index++;
            usedNames.Add(candidate);
            return candidate;
        }

        bool trueOrFlase = false; // 有無選擇匯出路徑
        public ChooseView(UIApplication uiapp, Autodesk.Revit.ApplicationServices.Application app, Document doc)
        {
            InitializeComponent();
            this.formUIApp = uiapp;
            this.formApp = app;
            this.formDoc = doc;

            FormatsOption(doc); // 查詢專案中DWG、DGN、PDF所擁有的選項

            // ComboBox加入要匯出的設定選項, 預設為DWG
            foreach (FormatOption formatOption in formatOptionList)
            {
                formatCB.Items.Add(formatOption.format);
            }
            formatCB.Text = formatCB.Items[0].ToString(); // DWG

            viewInfoList = new List<ViewInfo>(); // 將View清空
            viewInfoList = AllViews(doc); // 找到專案中所有視圖
            CreateNodes(viewInfoList); // 新增節點
            treeView1.ExpandAll(); // 全部展開

            InitializeFileNaming();
            CenterToScreen(); // 置中
        }
        // 查詢專案中DWG、DGN、PDF所擁有的選項
        private void FormatsOption(Document doc)
        {
            formatOptionList = new List<FormatOption>(); // 清空格式類型與選項
            string[] formats = new string[] { "DWG", "DGN", "PDF" };
            foreach (string format in formats)
            {
                FormatOption formatOption = new FormatOption();
                formatOption.format = format; // 格式類型
                if (format.Equals("DWG"))
                {
                    formatOption.options = DWGExportOptions.GetPredefinedSetupNames(doc).ToList();
                }
                else if (format.Equals("DGN"))
                {
                    formatOption.options = DGNExportOptions.GetPredefinedSetupNames(doc).ToList();
                }
                else if (format.Equals("PDF"))
                {
                    ICollection<PrintSetting> printSettings = new FilteredElementCollector(doc).OfClass(typeof(PrintSetting)).Cast<PrintSetting>().ToList();
                    foreach (PrintSetting printSetting in printSettings)
                    {
                        formatOption.options.Add(printSetting.Name);
                    }
                    formatOption.options.Add(NativeA1Name);
                }
                formatOptionList.Add(formatOption);
            }

        }
        // 找到專案中所有視圖
        private List<ViewInfo> AllViews(Document doc)
        {
            List<ViewInfo> viewInfoList = new List<ViewInfo>();
            // 找到所有的View
            List<View> views = new FilteredElementCollector(doc).OfClass(typeof(View)).WhereElementIsNotElementType().Cast<View>().ToList();
            int count = 1;
            foreach (View view in views)
            {
                ViewInfo viewInfo = new ViewInfo();
                if (!view.IsTemplate && view != null) // 視圖專案中有開啟使用且不為null
                {
                    string[] viewTitle = view.Title.Split(':');
                    try
                    {
                        viewInfo.view = view;
                        viewInfo.vftName = viewTitle[0].Trim();
                        viewInfo.name = viewTitle[1].Trim();
                        if (view is ViewSheet)
                        {
                            // 電腦圖號
                            try
                            {
                                string picNumber = string.Empty;
                                try { picNumber = view.LookupParameter("圖框-電腦圖號").AsString(); } catch (Exception ex) { string error = ex.Message + "\n" + ex.ToString(); }

                                if (!String.IsNullOrEmpty(picNumber))
                                {
                                    // 如果名字有特殊字元時則替換為"_"
                                    foreach (char invalidChar in Path.GetInvalidFileNameChars())
                                    {
                                        picNumber = picNumber.Replace(invalidChar, '_');
                                    }
                                    viewInfo.picNumber = picNumber;
                                }
                                else
                                {
                                    viewInfo.picNumber = "NoNumber_" + count;
                                    count++;
                                    //viewInfo.picNumber = view.get_Parameter(BuiltInParameter.VIEWER_SHEET_NUMBER).AsString();
                                }
                            }
                            catch (Exception)
                            {
                                viewInfo.picNumber = "NoNumber_" + count;
                                count++;
                            }
                            if (view.GenLevel != null)
                            {
                                viewInfo.levelId = (int)view.GenLevel.Id.Value;
                            }
                            if (view.CanBePrinted == true)
                            {
                                viewInfoList.Add(viewInfo);
                            }
                        }
                    }
                    catch (System.IndexOutOfRangeException)
                    {

                    }
                }
            }

            string viewString = string.Empty;
            List<string> vftNames = viewInfoList.Select(x => x.vftName).Distinct().OrderBy(x => x).ToList();
            foreach (string vftName in vftNames)
            {
                viewString += vftName + "\n";
                // 各個ViewFamilyType的樓層名稱, 依照LevelId排序
                List<ViewInfo> viewInfos = viewInfoList.Where(x => x.vftName.Equals(vftName)).OrderBy(x => x.vftName).ThenBy(x => x.levelId).ToList();
                {
                    foreach (ViewInfo viewInfo in viewInfos)
                    {
                        viewString += viewInfo.name + "\n";
                    }
                }
                viewString += "\n";
            }
            return viewInfoList;
        }
        // 新增節點
        private void CreateNodes(List<ViewInfo> viewInfoList)
        {
            // 找到"圖紙"或"Sheet"的視圖
            string vftName = viewInfoList.Where(x => x.vftName.Equals("圖紙") || x.vftName.Equals("Sheet")).Select(x => x.vftName).Distinct().OrderBy(x => x).FirstOrDefault();
            treeView1.Nodes.Add(vftName);
            treeView1.Nodes[0].Checked = true; // 圖紙預設勾選

            // 依圖紙與名稱排序
            List<ViewInfo> viewInfos = viewInfoList.Where(x => x.vftName.Equals(vftName)).Distinct().OrderBy(x => x.vftName).ThenBy(x => x.name).ToList();
            int nodeCount = 0;
            foreach (ViewInfo viewInfo in viewInfos)
            {
                treeView1.Nodes[0].Nodes.Add(viewInfo.name);
                // 預設勾選
                treeView1.Nodes[0].Nodes[nodeCount].Checked = true;
                nodeCount++;
            }
        }
        // 全選
        private void treeView1_AfterCheck(object sender, TreeViewEventArgs e)
        {
            // 檢查狀態變更時, 才會執行
            if (e.Action != TreeViewAction.Unknown)
            {
                if (e.Node.Nodes.Count > 0)
                {
                    // 傳入檢查狀態已變更的TreeNode當前Checked值
                    this.CheckAllChildNodes(e.Node, e.Node.Checked);
                }
            }
            // 儲存選取Element的名稱與ID
            if (e.Node.Checked)
            {
                if (e.Node.Level.Equals(1))
                {
                    // 儲存上層與被選取的節點名稱
                    checkedNodesList.Add(e.Node.Parent.Text + ":" + e.Node.Text);
                }
            }
            else
            {
                if (e.Node.Level.Equals(1))
                {
                    checkedNodesList.Remove(e.Node.Parent.Text + ":" + e.Node.Text);
                }
            }
        }
        // 檢查子節點做全選
        private void CheckAllChildNodes(TreeNode treeNode, bool nodeChecked)
        {
            foreach (TreeNode node in treeNode.Nodes)
            {
                node.Checked = nodeChecked;
                if (node.Nodes.Count > 0)
                {
                    // 如果當前節點有子節點, 則遞迴使用CheckAllChildNodes
                    this.CheckAllChildNodes(node, nodeChecked);
                }
            }
        }
        // 確定
        private void sure_Click(object sender, EventArgs e)
        {
            chooseViewSheets = new List<ViewInfo>(); // 清除選擇要匯出的圖紙
            trueOrFlase = false; // 預設未選擇匯出路徑

            foreach (string checkedNode in checkedNodesList)
            {
                string nodeName = checkedNode.Replace("圖紙:", "").Replace("Sheet:", "");
                ViewInfo viewInfo = (from x in viewInfoList
                                     where x.name.Equals(nodeName)
                                     select x).FirstOrDefault();
                chooseViewSheets.Add(viewInfo);
            }
            chooseViewSheets = chooseViewSheets.Where(x => x != null).Distinct().ToList();
            if (chooseViewSheets.Count == 0)
            {
                TaskDialog.Show("匯出圖紙", "請至少勾選一張圖紙。");
                return;
            }
            // 匯出前驗證一次；不支援的紙型/邊界保留視窗供使用者更換設定。
            if (formatCB.Text == "PDF")
            {
                // 整批匯出只轉換一次列印設定，避免每張圖紙都切換印表機。
                try { pdfExportOptions = CreatePdfExportOptions(formDoc); }
                catch (Exception ex)
                {
                    TaskDialog.Show("PDF 列印設定", ex.Message);
                    return;
                }
            }
            try
            {
                // 匯出視圖成DWG檔
                ExportViewPlan(formDoc, chooseViewSheets);
            }
            finally
            {
                pdfExportOptions?.Dispose();
                pdfExportOptions = null;
            }
        }
        private PDFExportOptions pdfExportOptions = null; // 本次匯出使用的 PDF 設定
        // 匯出視圖成DWG檔
        public void ExportViewPlan(Document doc, List<ViewInfo> chooseViewSheets)
        {
            try
            {
                // 取得當前時間
                DateTime timeStart = DateTime.Now;
                string dt = string.Format("{0:yyyyMMdd_HHmm}", timeStart);
                // 查詢使用的Revit版本
                string versionNumber = formApp.VersionNumber;
                // 選擇匯出路徑, 預設為桌面+匯出DWG+日期時間
                string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                path = ChooseExportPath(path) + "\\匯出_" + dt;
                // 取消選擇資料夾時保留視窗，讓使用者回到圖紙清單重新選擇。
                if (trueOrFlase == false) return;

                // 有選擇路徑的情況下, 則進行檔案匯出
                if (trueOrFlase == true)
                {
                    if (Directory.Exists(path) == false)
                    {
                        Directory.CreateDirectory(path); // 創建資料夾
                    }

                    var usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    // 將選擇要匯出的圖紙加入id中
                    foreach (ViewInfo viewInfo in chooseViewSheets)
                    {
                        // 先確認此視圖是否可Printed
                        if (viewInfo.view.CanBePrinted == true)
                        {
                            try
                            {
                                //// 開啟View
                                //formUIApp.ActiveUIDocument.ActiveView = viewInfo.view;
                                //// 關閉其他視圖
                                //View currView = formDoc.ActiveView;
                                //formUIApp.ActiveUIDocument.RequestViewChange(currView);
                                //IList<UIView> openViews = formUIApp.ActiveUIDocument.GetOpenUIViews();
                                //foreach (UIView openView in openViews)
                                //{
                                //    if (openView.ViewId != currView.Id)
                                //    {
                                //        openView.Close();
                                //    }
                                //}
                                // 執行交易：先寫入視圖/圖框的時間戳記
                                using (Transaction trans = new Transaction(doc, "更新時間戳記"))
                                {
                                    // 開始交易
                                    trans.Start();

                                    // 取得當前時間戳記 (yyyy/MM/dd HH:mm:ss)
                                    string timestamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

                                    // 1. 寫入圖紙 (ViewSheet) 的「時間戳記」參數
                                    Parameter param = viewInfo.view.LookupParameter("時間戳記");
                                    if (param != null && !param.IsReadOnly)
                                    {
                                        param.Set(timestamp);
                                    }

                                    // 2. 寫入該圖紙上圖框 (TitleBlock) 的「時間戳記」參數 (若參數綁定於圖框品類)
                                    FilteredElementCollector titleBlocks = new FilteredElementCollector(doc, viewInfo.view.Id)
                                        .OfCategory(BuiltInCategory.OST_TitleBlocks)
                                        .WhereElementIsNotElementType();
                                    foreach (Element tb in titleBlocks)
                                    {
                                        Parameter tbParam = tb.LookupParameter("時間戳記");
                                        if (tbParam != null && !tbParam.IsReadOnly)
                                        {
                                            tbParam.Set(timestamp);
                                        }
                                    }

                                    doc.Regenerate();
                                    trans.Commit();
                                }

                                string exportName = ReserveFileName(path, BuildFileName(viewInfo), usedNames);
                                ICollection<ElementId> viewSheetElementIds = new List<ElementId>();
                                viewSheetElementIds.Add(viewInfo.view.Id);
                                // 確認要匯出的格式
                                if (formatCB.Text.Equals("DWG"))
                                {
                                    // 選擇的設置為何
                                    DWGExportOptions dwgOptions = new DWGExportOptions();
                                    if (optionCB.Text != "")
                                    {
                                        dwgOptions = DWGExportOptions.GetPredefinedOptions(doc, optionCB.Text);
                                    }
                                    List<View> views = new FilteredElementCollector(doc).OfClass(typeof(View)).WhereElementIsNotElementType().Cast<View>().ToList();
                                    View addView = (from x in views
                                                    where x.Id.ToString().Equals(viewInfo.view.Id.ToString())
                                                    select x).FirstOrDefault();
                                    viewSheetElementIds = new List<ElementId>();
                                    viewSheetElementIds.Add(addView.Id);
                                    // 匯出, 檔名為電腦圖號
                                    doc.Export(path, exportName, viewSheetElementIds, dwgOptions);
                                    GC.Collect();
                                    GC.WaitForPendingFinalizers();
                                }
                                else if (formatCB.Text.Equals("DGN"))
                                {
                                    // 創建 DGN export options
                                    DGNExportOptions dgnOptions = new DGNExportOptions();
                                    // 選擇的設置為何
                                    if (optionCB.Text != "")
                                    {
                                        dgnOptions = DGNExportOptions.GetPredefinedOptions(doc, optionCB.Text);
                                    }
                                    else
                                    {
                                        dgnOptions.HatchPatternsFileName = @"C:\Program Files\Autodesk\Revit " + versionNumber + @"\ACADInterop\acdbiso.pat";
                                        dgnOptions.SeedName = @"C:\Program Files\Autodesk\Revit " + versionNumber + @"\ACADInterop\V8-Metric-Seed3D.dgn";
                                        dgnOptions.LayerMapping = "AIA";
                                    }
                                    // 匯出, 檔名為電腦圖號
                                    doc.Export(path, exportName, viewSheetElementIds, dgnOptions);
                                    GC.Collect();
                                    GC.WaitForPendingFinalizers();
                                }
                                else if (formatCB.Text.Equals("PDF"))
                                {
                                    try
                                    {
                                        if (pdfExportOptions == null) pdfExportOptions = CreatePdfExportOptions(doc);
                                        pdfExportOptions.FileName = exportName;
                                        pdfExportOptions.Combine = true;
                                        if (!doc.Export(path, new List<ElementId> { viewInfo.view.Id }, pdfExportOptions))
                                            throw new IOException("Revit 未能完成 PDF 匯出：" + exportName);
                                    }
                                    catch (Exception ex)
                                    {
                                        TaskDialog.Show("PDF 匯出失敗", ex.Message);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                TaskDialog.Show("Error", ex.Message + "\n" + ex.ToString());
                            }
                        }
                    }

                    // 計時結束 取得目前時間
                    DateTime timeEnd = DateTime.Now;
                    TimeSpan totalTime = timeEnd - timeStart;
                    TaskDialog.Show("Revit", "耗時：" + totalTime.Minutes + " 分 " + totalTime.Seconds + " 秒 ");
                }
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", ex.Message + "\n" + ex.ToString());
            }

            Close(); // 關閉
        }
        // PrintSetting 與原生 PDFExportOptions 是兩套設定，必須明確轉換。
        private const string NativeA1Name = "Revit 原生 PDF（A1 橫向 100%）";
        private static PDFExportOptions NativeA1Options() => new PDFExportOptions
        {
            PaperFormat = ExportPaperFormat.ISO_A1, PaperOrientation = PageOrientationType.Landscape,
            ZoomType = ZoomType.Zoom, ZoomPercentage = 100, PaperPlacement = PaperPlacementType.LowerLeft,
            OriginOffsetX = 0, OriginOffsetY = 0, ColorDepth = ColorDepthType.BlackLine
        };

        private PDFExportOptions CreatePdfExportOptions(Document doc)
        {
            if (optionCB.Text == NativeA1Name) return NativeA1Options();
            if (string.IsNullOrWhiteSpace(optionCB.Text)) return new PDFExportOptions();
            PrintSetting setting = new FilteredElementCollector(doc).OfClass(typeof(PrintSetting))
                .Cast<PrintSetting>().FirstOrDefault(item => item.Name == optionCB.Text);
            if (setting == null)
                throw new InvalidOperationException("找不到列印設定「" + optionCB.Text + "」，請重新開啟匯出視窗。");
            try
            {
                return ConvertPrintSetting(setting);
            }
            catch (Exception ex) when (IsPrinterIncompatible(ex))
            {
                // 列印設定的紙張必須存在於「目前印表機」，否則 Revit 讀取紙張會拋例外；
                // 例如 A1-PDF 以 PDFCreator 建立，但目前印表機為 Epson（沒有 A1）。
                try { return ConvertWithCompatiblePrinter(doc, setting, ex); }
                catch (Exception failure)
                {
                    var choice = TaskDialog.Show("PDF 匯出", "無法使用列印設定「" + setting.Name
                        + "」。是否改用 Revit 原生 PDF 匯出？\nA1 橫向、100%、左下角零偏移、黑線。",
                        TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No, TaskDialogResult.No);
                    if (choice == TaskDialogResult.Yes) return NativeA1Options();
                    throw new InvalidOperationException("未使用替代配置。請重新選擇設定。", failure);
                }
            }
        }

        // 我們自己丟出的不支援訊息（紙型/邊界）不需要再換印表機重試。
        private static bool IsPrinterIncompatible(Exception ex)
        {
            return !(ex is NotSupportedException);
        }

        // 暫時切換到可讀取此列印設定的印表機（PDF 印表機優先），讀完後切回原印表機。
        private static PDFExportOptions ConvertWithCompatiblePrinter(Document doc, PrintSetting setting, Exception firstError)
        {
            PrintManager printManager = doc.PrintManager;
            string originalPrinter = "";
            try { originalPrinter = printManager.PrinterName; } catch { }
            List<string> candidates = System.Drawing.Printing.PrinterSettings.InstalledPrinters.Cast<string>()
                .Where(name => !string.Equals(name, originalPrinter, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(name => name.IndexOf("PDF", StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
            bool switched = false;
            try
            {
                foreach (string printerName in candidates)
                {
                    try
                    {
                        SelectPrinter(doc, printerName);
                        switched = true;
                        return ConvertPrintSetting(setting);
                    }
                    catch (NotSupportedException) { throw; }
                    catch { } // 此印表機也不相容，換下一台
                }
            }
            finally
            {
                if (switched && originalPrinter != "")
                {
                    try { SelectPrinter(doc, originalPrinter); } catch { }
                }
            }
            throw new NotSupportedException("目前印表機「" + originalPrinter + "」與列印設定「" + setting.Name
                + "」不相容（例如沒有該紙型），且找不到其他可用的印表機。\n請在 Revit「列印」對話框將印表機切換為建立此列印設定時使用的印表機"
                + "（例如 PDFCreator），再重新匯出。\n\nRevit 訊息：" + firstError.Message, firstError);
        }

        private static void SelectPrinter(Document doc, string printerName)
        {
            try
            {
                doc.PrintManager.SelectNewPrintDriver(printerName);
            }
            catch (Autodesk.Revit.Exceptions.ModificationOutsideTransactionException)
            {
                using (Transaction trans = new Transaction(doc, "切換印表機"))
                {
                    trans.Start();
                    doc.PrintManager.SelectNewPrintDriver(printerName);
                    trans.Commit();
                }
            }
        }

        // PrintSetting 的各項設定轉成 PDFExportOptions；讀取時必須使用與設定相容的印表機。
        private static PDFExportOptions ConvertPrintSetting(PrintSetting setting)
        {
            var options = new PDFExportOptions();
            try
            {
                PrintParameters print = setting.PrintParameters;
                options.PaperFormat = ResolvePdfPaperFormat(print.PaperSize.Name);
                options.PaperOrientation = print.PageOrientation;
                options.ZoomType = print.ZoomType;
                if (print.ZoomType == ZoomType.Zoom) options.ZoomPercentage = print.Zoom;
                options.PaperPlacement = print.PaperPlacement == PaperPlacementType.Center
                    ? PaperPlacementType.Center : PaperPlacementType.LowerLeft;
                if (options.PaperPlacement == PaperPlacementType.LowerLeft)
                {
                    if (print.MarginType == MarginType.PrinterLimit)
                        throw new NotSupportedException("列印設定「" + setting.Name
                            + "」使用印表機可列印範圍，原生 PDF 無法取得該驅動程式的邊界。請將列印設定改為無邊界或自訂偏移。");
                    // 兩個 API 的 OriginOffset 都使用英呎；無邊界不得讀取自訂偏移。
                    options.OriginOffsetX = print.MarginType == MarginType.UserDefined ? print.OriginOffsetX : 0;
                    options.OriginOffsetY = print.MarginType == MarginType.UserDefined ? print.OriginOffsetY : 0;
                }
                options.ColorDepth = print.ColorDepth;
                options.RasterQuality = print.RasterQuality;
                options.AlwaysUseRaster = print.HiddenLineViews == HiddenLineViewsType.RasterProcessing;
                options.HideCropBoundaries = print.HideCropBoundaries;
                options.HideReferencePlane = print.HideReforWorkPlanes;
                options.HideScopeBoxes = print.HideScopeBoxes;
                options.HideUnreferencedViewTags = print.HideUnreferencedViewTags;
                options.ViewLinksInBlue = print.ViewLinksinBlue;
                options.MaskCoincidentLines = print.MaskCoincidentLines;
                options.ReplaceHalftoneWithThinLines = print.ReplaceHalftoneWithThinLines;
                return options;
            }
            catch
            {
                options.Dispose();
                throw;
            }
        }

        // 北美紙型別名，對應至原生 PDF 紙張。
        private static readonly KeyValuePair<string, ExportPaperFormat>[] PaperAliases =
        {
            new KeyValuePair<string, ExportPaperFormat>("LETTER", ExportPaperFormat.ANSI_A),
            new KeyValuePair<string, ExportPaperFormat>("TABLOID", ExportPaperFormat.ANSI_B),
            new KeyValuePair<string, ExportPaperFormat>("LEDGER", ExportPaperFormat.ANSI_B),
            new KeyValuePair<string, ExportPaperFormat>("11X17", ExportPaperFormat.ANSI_B),
        };

        internal static ExportPaperFormat ResolvePdfPaperFormat(string paperName)
        {
            // 驅動程式常在紙型後附加尺寸，例如「A3 297 x 420 mm」、「Letter 8.5 x 11 in (216 x 279 mm)」、
            // AutoCAD pc3 的「ISO full bleed A1 (841.00 x 594.00 MM)」。
            // 紙型後只接受結尾、「(」或數字開頭的尺寸，避免 A1 誤判成 A10/A1+/A1 oversized。
            string name = (paperName ?? "").Trim().ToUpperInvariant().Replace('_', ' ');
            name = System.Text.RegularExpressions.Regex.Replace(name, @"\b(FULL BLEED|EXPAND)\s+", "");
            name = System.Text.RegularExpressions.Regex.Replace(name, @"\s+", " ");
            foreach (ExportPaperFormat format in Enum.GetValues(typeof(ExportPaperFormat)))
            {
                if (format == ExportPaperFormat.Default) continue;
                string fullName = format.ToString().Replace('_', ' ').ToUpperInvariant();
                string shortName = fullName.StartsWith("ISO ") ? fullName.Substring(4) : fullName;
                if (MatchesPaperName(name, fullName) || MatchesPaperName(name, shortName)) return format;
            }
            foreach (var alias in PaperAliases)
            {
                if (MatchesPaperName(name, alias.Key)) return alias.Value;
            }
            throw new NotSupportedException("列印紙張「" + paperName
                + "」無法對應至原生 PDF 紙張。請選用標準紙型（例如 A1），不會自動改用內容範圍匯出。");
        }

        private static bool MatchesPaperName(string name, string candidate)
        {
            if (!name.StartsWith(candidate, StringComparison.Ordinal)) return false;
            string rest = name.Substring(candidate.Length).TrimStart();
            if (rest.Length == 0) return true;
            // 紙型名稱後必須有分隔（空白或括號），再接尺寸說明。
            if (rest.Length == name.Length - candidate.Length && rest[0] != '(') return false;
            return rest[0] == '(' || char.IsDigit(rest[0]);
        }

        // 選擇Excel檔
        private string ChooseExportPath(string path)
        {
            FolderBrowserDialog dilog = new FolderBrowserDialog();
            dilog.SelectedPath = path; // 預設路徑
            dilog.Description = "請選擇資料夾";
            if (dilog.ShowDialog() == DialogResult.OK)
            {
                trueOrFlase = true; // 有選擇路徑
                path = dilog.SelectedPath;
            }

            return path;
        }
        // 取消
        private void cancel_Click(object sender, EventArgs e)
        {
            Close(); // 關閉
        }
        // 更換格式
        private void formatCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<string> options = (from x in formatOptionList
                                    where x.format.Equals(formatCB.Text)
                                    select x.options).FirstOrDefault();
            optionCB.Items.Clear(); // 清除setupCB選項
            // 更新setupCB選項
            foreach (string option in options)
            {
                optionCB.Items.Add(option);
            }
            if (options.Count() > 0)
            {
                optionCB.Text = optionCB.Items[0].ToString();
            }
            else
            {
                optionCB.Text = "";
            }
        }
    }
}
