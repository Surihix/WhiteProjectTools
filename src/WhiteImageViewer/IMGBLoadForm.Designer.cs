namespace WhiteProjectTools.WhiteImageViewer
{
    partial class IMGBLoadForm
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
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IMGBLoadForm));
            FormatLabel = new Label();
            FormatComboBox = new ComboBox();
            TypeLabel = new Label();
            TypeComboBox = new ComboBox();
            OkBtn = new Button();
            WidthNumUpDown = new NumericUpDown();
            HeightNumUpDown = new NumericUpDown();
            WidthLabel = new Label();
            HeightLabel = new Label();
            PlatformComboBox = new ComboBox();
            PlatformLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)WidthNumUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)HeightNumUpDown).BeginInit();
            SuspendLayout();
            // 
            // FormatLabel
            // 
            FormatLabel.AutoSize = true;
            FormatLabel.Location = new Point(12, 62);
            FormatLabel.Name = "FormatLabel";
            FormatLabel.Size = new Size(51, 15);
            FormatLabel.TabIndex = 0;
            FormatLabel.Text = "Format :";
            // 
            // FormatComboBox
            // 
            FormatComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            FormatComboBox.FormattingEnabled = true;
            FormatComboBox.Items.AddRange(new object[] { "DXT1", "DXT3", "DXT5", "R8G8B8A8", "R8" });
            FormatComboBox.Location = new Point(12, 80);
            FormatComboBox.Name = "FormatComboBox";
            FormatComboBox.Size = new Size(121, 23);
            FormatComboBox.TabIndex = 1;
            // 
            // TypeLabel
            // 
            TypeLabel.AutoSize = true;
            TypeLabel.Location = new Point(12, 115);
            TypeLabel.Name = "TypeLabel";
            TypeLabel.Size = new Size(38, 15);
            TypeLabel.TabIndex = 2;
            TypeLabel.Text = "Type :";
            // 
            // TypeComboBox
            // 
            TypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            TypeComboBox.FormattingEnabled = true;
            TypeComboBox.Items.AddRange(new object[] { "Classic", "Classic_Swizzled" });
            TypeComboBox.Location = new Point(12, 133);
            TypeComboBox.Name = "TypeComboBox";
            TypeComboBox.Size = new Size(121, 23);
            TypeComboBox.TabIndex = 3;
            // 
            // OkBtn
            // 
            OkBtn.Location = new Point(222, 89);
            OkBtn.Name = "OkBtn";
            OkBtn.Size = new Size(105, 43);
            OkBtn.TabIndex = 4;
            OkBtn.Text = "OK";
            OkBtn.UseVisualStyleBackColor = true;
            OkBtn.Click += OkBtn_Click;
            // 
            // WidthNumUpDown
            // 
            WidthNumUpDown.Location = new Point(178, 27);
            WidthNumUpDown.Maximum = new decimal(new int[] { 4096, 0, 0, 0 });
            WidthNumUpDown.Name = "WidthNumUpDown";
            WidthNumUpDown.Size = new Size(85, 23);
            WidthNumUpDown.TabIndex = 5;
            // 
            // HeightNumUpDown
            // 
            HeightNumUpDown.Location = new Point(286, 27);
            HeightNumUpDown.Maximum = new decimal(new int[] { 4096, 0, 0, 0 });
            HeightNumUpDown.Name = "HeightNumUpDown";
            HeightNumUpDown.Size = new Size(85, 23);
            HeightNumUpDown.TabIndex = 6;
            // 
            // WidthLabel
            // 
            WidthLabel.AutoSize = true;
            WidthLabel.Location = new Point(178, 9);
            WidthLabel.Name = "WidthLabel";
            WidthLabel.Size = new Size(45, 15);
            WidthLabel.TabIndex = 7;
            WidthLabel.Text = "Width :";
            // 
            // HeightLabel
            // 
            HeightLabel.AutoSize = true;
            HeightLabel.Location = new Point(286, 9);
            HeightLabel.Name = "HeightLabel";
            HeightLabel.Size = new Size(49, 15);
            HeightLabel.TabIndex = 8;
            HeightLabel.Text = "Height :";
            // 
            // PlatformComboBox
            // 
            PlatformComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            PlatformComboBox.FormattingEnabled = true;
            PlatformComboBox.Items.AddRange(new object[] { "win32", "ps3", "x360" });
            PlatformComboBox.Location = new Point(12, 27);
            PlatformComboBox.Name = "PlatformComboBox";
            PlatformComboBox.Size = new Size(121, 23);
            PlatformComboBox.TabIndex = 11;
            // 
            // PlatformLabel
            // 
            PlatformLabel.AutoSize = true;
            PlatformLabel.Location = new Point(12, 9);
            PlatformLabel.Name = "PlatformLabel";
            PlatformLabel.Size = new Size(59, 15);
            PlatformLabel.TabIndex = 10;
            PlatformLabel.Text = "Platform :";
            // 
            // IMGBLoadForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(421, 173);
            Controls.Add(PlatformComboBox);
            Controls.Add(PlatformLabel);
            Controls.Add(HeightLabel);
            Controls.Add(WidthLabel);
            Controls.Add(HeightNumUpDown);
            Controls.Add(WidthNumUpDown);
            Controls.Add(OkBtn);
            Controls.Add(TypeComboBox);
            Controls.Add(TypeLabel);
            Controls.Add(FormatComboBox);
            Controls.Add(FormatLabel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "IMGBLoadForm";
            Text = "IMGB Load Options";
            FormClosing += IMGBLoadForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)WidthNumUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)HeightNumUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label FormatLabel;
        private ComboBox FormatComboBox;
        private Label TypeLabel;
        private ComboBox TypeComboBox;
        private Button OkBtn;
        private NumericUpDown WidthNumUpDown;
        private NumericUpDown HeightNumUpDown;
        private Label WidthLabel;
        private Label HeightLabel;
        private ComboBox PlatformComboBox;
        private Label PlatformLabel;
    }
}