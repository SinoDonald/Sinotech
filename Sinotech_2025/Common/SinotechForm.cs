using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sinotech_2025.Common
{
    public class SinotechForm : Form
    {
        private static readonly Lazy<Icon> BrandIcon = new Lazy<Icon>(() =>
        {
            using var stream = typeof(SinotechForm).Assembly.GetManifestResourceStream("Sinotech.BatchExport.Sinotech.ico")
                ?? throw new InvalidOperationException("找不到視窗圖示 Sinotech.ico。");
            using var icon = new Icon(stream);
            return (Icon)icon.Clone();
        });

        public bool DisableUserClose { get; set; }

        protected override CreateParams CreateParams
        {
            get
            {
                var parameters = base.CreateParams;
                if (DisableUserClose) parameters.ClassStyle |= 0x0200; // CS_NOCLOSE
                return parameters;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            Icon = BrandIcon.Value;
            ShowIcon = true;
            base.OnLoad(e);
        }
    }
}
