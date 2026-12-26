namespace WhiteProjectTools.WhiteImageViewer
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CoreForm));
            StatusStrip = new StatusStrip();
            StatusStripLabel = new ToolStripStatusLabel();
            DimensionStatusLabel = new ToolStripStatusLabel();
            MipsStatusLabel = new ToolStripStatusLabel();
            FormatStatusLabel = new ToolStripStatusLabel();
            TypeStatusLabel = new ToolStripStatusLabel();
            MenuStrip = new MenuStrip();
            FileToolStripMenuItem = new ToolStripMenuItem();
            OpenBINIMGBOption = new ToolStripMenuItem();
            OpenTXBIMGBOption = new ToolStripMenuItem();
            OpenVTEXIMGBOption = new ToolStripMenuItem();
            OpenTRBIMGBoption = new ToolStripMenuItem();
            OpenXGRIMGBOption = new ToolStripMenuItem();
            OpenXFVIMGBOption = new ToolStripMenuItem();
            OpenXWBIMGBOption = new ToolStripMenuItem();
            OpenIMGBOption = new ToolStripMenuItem();
            ClearViewerOption = new ToolStripMenuItem();
            PreviewLabel = new Label();
            ImgPanel = new Panel();
            ImgBox = new PictureBox();
            PrevFaceBtn = new Button();
            NextFaceBtn = new Button();
            FaceIndexLabel = new Label();
            FaceTotalLabel = new Label();
            FaceIndexTxtLabel = new Label();
            FaceCtrlGrpBox = new GroupBox();
            NameLabel = new Label();
            GroupLabel = new Label();
            ImgBoxMenuStrip = new ContextMenuStrip(components);
            SaveImgAsOption = new ToolStripMenuItem();
            ImgViewerProgressBar = new ProgressBar();
            ImgListBox = new ListBox();
            ImgLabel = new Label();
            ImgGroupTxtBox = new TextBox();
            ImgNameTxtBox = new TextBox();
            StatusStrip.SuspendLayout();
            MenuStrip.SuspendLayout();
            ImgPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ImgBox).BeginInit();
            FaceCtrlGrpBox.SuspendLayout();
            ImgBoxMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // StatusStrip
            // 
            StatusStrip.Items.AddRange(new ToolStripItem[] { StatusStripLabel, DimensionStatusLabel, MipsStatusLabel, FormatStatusLabel, TypeStatusLabel });
            StatusStrip.Location = new Point(0, 852);
            StatusStrip.Name = "StatusStrip";
            StatusStrip.Size = new Size(1183, 24);
            StatusStrip.SizingGrip = false;
            StatusStrip.TabIndex = 5;
            StatusStrip.Text = "statusStrip1";
            // 
            // StatusStripLabel
            // 
            StatusStripLabel.BorderSides = ToolStripStatusLabelBorderSides.Right;
            StatusStripLabel.BorderStyle = Border3DStyle.Etched;
            StatusStripLabel.Name = "StatusStripLabel";
            StatusStripLabel.Size = new Size(49, 19);
            StatusStripLabel.Text = "Status: ";
            // 
            // DimensionStatusLabel
            // 
            DimensionStatusLabel.BorderSides = ToolStripStatusLabelBorderSides.Right;
            DimensionStatusLabel.BorderStyle = Border3DStyle.Etched;
            DimensionStatusLabel.Name = "DimensionStatusLabel";
            DimensionStatusLabel.Size = new Size(279, 19);
            DimensionStatusLabel.Spring = true;
            DimensionStatusLabel.Text = "W x H : 0 x 0";
            DimensionStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MipsStatusLabel
            // 
            MipsStatusLabel.BorderSides = ToolStripStatusLabelBorderSides.Right;
            MipsStatusLabel.BorderStyle = Border3DStyle.Etched;
            MipsStatusLabel.Name = "MipsStatusLabel";
            MipsStatusLabel.Size = new Size(279, 19);
            MipsStatusLabel.Spring = true;
            MipsStatusLabel.Text = "Mips : 0";
            MipsStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormatStatusLabel
            // 
            FormatStatusLabel.BorderSides = ToolStripStatusLabelBorderSides.Right;
            FormatStatusLabel.BorderStyle = Border3DStyle.Etched;
            FormatStatusLabel.Name = "FormatStatusLabel";
            FormatStatusLabel.Size = new Size(279, 19);
            FormatStatusLabel.Spring = true;
            FormatStatusLabel.Text = "Format :";
            FormatStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // TypeStatusLabel
            // 
            TypeStatusLabel.Name = "TypeStatusLabel";
            TypeStatusLabel.Size = new Size(279, 19);
            TypeStatusLabel.Spring = true;
            TypeStatusLabel.Text = "Type :";
            TypeStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MenuStrip
            // 
            MenuStrip.Items.AddRange(new ToolStripItem[] { FileToolStripMenuItem });
            MenuStrip.Location = new Point(0, 0);
            MenuStrip.Name = "MenuStrip";
            MenuStrip.Size = new Size(1183, 24);
            MenuStrip.TabIndex = 0;
            MenuStrip.Text = "menuStrip1";
            // 
            // FileToolStripMenuItem
            // 
            FileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { OpenBINIMGBOption, OpenTXBIMGBOption, OpenVTEXIMGBOption, OpenTRBIMGBoption, OpenXGRIMGBOption, OpenXFVIMGBOption, OpenXWBIMGBOption, OpenIMGBOption, ClearViewerOption });
            FileToolStripMenuItem.Name = "FileToolStripMenuItem";
            FileToolStripMenuItem.Size = new Size(37, 20);
            FileToolStripMenuItem.Text = "File";
            // 
            // OpenBINIMGBOption
            // 
            OpenBINIMGBOption.Name = "OpenBINIMGBOption";
            OpenBINIMGBOption.Size = new Size(205, 22);
            OpenBINIMGBOption.Text = "Open BIN_IMGB...";
            OpenBINIMGBOption.Click += OpenBINIMGBOption_Click;
            // 
            // OpenTXBIMGBOption
            // 
            OpenTXBIMGBOption.Name = "OpenTXBIMGBOption";
            OpenTXBIMGBOption.Size = new Size(205, 22);
            OpenTXBIMGBOption.Text = "Open TXB/TXBH_IMGB...";
            OpenTXBIMGBOption.Click += OpenTXBIMGBOption_Click;
            // 
            // OpenVTEXIMGBOption
            // 
            OpenVTEXIMGBOption.Name = "OpenVTEXIMGBOption";
            OpenVTEXIMGBOption.Size = new Size(205, 22);
            OpenVTEXIMGBOption.Text = "Open VTEX_IMGB...";
            OpenVTEXIMGBOption.Click += OpenVTEXIMGBOption_Click;
            // 
            // OpenTRBIMGBoption
            // 
            OpenTRBIMGBoption.Name = "OpenTRBIMGBoption";
            OpenTRBIMGBoption.Size = new Size(205, 22);
            OpenTRBIMGBoption.Text = "Open TRB_IMGB...";
            OpenTRBIMGBoption.Click += OpenTRBIMGBoption_Click;
            // 
            // OpenXGRIMGBOption
            // 
            OpenXGRIMGBOption.Name = "OpenXGRIMGBOption";
            OpenXGRIMGBOption.Size = new Size(205, 22);
            OpenXGRIMGBOption.Text = "Open XGR_IMGB...";
            OpenXGRIMGBOption.Click += OpenXGRIMGBOption_Click;
            // 
            // OpenXFVIMGBOption
            // 
            OpenXFVIMGBOption.Name = "OpenXFVIMGBOption";
            OpenXFVIMGBOption.Size = new Size(205, 22);
            OpenXFVIMGBOption.Text = "Open XFV_IMGB...";
            OpenXFVIMGBOption.Click += OpenXFVIMGBOption_Click;
            // 
            // OpenXWBIMGBOption
            // 
            OpenXWBIMGBOption.Name = "OpenXWBIMGBOption";
            OpenXWBIMGBOption.Size = new Size(205, 22);
            OpenXWBIMGBOption.Text = "Open XWB_IMGB...";
            OpenXWBIMGBOption.Click += OpenXWBIMGBOption_Click;
            // 
            // OpenIMGBOption
            // 
            OpenIMGBOption.Name = "OpenIMGBOption";
            OpenIMGBOption.Size = new Size(205, 22);
            OpenIMGBOption.Text = "Open IMGB...";
            OpenIMGBOption.Click += OpenIMGBOption_Click;
            // 
            // ClearViewerOption
            // 
            ClearViewerOption.Name = "ClearViewerOption";
            ClearViewerOption.Size = new Size(205, 22);
            ClearViewerOption.Text = "Clear Viewer";
            ClearViewerOption.Click += ClearViewerOption_Click;
            // 
            // PreviewLabel
            // 
            PreviewLabel.AutoSize = true;
            PreviewLabel.Location = new Point(12, 51);
            PreviewLabel.Name = "PreviewLabel";
            PreviewLabel.Size = new Size(54, 15);
            PreviewLabel.TabIndex = 1;
            PreviewLabel.Text = "Preview :";
            // 
            // ImgPanel
            // 
            ImgPanel.Controls.Add(ImgBox);
            ImgPanel.Location = new Point(12, 69);
            ImgPanel.Name = "ImgPanel";
            ImgPanel.Size = new Size(916, 729);
            ImgPanel.TabIndex = 2;
            // 
            // ImgBox
            // 
            ImgBox.BackColor = SystemColors.ControlLight;
            ImgBox.Dock = DockStyle.Fill;
            ImgBox.Location = new Point(0, 0);
            ImgBox.Name = "ImgBox";
            ImgBox.Size = new Size(916, 729);
            ImgBox.TabIndex = 0;
            ImgBox.TabStop = false;
            // 
            // PrevFaceBtn
            // 
            PrevFaceBtn.Enabled = false;
            PrevFaceBtn.Location = new Point(17, 45);
            PrevFaceBtn.Name = "PrevFaceBtn";
            PrevFaceBtn.Size = new Size(56, 29);
            PrevFaceBtn.TabIndex = 4;
            PrevFaceBtn.Text = "<<";
            PrevFaceBtn.UseVisualStyleBackColor = true;
            PrevFaceBtn.Click += PrevFaceBtn_Click;
            // 
            // NextFaceBtn
            // 
            NextFaceBtn.Enabled = false;
            NextFaceBtn.Location = new Point(156, 46);
            NextFaceBtn.Name = "NextFaceBtn";
            NextFaceBtn.Size = new Size(56, 29);
            NextFaceBtn.TabIndex = 5;
            NextFaceBtn.Text = ">>";
            NextFaceBtn.UseVisualStyleBackColor = true;
            NextFaceBtn.Click += NextFaceBtn_Click;
            // 
            // FaceIndexLabel
            // 
            FaceIndexLabel.AutoSize = true;
            FaceIndexLabel.Location = new Point(95, 52);
            FaceIndexLabel.Name = "FaceIndexLabel";
            FaceIndexLabel.Size = new Size(13, 15);
            FaceIndexLabel.TabIndex = 6;
            FaceIndexLabel.Text = "0";
            // 
            // FaceTotalLabel
            // 
            FaceTotalLabel.AutoSize = true;
            FaceTotalLabel.Location = new Point(111, 52);
            FaceTotalLabel.Name = "FaceTotalLabel";
            FaceTotalLabel.Size = new Size(21, 15);
            FaceTotalLabel.TabIndex = 7;
            FaceTotalLabel.Text = "/ 0";
            // 
            // FaceIndexTxtLabel
            // 
            FaceIndexTxtLabel.AutoSize = true;
            FaceIndexTxtLabel.Location = new Point(83, 28);
            FaceIndexTxtLabel.Name = "FaceIndexTxtLabel";
            FaceIndexTxtLabel.Size = new Size(62, 15);
            FaceIndexTxtLabel.TabIndex = 8;
            FaceIndexTxtLabel.Text = "Face Index";
            // 
            // FaceCtrlGrpBox
            // 
            FaceCtrlGrpBox.Controls.Add(NextFaceBtn);
            FaceCtrlGrpBox.Controls.Add(PrevFaceBtn);
            FaceCtrlGrpBox.Controls.Add(FaceTotalLabel);
            FaceCtrlGrpBox.Controls.Add(FaceIndexLabel);
            FaceCtrlGrpBox.Controls.Add(FaceIndexTxtLabel);
            FaceCtrlGrpBox.Location = new Point(942, 704);
            FaceCtrlGrpBox.Name = "FaceCtrlGrpBox";
            FaceCtrlGrpBox.Size = new Size(229, 94);
            FaceCtrlGrpBox.TabIndex = 4;
            FaceCtrlGrpBox.TabStop = false;
            FaceCtrlGrpBox.Text = "Face Control :";
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Location = new Point(942, 638);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(45, 15);
            NameLabel.TabIndex = 8;
            NameLabel.Text = "Name :";
            // 
            // GroupLabel
            // 
            GroupLabel.AutoSize = true;
            GroupLabel.Location = new Point(942, 51);
            GroupLabel.Name = "GroupLabel";
            GroupLabel.Size = new Size(46, 15);
            GroupLabel.TabIndex = 9;
            GroupLabel.Text = "Group :";
            // 
            // ImgBoxMenuStrip
            // 
            ImgBoxMenuStrip.Items.AddRange(new ToolStripItem[] { SaveImgAsOption });
            ImgBoxMenuStrip.Name = "ImgBoxMenuStrip";
            ImgBoxMenuStrip.Size = new Size(160, 26);
            // 
            // SaveImgAsOption
            // 
            SaveImgAsOption.Name = "SaveImgAsOption";
            SaveImgAsOption.Size = new Size(159, 22);
            SaveImgAsOption.Text = "Save Image As...";
            SaveImgAsOption.Click += SaveImgAsOption_Click;
            // 
            // ImgViewerProgressBar
            // 
            ImgViewerProgressBar.Location = new Point(12, 813);
            ImgViewerProgressBar.MarqueeAnimationSpeed = 5;
            ImgViewerProgressBar.Name = "ImgViewerProgressBar";
            ImgViewerProgressBar.Size = new Size(1159, 23);
            ImgViewerProgressBar.TabIndex = 10;
            // 
            // ImgListBox
            // 
            ImgListBox.FormattingEnabled = true;
            ImgListBox.ItemHeight = 15;
            ImgListBox.Location = new Point(942, 181);
            ImgListBox.Name = "ImgListBox";
            ImgListBox.Size = new Size(229, 349);
            ImgListBox.TabIndex = 11;
            ImgListBox.SelectedIndexChanged += ImgListBox_SelectedIndexChanged;
            // 
            // ImgLabel
            // 
            ImgLabel.AutoSize = true;
            ImgLabel.Location = new Point(942, 163);
            ImgLabel.Name = "ImgLabel";
            ImgLabel.Size = new Size(51, 15);
            ImgLabel.TabIndex = 12;
            ImgLabel.Text = "Images :";
            // 
            // ImgGroupTxtBox
            // 
            ImgGroupTxtBox.Location = new Point(943, 69);
            ImgGroupTxtBox.Name = "ImgGroupTxtBox";
            ImgGroupTxtBox.ReadOnly = true;
            ImgGroupTxtBox.Size = new Size(228, 23);
            ImgGroupTxtBox.TabIndex = 13;
            // 
            // ImgNameTxtBox
            // 
            ImgNameTxtBox.Location = new Point(942, 656);
            ImgNameTxtBox.Name = "ImgNameTxtBox";
            ImgNameTxtBox.ReadOnly = true;
            ImgNameTxtBox.Size = new Size(229, 23);
            ImgNameTxtBox.TabIndex = 14;
            // 
            // CoreForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1183, 876);
            Controls.Add(ImgNameTxtBox);
            Controls.Add(ImgGroupTxtBox);
            Controls.Add(ImgLabel);
            Controls.Add(ImgListBox);
            Controls.Add(ImgViewerProgressBar);
            Controls.Add(GroupLabel);
            Controls.Add(NameLabel);
            Controls.Add(FaceCtrlGrpBox);
            Controls.Add(ImgPanel);
            Controls.Add(PreviewLabel);
            Controls.Add(StatusStrip);
            Controls.Add(MenuStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = MenuStrip;
            MaximizeBox = false;
            Name = "CoreForm";
            Text = "WhiteImageViewer";
            FormClosing += CoreForm_FormClosing;
            StatusStrip.ResumeLayout(false);
            StatusStrip.PerformLayout();
            MenuStrip.ResumeLayout(false);
            MenuStrip.PerformLayout();
            ImgPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ImgBox).EndInit();
            FaceCtrlGrpBox.ResumeLayout(false);
            FaceCtrlGrpBox.PerformLayout();
            ImgBoxMenuStrip.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip StatusStrip;
        private MenuStrip MenuStrip;
        private ToolStripMenuItem FileToolStripMenuItem;
        private ToolStripMenuItem OpenTRBIMGBoption;
        private ToolStripMenuItem OpenXGRIMGBOption;
        private ToolStripStatusLabel StatusStripLabel;
        private ToolStripMenuItem OpenTXBIMGBOption;
        private Label PreviewLabel;
        private Panel ImgPanel;
        private Button PrevFaceBtn;
        private Button NextFaceBtn;
        private Label FaceIndexLabel;
        private Label FaceTotalLabel;
        private Label FaceIndexTxtLabel;
        private GroupBox FaceCtrlGrpBox;
        private PictureBox ImgBox;
        private ToolStripStatusLabel DimensionStatusLabel;
        private ToolStripStatusLabel MipsStatusLabel;
        private ToolStripStatusLabel FormatStatusLabel;
        private ToolStripStatusLabel TypeStatusLabel;
        private ToolStripMenuItem ClearViewerOption;
        private ToolStripMenuItem OpenVTEXIMGBOption;
        private ToolStripMenuItem OpenXFVIMGBOption;
        private Label NameLabel;
        private Label GroupLabel;
        private ContextMenuStrip ImgBoxMenuStrip;
        private ToolStripMenuItem SaveImgAsOption;
        private ProgressBar ImgViewerProgressBar;
        private ListBox ImgListBox;
        private Label ImgLabel;
        private TextBox ImgGroupTxtBox;
        private TextBox ImgNameTxtBox;
        private ToolStripMenuItem OpenIMGBOption;
        private ToolStripMenuItem OpenBINIMGBOption;
        private ToolStripMenuItem OpenXWBIMGBOption;
    }
}
