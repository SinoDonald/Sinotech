using Document = Autodesk.Revit.DB.Document;
using RevitLinkInstance = Autodesk.Revit.DB.RevitLinkInstance;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Form = System.Windows.Forms.Form;
using Color = System.Drawing.Color;

namespace Sinotech.SEM
{
    internal partial class ProfessionalCodeForm : Sinotech.Common.SinotechForm
    {
        internal class PrjNameAndCode
        {
            public string projectName, professionalCode, outputCode;
            public Document document;
            public double? thicknessMm;
        }

        private sealed class ModelRow
        {
            public RevitLinkInstance Link;
            public string Name;
            public string[] Tokens;
            public CheckBox Include, Manual;
            public ComboBox Token, Code;
            public NumericUpDown Thickness;

        }

        private readonly List<ModelRow> rows = new List<ModelRow>();
        private readonly NumericUpDown offset = Number(-100000, 100000);
        private readonly ComboBox position = Dropdown();
        private readonly string history;
        internal readonly List<PrjNameAndCode> prjNameAndCodes = new List<PrjNameAndCode>();
        internal int prjCode => position.SelectedIndex;
        internal double elevationOffset => (double)offset.Value;

        private static ComboBox Dropdown() => new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
        private static NumericUpDown Number(decimal min, decimal max) => new NumericUpDown { Minimum = min, Maximum = max, DecimalPlaces = 2, Dock = DockStyle.Fill };
        private static Label Caption(string text) => new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true };

