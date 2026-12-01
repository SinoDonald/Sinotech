namespace Sinotech_2025.CreateModel
{
    partial class ColNamesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ColNamesForm));
            this.columnsCB = new System.Windows.Forms.ComboBox();
            this.sureBtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cancelBtn = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // columnsCB
            // 
            this.columnsCB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.columnsCB.FormattingEnabled = true;
            this.columnsCB.Location = new System.Drawing.Point(43, 42);
            this.columnsCB.Margin = new System.Windows.Forms.Padding(4);
            this.columnsCB.Name = "columnsCB";
            this.columnsCB.Size = new System.Drawing.Size(160, 25);
            this.columnsCB.TabIndex = 0;
            // 
            // sureBtn
            // 
            this.sureBtn.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.sureBtn.Location = new System.Drawing.Point(26, 145);
            this.sureBtn.Name = "sureBtn";
            this.sureBtn.Size = new System.Drawing.Size(75, 34);
            this.sureBtn.TabIndex = 1;
            this.sureBtn.Text = "確定";
            this.sureBtn.UseVisualStyleBackColor = true;
            this.sureBtn.Click += new System.EventHandler(this.sureBtn_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(52, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(138, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "請選擇要放置的柱類型";
            // 
            // cancelBtn
            // 
            this.cancelBtn.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cancelBtn.Location = new System.Drawing.Point(145, 145);
            this.cancelBtn.Name = "cancelBtn";
            this.cancelBtn.Size = new System.Drawing.Size(75, 34);
            this.cancelBtn.TabIndex = 1;
            this.cancelBtn.Text = "取消";
            this.cancelBtn.UseVisualStyleBackColor = true;
            this.cancelBtn.Click += new System.EventHandler(this.cancelBtn_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(95, 191);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(146, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "www.sinotech.com.tw";
            this.label2.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // ColNamesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.formBody = new System.Windows.Forms.Panel();
            this.formGuide = new Sinotech_2025.Common.FormGuide();
            this.formBody.SuspendLayout();
            this.formBody.Size = new System.Drawing.Size(244, 215);
            this.formBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.formBody.BackColor = System.Drawing.Color.FromArgb(246, 249, 250);
            this.formGuide.Dock = System.Windows.Forms.DockStyle.Top;
            this.formGuide.Height = 132;
            this.formGuide.GuideTitle = "選擇放置柱型";
            this.formGuide.Steps = "操作步驟\r\n從清單選取柱類型，再按「確定」繼續放置。";
            this.formGuide.Reminder = "作業提醒\r\n請核對柱型與尺寸是否符合本次圖面。";
            this.sureBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sureBtn.UseVisualStyleBackColor = false;
            this.sureBtn.BackColor = System.Drawing.Color.FromArgb(171, 49, 67);
            this.sureBtn.ForeColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(540, 372);
            this.formBody.Controls.Add(this.label2);
            this.formBody.Controls.Add(this.label1);
            this.formBody.Controls.Add(this.cancelBtn);
            this.formBody.Controls.Add(this.sureBtn);
            this.formBody.Controls.Add(this.columnsCB);
            this.Controls.Add(this.formBody);
            this.Controls.Add(this.formGuide);
            this.formBody.ResumeLayout(false);
            this.formBody.PerformLayout();
            this.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ColNamesForm";
            this.Text = "自動翻柱";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox columnsCB;
        private System.Windows.Forms.Button sureBtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button cancelBtn;
        private System.Windows.Forms.Label label2;
    }
}