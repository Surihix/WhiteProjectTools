namespace WhiteProjectTools.WhitePackTool
{
    partial class CoreForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CoreForm));
            DirTxtBox = new TextBox();
            DirSelectLabel = new Label();
            BrowseDirBtn = new Button();
            AutoOrderRadioBtn = new RadioButton();
            JsonTxtOrderRadioBtn = new RadioButton();
            PackOrderGrpBox = new GroupBox();
            CreatePackBtn = new Button();
            StatusStrip = new StatusStrip();
            StatusLabel = new ToolStripStatusLabel();
            PackTypeComboBox = new ComboBox();
            PackTypeLabel = new Label();
            PackOrderGrpBox.SuspendLayout();
            StatusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // DirTxtBox
            // 
            DirTxtBox.Location = new Point(12, 36);
            DirTxtBox.Name = "DirTxtBox";
            DirTxtBox.Size = new Size(445, 23);
            DirTxtBox.TabIndex = 0;
            // 
            // DirSelectLabel
            // 
            DirSelectLabel.AutoSize = true;
            DirSelectLabel.Location = new Point(12, 18);
            DirSelectLabel.Name = "DirSelectLabel";
            DirSelectLabel.Size = new Size(94, 15);
            DirSelectLabel.TabIndex = 1;
            DirSelectLabel.Text = "Select directory :";
            // 
            // BrowseDirBtn
            // 
            BrowseDirBtn.Location = new Point(463, 35);
            BrowseDirBtn.Name = "BrowseDirBtn";
            BrowseDirBtn.Size = new Size(75, 23);
            BrowseDirBtn.TabIndex = 2;
            BrowseDirBtn.Text = "Browse...";
            BrowseDirBtn.UseVisualStyleBackColor = true;
            BrowseDirBtn.Click += BrowseDirBtn_Click;
            // 
            // AutoOrderRadioBtn
            // 
            AutoOrderRadioBtn.AutoSize = true;
            AutoOrderRadioBtn.Checked = true;
            AutoOrderRadioBtn.Location = new Point(6, 22);
            AutoOrderRadioBtn.Name = "AutoOrderRadioBtn";
            AutoOrderRadioBtn.Size = new Size(82, 19);
            AutoOrderRadioBtn.TabIndex = 0;
            AutoOrderRadioBtn.TabStop = true;
            AutoOrderRadioBtn.Text = "Auto order";
            AutoOrderRadioBtn.UseVisualStyleBackColor = true;
            // 
            // JsonTxtOrderRadioBtn
            // 
            JsonTxtOrderRadioBtn.AutoSize = true;
            JsonTxtOrderRadioBtn.Location = new Point(6, 47);
            JsonTxtOrderRadioBtn.Name = "JsonTxtOrderRadioBtn";
            JsonTxtOrderRadioBtn.Size = new Size(167, 19);
            JsonTxtOrderRadioBtn.TabIndex = 1;
            JsonTxtOrderRadioBtn.Text = "Use order from JSON / TXT";
            JsonTxtOrderRadioBtn.UseVisualStyleBackColor = true;
            // 
            // PackOrderGrpBox
            // 
            PackOrderGrpBox.Controls.Add(AutoOrderRadioBtn);
            PackOrderGrpBox.Controls.Add(JsonTxtOrderRadioBtn);
            PackOrderGrpBox.Location = new Point(336, 74);
            PackOrderGrpBox.Name = "PackOrderGrpBox";
            PackOrderGrpBox.Size = new Size(200, 78);
            PackOrderGrpBox.TabIndex = 2;
            PackOrderGrpBox.TabStop = false;
            PackOrderGrpBox.Text = "Pack Order :";
            // 
            // CreatePackBtn
            // 
            CreatePackBtn.Location = new Point(208, 175);
            CreatePackBtn.Name = "CreatePackBtn";
            CreatePackBtn.Size = new Size(132, 41);
            CreatePackBtn.TabIndex = 3;
            CreatePackBtn.Text = "Create Pack";
            CreatePackBtn.UseVisualStyleBackColor = true;
            CreatePackBtn.Click += CreatePackBtn_Click;
            // 
            // StatusStrip
            // 
            StatusStrip.Items.AddRange(new ToolStripItem[] { StatusLabel });
            StatusStrip.Location = new Point(0, 236);
            StatusStrip.Name = "StatusStrip";
            StatusStrip.Size = new Size(548, 22);
            StatusStrip.SizingGrip = false;
            StatusStrip.TabIndex = 5;
            StatusStrip.Text = "statusStrip1";
            // 
            // StatusLabel
            // 
            StatusLabel.Name = "StatusLabel";
            StatusLabel.Size = new Size(88, 17);
            StatusLabel.Text = "Tool Launched!";
            // 
            // PackTypeComboBox
            // 
            PackTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            PackTypeComboBox.FormattingEnabled = true;
            PackTypeComboBox.Items.AddRange(new object[] { ".bin", ".xfv", ".xgr", ".xwb", ".xwp", ".wpd", ".wpk" });
            PackTypeComboBox.Location = new Point(12, 92);
            PackTypeComboBox.Name = "PackTypeComboBox";
            PackTypeComboBox.Size = new Size(83, 23);
            PackTypeComboBox.TabIndex = 6;
            // 
            // PackTypeLabel
            // 
            PackTypeLabel.AutoSize = true;
            PackTypeLabel.Location = new Point(12, 74);
            PackTypeLabel.Name = "PackTypeLabel";
            PackTypeLabel.Size = new Size(66, 15);
            PackTypeLabel.TabIndex = 7;
            PackTypeLabel.Text = "Pack Type :";
            // 
            // CoreForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(548, 258);
            Controls.Add(PackTypeLabel);
            Controls.Add(PackTypeComboBox);
            Controls.Add(StatusStrip);
            Controls.Add(CreatePackBtn);
            Controls.Add(PackOrderGrpBox);
            Controls.Add(BrowseDirBtn);
            Controls.Add(DirSelectLabel);
            Controls.Add(DirTxtBox);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "CoreForm";
            Text = "WhitePackTool";
            PackOrderGrpBox.ResumeLayout(false);
            PackOrderGrpBox.PerformLayout();
            StatusStrip.ResumeLayout(false);
            StatusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox DirTxtBox;
        private Label DirSelectLabel;
        private Button BrowseDirBtn;
        private RadioButton JsonTxtOrderRadioBtn;
        private RadioButton AutoOrderRadioBtn;
        private GroupBox PackOrderGrpBox;
        private Button CreatePackBtn;
        private StatusStrip StatusStrip;
        private ToolStripStatusLabel StatusLabel;
        private ComboBox PackTypeComboBox;
        private Label PackTypeLabel;
    }
}
