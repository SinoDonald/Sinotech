namespace Sinotech_2025.Plotting
{
    partial class MoveViewForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MoveViewForm));
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.treeView2 = new System.Windows.Forms.TreeView();
            this.sure = new System.Windows.Forms.Button();
            this.cancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // treeView1
            // 
            this.treeView1.CheckBoxes = true;
            this.treeView1.Location = new System.Drawing.Point(12, 12);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(280, 356);
            this.treeView1.TabIndex = 0;
            this.treeView1.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterCheck);
            // 
            // treeView2
            // 
            this.treeView2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.treeView2.Location = new System.Drawing.Point(307, 12);
            this.treeView2.Name = "treeView2";
            this.treeView2.Size = new System.Drawing.Size(280, 356);
            this.treeView2.TabIndex = 0;
            this.treeView2.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView2_AfterSelect);
            // 
            // sure
            // 
            this.sure.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.sure.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.sure.Location = new System.Drawing.Point(426, 380);
            this.sure.Name = "sure";
            this.sure.Size = new System.Drawing.Size(72, 33);
            this.sure.TabIndex = 1;
            this.sure.Text = "確定";
            this.sure.UseVisualStyleBackColor = true;
            this.sure.Click += new System.EventHandler(this.sure_Click);
            // 
            // cancel
            // 
            this.cancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cancel.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cancel.Location = new System.Drawing.Point(515, 380);
            this.cancel.Name = "cancel";
            this.cancel.Size = new System.Drawing.Size(72, 33);
            this.cancel.TabIndex = 1;
            this.cancel.Text = "取消";
            this.cancel.UseVisualStyleBackColor = true;
            this.cancel.Click += new System.EventHandler(this.cancel_Click);
            // 
            // MoveViewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.formBody = new System.Windows.Forms.Panel();
            this.formGuide = new Sinotech_2025.Common.FormGuide();
            this.formBody.SuspendLayout();
            this.formBody.Size = new System.Drawing.Size(601, 425);
            this.formBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.formBody.BackColor = System.Drawing.Color.FromArgb(246, 249, 250);
            this.formGuide.Dock = System.Windows.Forms.DockStyle.Top;
            this.formGuide.Height = 132;
            this.formGuide.GuideTitle = "安排視圖上圖";
            this.formGuide.Steps = "操作步驟\r\n勾選視圖並選擇目標圖紙，再按「確定」。";
            this.formGuide.Reminder = "作業提醒\r\n已放置的視圖可能無法再次加入其他圖紙。";
            this.sure.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sure.UseVisualStyleBackColor = false;
            this.sure.BackColor = System.Drawing.Color.FromArgb(171, 49, 67);
            this.sure.ForeColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(601, 557);
            this.formBody.Controls.Add(this.cancel);
            this.formBody.Controls.Add(this.sure);
            this.formBody.Controls.Add(this.treeView2);
            this.formBody.Controls.Add(this.treeView1);
            this.Controls.Add(this.formBody);
            this.Controls.Add(this.formGuide);
            this.formBody.ResumeLayout(false);
            this.formBody.PerformLayout();
            this.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(617, 596);
            this.Name = "MoveViewForm";
            this.Text = "視圖搬移";
            this.Resize += new System.EventHandler(this.MoveViewForm_Resize);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.TreeView treeView2;
        private System.Windows.Forms.Button sure;
        private System.Windows.Forms.Button cancel;
    }
}