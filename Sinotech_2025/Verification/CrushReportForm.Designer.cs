namespace Sinotech_2025.Verification
{
    partial class CrushReportForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private System.Windows.Forms.Panel formBody;
        private Sinotech_2025.Common.FormGuide formGuide;

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CrushReportForm));
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.sure = new System.Windows.Forms.Button();
            this.cancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // treeView1
            // 
            this.treeView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.treeView1.CheckBoxes = true;
            this.treeView1.Location = new System.Drawing.Point(12, 12);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(309, 388);
            this.treeView1.TabIndex = 0;
            this.treeView1.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterCheck);
            this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            this.treeView1.DoubleClick += new System.EventHandler(this.treeView1_DoubleClick);
            // 
            // sure
            // 
            this.sure.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.sure.Location = new System.Drawing.Point(13, 416);
            this.sure.Name = "sure";
            this.sure.Size = new System.Drawing.Size(75, 32);
            this.sure.TabIndex = 1;
            this.sure.Text = "確定";
            this.sure.UseVisualStyleBackColor = true;
            this.sure.Click += new System.EventHandler(this.sure_Click);
            // 
            // cancel
            // 
            this.cancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cancel.Location = new System.Drawing.Point(246, 417);
            this.cancel.Name = "cancel";
            this.cancel.Size = new System.Drawing.Size(75, 32);
            this.cancel.TabIndex = 1;
            this.cancel.Text = "取消";
            this.cancel.UseVisualStyleBackColor = true;
            this.cancel.Click += new System.EventHandler(this.cancel_Click);
            // 
            // FilterView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.formBody = new System.Windows.Forms.Panel();
            this.formGuide = new Sinotech_2025.Common.FormGuide();
            this.formBody.SuspendLayout();
            this.formBody.Size = new System.Drawing.Size(334, 461);
            this.formBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.formBody.BackColor = System.Drawing.Color.FromArgb(246, 249, 250);
            this.formGuide.Dock = System.Windows.Forms.DockStyle.Top;
            this.formGuide.Height = 132;
            this.formGuide.GuideTitle = "檢視元件干涉";
            this.formGuide.Steps = "操作步驟\r\n展開品類與族群，點選元件，再雙擊查看碰撞對象。";
            this.formGuide.Reminder = "作業提醒\r\n請選到含元件 ID 的項目，才能定位模型元件。";
            this.sure.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sure.UseVisualStyleBackColor = false;
            this.sure.BackColor = System.Drawing.Color.FromArgb(171, 49, 67);
            this.sure.ForeColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(540, 593);
            this.formBody.Controls.Add(this.cancel);
            this.formBody.Controls.Add(this.sure);
            this.formBody.Controls.Add(this.treeView1);
            this.Controls.Add(this.formBody);
            this.Controls.Add(this.formGuide);
            this.formBody.ResumeLayout(false);
            this.formBody.PerformLayout();
            this.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(556, 632);
            this.Name = "FilterView";
            this.Text = "干涉報告";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.Button sure;
        private System.Windows.Forms.Button cancel;
    }
}