        private static string ProjectHistory(Document doc)
        {
            string identity = doc.PathName;
            if (doc.IsModelInCloud)
            {
                var cloud = doc.GetCloudModelPath();
                identity = cloud.GetProjectGUID() + "/" + cloud.GetModelGUID();
            }
            else if (doc.IsWorkshared && !doc.IsDetached)
            {
                var central = doc.GetWorksharingCentralModelPath();
                if (central != null) identity = Autodesk.Revit.DB.ModelPathUtils.ConvertModelPathToUserVisiblePath(central);
            }
            if (string.IsNullOrWhiteSpace(identity)) identity = doc.ProjectInformation.UniqueId;
            var bytes = System.Text.Encoding.UTF8.GetBytes(identity.ToUpperInvariant());
            using var sha = System.Security.Cryptography.SHA256.Create();
            string key = BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "");
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Sinotech", "Revit", doc.Application.VersionNumber, "Projects", key, "專業代碼.txt");
        }

        internal ProfessionalCodeForm(Document doc, List<RevitLinkInstance> links)
        {
            history = ProjectHistory(doc);
            Text = "中興自動化｜自動開口";
            Font = new Font("Microsoft JhengHei UI", 10);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(960, 520);
            MinimumSize = new Size(820, 360);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4, ColumnCount = 1, Padding = new Padding(16) };
            Controls.Add(layout);
            foreach (int height in new[] { 52, 48, 0, 50 })
                layout.RowStyles.Add(height == 0 ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, height));
            var title = Caption("  自動開口   /   連結模型設定");
            title.Font = new Font(Font.FontFamily, 15, FontStyle.Bold);
            title.BackColor = Color.FromArgb(23, 77, 88);
            title.ForeColor = Color.White;
            layout.Controls.Add(title, 0, 0);
            var settings = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0) };
            settings.Controls.Add(new Label { Text = "預設簡碼位置", AutoSize = true, Padding = new Padding(0, 5, 0, 0) });
            settings.Controls.Add(position);
            settings.Controls.Add(new Label { Text = "高程偏移 (mm)", AutoSize = true, Padding = new Padding(20, 5, 0, 0) });
            settings.Controls.Add(offset);
            layout.Controls.Add(settings, 0, 1);
            var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            var grid = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 5 };
            foreach (int width in new[] { 36, 17, 19, 15, 13 }) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
            scroll.Controls.Add(grid);
            layout.Controls.Add(scroll, 0, 2);
            string[] headings = { "使用連結模型", "檔名簡碼", "專業代碼（可輸入）", "隔熱層來源", "厚度 (mm)" };
            for (int i = 0; i < headings.Length; i++) grid.Controls.Add(Caption(headings[i]), i, 0);

            var known = new SortedSet<string>(new[] { "AD", "AP", "AR", "DS", "EE", "EP", "SK", "ST" }, StringComparer.OrdinalIgnoreCase);
            string[] projectCodes = File.Exists(history) ? File.ReadAllLines(history) : Array.Empty<string>();

            foreach (var link in links.OrderBy(l => l.Name))
            {
                string name = link.Name.Trim().Split(':')[0];
                string stem = Path.GetFileNameWithoutExtension(name.Trim());
                var row = new ModelRow { Link = link, Name = name, Tokens = Regex.Split(stem, @"[\-_.\s#]+").Where(t => t.Length > 0).ToArray(),
                    Include = new CheckBox { Text = name.Trim(), Dock = DockStyle.Fill, AutoEllipsis = true },
                    Token = Dropdown(), Code = new ComboBox { Dock = DockStyle.Fill }, Manual = new CheckBox { Text = "指定厚度", Dock = DockStyle.Fill },
                    Thickness = Number(0, 10000) };
                if (row.Tokens.Length == 0) continue;
                rows.Add(row);
                row.Token.Items.AddRange(row.Tokens.Select((t,i) => $"{i:00} · {t}").ToArray());
                row.Code.Items.AddRange(projectCodes);
                row.Thickness.Enabled = false;
                row.Manual.CheckedChanged += (s,e) => row.Thickness.Enabled = row.Manual.Checked;
                int col = 0;
                foreach (Control c in new Control[] { row.Include, row.Token, row.Code, row.Manual, row.Thickness }) grid.Controls.Add(c, col++, rows.Count);
            }
            int count = rows.Select(r => r.Tokens.Length).DefaultIfEmpty(1).Max();
            for (int i = 0; i < count; i++) position.Items.Add(i.ToString("00"));
            position.SelectedIndexChanged += (s,e) => rows.ForEach(r => r.Token.SelectedIndex = Math.Min(position.SelectedIndex, r.Tokens.Length - 1));
            int fallback = Math.Min(1, count - 1);
            var matches = rows.Select(r => Enumerable.Range(0, r.Tokens.Length)
                .Where(i => known.Contains(r.Tokens[i]) && r.Tokens[i].Any(char.IsLetter)).ToArray()).ToList();
            int preferred = matches.SelectMany(indices => indices).GroupBy(i => i)
                .OrderByDescending(g => g.Count()).ThenBy(g => Math.Abs(g.Key - fallback))
                .Select(g => g.Key).DefaultIfEmpty(fallback).First();
            position.SelectedIndex = preferred;
            for (int i = 0; i < rows.Count; i++)
                if (matches[i].Length > 0 && !matches[i].Contains(preferred))
                    rows[i].Token.SelectedIndex = matches[i][0];
            position.SelectionChangeCommitted += (s,e) => rows.ForEach(r =>
                r.Token.SelectedIndex = Math.Min(position.SelectedIndex, r.Tokens.Length - 1));
            var footer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            var run = new Button { Text = "開始放置", AutoSize = true, BackColor = title.BackColor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var cancel = new Button { Text = "取消", AutoSize = true, DialogResult = DialogResult.Cancel };
            run.Click += (s,e) => Submit();
            footer.Controls.Add(run);
            footer.Controls.Add(cancel);
            footer.Controls.Add(new Label { Text = "未指定厚度時，採用模型中的管道隔熱層。", AutoSize = true, Padding = new Padding(0,6,16,0) });
            layout.Controls.Add(footer, 0, 3);
            AcceptButton = run;
            CancelButton = cancel;
            Sinotech.Common.FormAppearance.Apply(this, run,
                "自動開口 · 連結設定",
                "選擇連結專案，確認專業代碼、隔熱厚度與高程偏移。",
                "檔名簡碼位置從 0 起算，請核對後再按「開始放置」。");
        }

        private void Submit()
        {
            var selected = rows.Where(r => r.Include.Checked).ToList();
            if (selected.Count == 0) { MessageBox.Show(this, "請勾選至少一個連結模型。"); return; }
            foreach (var r in selected)
                if (string.IsNullOrWhiteSpace(r.Code.Text))
                { MessageBox.Show(this, r.Name.Trim() + "：請填寫專業代碼。"); return; }
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(history));
                var known = File.Exists(history) ? File.ReadAllLines(history) : Array.Empty<string>();
                File.WriteAllLines(history, known.Concat(selected.Select(r => r.Code.Text.Trim())).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(s => s));
            }
            catch (Exception ex) { MessageBox.Show(this, "無法儲存專業代碼：" + ex.Message); return; }
            foreach (var r in selected)
                prjNameAndCodes.Add(new PrjNameAndCode { projectName = r.Name, document = r.Link.GetLinkDocument(), professionalCode = r.Tokens[r.Token.SelectedIndex],
                    outputCode = r.Code.Text.Trim(), thicknessMm = r.Manual.Checked ? (double?)r.Thickness.Value : null });
            DialogResult = DialogResult.OK;
        }
    }
}
