namespace WhiteProjectTools.WhiteFilelistManager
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
            GameGrpBox = new GroupBox();
            XIIILRRadioBtn = new RadioButton();
            XIII2RadioBtn = new RadioButton();
            XIIIRadioBtn = new RadioButton();
            CoreTabControl = new TabControl();
            FilelistToolsTabPage = new TabPage();
            UnpkFilelistTxtBtn = new Button();
            UnpkFilelistJsonBtn = new Button();
            ViewerLabel = new Label();
            ClearViewerBtn = new Button();
            RpkFilelistTxtBtn = new Button();
            RpkFilelistJsonBtn = new Button();
            LoadFilelistBtn = new Button();
            FilelistTreeView = new TreeView();
            NodeIconList = new ImageList(components);
            PathGenToolsTabPage = new TabPage();
            PathGenToolsTabControl = new TabControl();
            SingleModeTabPage = new TabPage();
            FileIDLabel = new Label();
            FileIDNumUpDown = new NumericUpDown();
            ClearOutputBtn = new Button();
            PathInfoLabel = new Label();
            VirtualPathLabel = new Label();
            OutputLabel = new Label();
            OutputTxtBox = new TextBox();
            GenTxtDataBtn = new Button();
            GenJsonDataBtn = new Button();
            VirtualPathTxtBox = new TextBox();
            BatchModeTabPage = new TabPage();
            PatchToFilelistBtn = new Button();
            GenTxtDirBtn = new Button();
            GenFilelistBtn = new Button();
            GenJsonDirBtn = new Button();
            AppStatusStrip = new StatusStrip();
            AppStatusLabel = new ToolStripStatusLabel();
            FilelistManagerProgressBar = new ProgressBar();
            FilelistTreeViewMenuStrip = new ContextMenuStrip(components);
            CopyPathOption = new ToolStripMenuItem();
            GameGrpBox.SuspendLayout();
            CoreTabControl.SuspendLayout();
            FilelistToolsTabPage.SuspendLayout();
            PathGenToolsTabPage.SuspendLayout();
            PathGenToolsTabControl.SuspendLayout();
            SingleModeTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)FileIDNumUpDown).BeginInit();
            BatchModeTabPage.SuspendLayout();
            AppStatusStrip.SuspendLayout();
            FilelistTreeViewMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // GameGrpBox
            // 
            GameGrpBox.Controls.Add(XIIILRRadioBtn);
            GameGrpBox.Controls.Add(XIII2RadioBtn);
            GameGrpBox.Controls.Add(XIIIRadioBtn);
            GameGrpBox.Location = new Point(16, 24);
            GameGrpBox.Name = "GameGrpBox";
            GameGrpBox.Size = new Size(176, 51);
            GameGrpBox.TabIndex = 0;
            GameGrpBox.TabStop = false;
            GameGrpBox.Text = "Select Game :";
            // 
            // XIIILRRadioBtn
            // 
            XIIILRRadioBtn.AutoSize = true;
            XIIILRRadioBtn.Location = new Point(113, 21);
            XIIILRRadioBtn.Name = "XIIILRRadioBtn";
            XIIILRRadioBtn.Size = new Size(59, 19);
            XIIILRRadioBtn.TabIndex = 2;
            XIIILRRadioBtn.TabStop = true;
            XIIILRRadioBtn.Text = "XIII-LR";
            XIIILRRadioBtn.UseVisualStyleBackColor = true;
            // 
            // XIII2RadioBtn
            // 
            XIII2RadioBtn.AutoSize = true;
            XIII2RadioBtn.Location = new Point(55, 21);
            XIII2RadioBtn.Name = "XIII2RadioBtn";
            XIII2RadioBtn.Size = new Size(52, 19);
            XIII2RadioBtn.TabIndex = 1;
            XIII2RadioBtn.TabStop = true;
            XIII2RadioBtn.Text = "XIII-2";
            XIII2RadioBtn.UseVisualStyleBackColor = true;
            // 
            // XIIIRadioBtn
            // 
            XIIIRadioBtn.AutoSize = true;
            XIIIRadioBtn.Checked = true;
            XIIIRadioBtn.Location = new Point(8, 21);
            XIIIRadioBtn.Name = "XIIIRadioBtn";
            XIIIRadioBtn.Size = new Size(41, 19);
            XIIIRadioBtn.TabIndex = 0;
            XIIIRadioBtn.TabStop = true;
            XIIIRadioBtn.Text = "XIII";
            XIIIRadioBtn.UseVisualStyleBackColor = true;
            // 
            // CoreTabControl
            // 
            CoreTabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CoreTabControl.Controls.Add(FilelistToolsTabPage);
            CoreTabControl.Controls.Add(PathGenToolsTabPage);
            CoreTabControl.Location = new Point(12, 99);
            CoreTabControl.Name = "CoreTabControl";
            CoreTabControl.SelectedIndex = 0;
            CoreTabControl.Size = new Size(937, 479);
            CoreTabControl.TabIndex = 1;
            // 
            // FilelistToolsTabPage
            // 
            FilelistToolsTabPage.Controls.Add(UnpkFilelistTxtBtn);
            FilelistToolsTabPage.Controls.Add(UnpkFilelistJsonBtn);
            FilelistToolsTabPage.Controls.Add(ViewerLabel);
            FilelistToolsTabPage.Controls.Add(ClearViewerBtn);
            FilelistToolsTabPage.Controls.Add(RpkFilelistTxtBtn);
            FilelistToolsTabPage.Controls.Add(RpkFilelistJsonBtn);
            FilelistToolsTabPage.Controls.Add(LoadFilelistBtn);
            FilelistToolsTabPage.Controls.Add(FilelistTreeView);
            FilelistToolsTabPage.Location = new Point(4, 24);
            FilelistToolsTabPage.Name = "FilelistToolsTabPage";
            FilelistToolsTabPage.Padding = new Padding(3);
            FilelistToolsTabPage.Size = new Size(929, 451);
            FilelistToolsTabPage.TabIndex = 0;
            FilelistToolsTabPage.Text = "Filelist tools";
            FilelistToolsTabPage.UseVisualStyleBackColor = true;
            // 
            // UnpkFilelistTxtBtn
            // 
            UnpkFilelistTxtBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            UnpkFilelistTxtBtn.Location = new Point(721, 256);
            UnpkFilelistTxtBtn.Name = "UnpkFilelistTxtBtn";
            UnpkFilelistTxtBtn.Size = new Size(178, 31);
            UnpkFilelistTxtBtn.TabIndex = 9;
            UnpkFilelistTxtBtn.Text = "Unpack Filelist to TXT";
            UnpkFilelistTxtBtn.UseVisualStyleBackColor = true;
            UnpkFilelistTxtBtn.Click += UnpkFilelistTxtBtn_Click;
            // 
            // UnpkFilelistJsonBtn
            // 
            UnpkFilelistJsonBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            UnpkFilelistJsonBtn.Location = new Point(721, 303);
            UnpkFilelistJsonBtn.Name = "UnpkFilelistJsonBtn";
            UnpkFilelistJsonBtn.Size = new Size(178, 31);
            UnpkFilelistJsonBtn.TabIndex = 8;
            UnpkFilelistJsonBtn.Text = "Unpack Filelist to JSON";
            UnpkFilelistJsonBtn.UseVisualStyleBackColor = true;
            UnpkFilelistJsonBtn.Click += UnpkFilelistJsonBtn_Click;
            // 
            // ViewerLabel
            // 
            ViewerLabel.AutoSize = true;
            ViewerLabel.Location = new Point(24, 20);
            ViewerLabel.Name = "ViewerLabel";
            ViewerLabel.Size = new Size(48, 15);
            ViewerLabel.TabIndex = 7;
            ViewerLabel.Text = "Viewer :";
            // 
            // ClearViewerBtn
            // 
            ClearViewerBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ClearViewerBtn.Location = new Point(721, 92);
            ClearViewerBtn.Name = "ClearViewerBtn";
            ClearViewerBtn.Size = new Size(178, 31);
            ClearViewerBtn.TabIndex = 6;
            ClearViewerBtn.Text = "Clear Viewer";
            ClearViewerBtn.UseVisualStyleBackColor = true;
            ClearViewerBtn.Click += ClearViewerBtn_Click;
            // 
            // RpkFilelistTxtBtn
            // 
            RpkFilelistTxtBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            RpkFilelistTxtBtn.Location = new Point(721, 353);
            RpkFilelistTxtBtn.Name = "RpkFilelistTxtBtn";
            RpkFilelistTxtBtn.Size = new Size(178, 31);
            RpkFilelistTxtBtn.TabIndex = 5;
            RpkFilelistTxtBtn.Text = "Repack Filelist TXT";
            RpkFilelistTxtBtn.UseVisualStyleBackColor = true;
            RpkFilelistTxtBtn.Click += RpkFilelistTxtBtn_Click;
            // 
            // RpkFilelistJsonBtn
            // 
            RpkFilelistJsonBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            RpkFilelistJsonBtn.Location = new Point(721, 399);
            RpkFilelistJsonBtn.Name = "RpkFilelistJsonBtn";
            RpkFilelistJsonBtn.Size = new Size(178, 31);
            RpkFilelistJsonBtn.TabIndex = 4;
            RpkFilelistJsonBtn.Text = "Repack Filelist JSON";
            RpkFilelistJsonBtn.UseVisualStyleBackColor = true;
            RpkFilelistJsonBtn.Click += RpkFilelistJsonBtn_Click;
            // 
            // LoadFilelistBtn
            // 
            LoadFilelistBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            LoadFilelistBtn.Location = new Point(721, 38);
            LoadFilelistBtn.Name = "LoadFilelistBtn";
            LoadFilelistBtn.Size = new Size(178, 31);
            LoadFilelistBtn.TabIndex = 1;
            LoadFilelistBtn.Text = "Load Filelist";
            LoadFilelistBtn.UseVisualStyleBackColor = true;
            LoadFilelistBtn.Click += LoadFilelistBtn_Click;
            // 
            // FilelistTreeView
            // 
            FilelistTreeView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            FilelistTreeView.ImageIndex = 0;
            FilelistTreeView.ImageList = NodeIconList;
            FilelistTreeView.Location = new Point(24, 38);
            FilelistTreeView.Name = "FilelistTreeView";
            FilelistTreeView.SelectedImageIndex = 0;
            FilelistTreeView.Size = new Size(663, 392);
            FilelistTreeView.TabIndex = 0;
            FilelistTreeView.AfterExpand += FilelistTreeView_AfterExpand;
            // 
            // NodeIconList
            // 
            NodeIconList.ColorDepth = ColorDepth.Depth32Bit;
            NodeIconList.ImageStream = (ImageListStreamer)resources.GetObject("NodeIconList.ImageStream");
            NodeIconList.TransparentColor = Color.Transparent;
            NodeIconList.Images.SetKeyName(0, "folder_icon.ico");
            NodeIconList.Images.SetKeyName(1, "file_icon.ico");
            // 
            // PathGenToolsTabPage
            // 
            PathGenToolsTabPage.Controls.Add(PathGenToolsTabControl);
            PathGenToolsTabPage.Location = new Point(4, 24);
            PathGenToolsTabPage.Name = "PathGenToolsTabPage";
            PathGenToolsTabPage.Padding = new Padding(3);
            PathGenToolsTabPage.Size = new Size(929, 451);
            PathGenToolsTabPage.TabIndex = 1;
            PathGenToolsTabPage.Text = "Path Generator tools";
            PathGenToolsTabPage.UseVisualStyleBackColor = true;
            // 
            // PathGenToolsTabControl
            // 
            PathGenToolsTabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            PathGenToolsTabControl.Controls.Add(SingleModeTabPage);
            PathGenToolsTabControl.Controls.Add(BatchModeTabPage);
            PathGenToolsTabControl.Location = new Point(17, 16);
            PathGenToolsTabControl.Name = "PathGenToolsTabControl";
            PathGenToolsTabControl.SelectedIndex = 0;
            PathGenToolsTabControl.Size = new Size(897, 419);
            PathGenToolsTabControl.TabIndex = 0;
            // 
            // SingleModeTabPage
            // 
            SingleModeTabPage.Controls.Add(FileIDLabel);
            SingleModeTabPage.Controls.Add(FileIDNumUpDown);
            SingleModeTabPage.Controls.Add(ClearOutputBtn);
            SingleModeTabPage.Controls.Add(PathInfoLabel);
            SingleModeTabPage.Controls.Add(VirtualPathLabel);
            SingleModeTabPage.Controls.Add(OutputLabel);
            SingleModeTabPage.Controls.Add(OutputTxtBox);
            SingleModeTabPage.Controls.Add(GenTxtDataBtn);
            SingleModeTabPage.Controls.Add(GenJsonDataBtn);
            SingleModeTabPage.Controls.Add(VirtualPathTxtBox);
            SingleModeTabPage.Location = new Point(4, 24);
            SingleModeTabPage.Name = "SingleModeTabPage";
            SingleModeTabPage.Padding = new Padding(3);
            SingleModeTabPage.Size = new Size(889, 391);
            SingleModeTabPage.TabIndex = 0;
            SingleModeTabPage.Text = "Single Mode";
            SingleModeTabPage.UseVisualStyleBackColor = true;
            // 
            // FileIDLabel
            // 
            FileIDLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            FileIDLabel.AutoSize = true;
            FileIDLabel.Location = new Point(754, 75);
            FileIDLabel.Name = "FileIDLabel";
            FileIDLabel.Size = new Size(45, 15);
            FileIDLabel.TabIndex = 11;
            FileIDLabel.Text = "File ID :";
            // 
            // FileIDNumUpDown
            // 
            FileIDNumUpDown.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            FileIDNumUpDown.Location = new Point(754, 93);
            FileIDNumUpDown.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            FileIDNumUpDown.Name = "FileIDNumUpDown";
            FileIDNumUpDown.Size = new Size(120, 23);
            FileIDNumUpDown.TabIndex = 10;
            // 
            // ClearOutputBtn
            // 
            ClearOutputBtn.Anchor = AnchorStyles.Bottom;
            ClearOutputBtn.Location = new Point(383, 347);
            ClearOutputBtn.Name = "ClearOutputBtn";
            ClearOutputBtn.Size = new Size(125, 30);
            ClearOutputBtn.TabIndex = 7;
            ClearOutputBtn.Text = "Clear Output";
            ClearOutputBtn.UseVisualStyleBackColor = true;
            ClearOutputBtn.Click += ClearOutputBtn_Click;
            // 
            // PathInfoLabel
            // 
            PathInfoLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            PathInfoLabel.AutoSize = true;
            PathInfoLabel.Location = new Point(316, 18);
            PathInfoLabel.Name = "PathInfoLabel";
            PathInfoLabel.Size = new Size(226, 15);
            PathInfoLabel.TabIndex = 6;
            PathInfoLabel.Text = "Path should be separated with / character";
            // 
            // VirtualPathLabel
            // 
            VirtualPathLabel.AutoSize = true;
            VirtualPathLabel.Location = new Point(17, 75);
            VirtualPathLabel.Name = "VirtualPathLabel";
            VirtualPathLabel.Size = new Size(74, 15);
            VirtualPathLabel.TabIndex = 5;
            VirtualPathLabel.Text = "Virtual Path :";
            // 
            // OutputLabel
            // 
            OutputLabel.AutoSize = true;
            OutputLabel.Location = new Point(17, 168);
            OutputLabel.Name = "OutputLabel";
            OutputLabel.Size = new Size(51, 15);
            OutputLabel.TabIndex = 4;
            OutputLabel.Text = "Output :";
            // 
            // OutputTxtBox
            // 
            OutputTxtBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            OutputTxtBox.BackColor = SystemColors.Window;
            OutputTxtBox.Location = new Point(17, 186);
            OutputTxtBox.Multiline = true;
            OutputTxtBox.Name = "OutputTxtBox";
            OutputTxtBox.ReadOnly = true;
            OutputTxtBox.Size = new Size(857, 147);
            OutputTxtBox.TabIndex = 3;
            // 
            // GenTxtDataBtn
            // 
            GenTxtDataBtn.Anchor = AnchorStyles.Top;
            GenTxtDataBtn.Location = new Point(461, 138);
            GenTxtDataBtn.Name = "GenTxtDataBtn";
            GenTxtDataBtn.Size = new Size(198, 31);
            GenTxtDataBtn.TabIndex = 2;
            GenTxtDataBtn.Text = "Generate TXT Data";
            GenTxtDataBtn.UseVisualStyleBackColor = true;
            GenTxtDataBtn.Click += GenTxtDataBtn_Click;
            // 
            // GenJsonDataBtn
            // 
            GenJsonDataBtn.Anchor = AnchorStyles.Top;
            GenJsonDataBtn.Location = new Point(229, 138);
            GenJsonDataBtn.Name = "GenJsonDataBtn";
            GenJsonDataBtn.Size = new Size(198, 31);
            GenJsonDataBtn.TabIndex = 1;
            GenJsonDataBtn.Text = "Generate JSON Data";
            GenJsonDataBtn.UseVisualStyleBackColor = true;
            GenJsonDataBtn.Click += GenJsonDataBtn_Click;
            // 
            // VirtualPathTxtBox
            // 
            VirtualPathTxtBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            VirtualPathTxtBox.Location = new Point(17, 93);
            VirtualPathTxtBox.Name = "VirtualPathTxtBox";
            VirtualPathTxtBox.Size = new Size(720, 23);
            VirtualPathTxtBox.TabIndex = 0;
            // 
            // BatchModeTabPage
            // 
            BatchModeTabPage.Controls.Add(PatchToFilelistBtn);
            BatchModeTabPage.Controls.Add(GenTxtDirBtn);
            BatchModeTabPage.Controls.Add(GenFilelistBtn);
            BatchModeTabPage.Controls.Add(GenJsonDirBtn);
            BatchModeTabPage.Location = new Point(4, 24);
            BatchModeTabPage.Name = "BatchModeTabPage";
            BatchModeTabPage.Padding = new Padding(3);
            BatchModeTabPage.Size = new Size(889, 391);
            BatchModeTabPage.TabIndex = 1;
            BatchModeTabPage.Text = "Batch Mode";
            BatchModeTabPage.UseVisualStyleBackColor = true;
            // 
            // PatchToFilelistBtn
            // 
            PatchToFilelistBtn.Anchor = AnchorStyles.None;
            PatchToFilelistBtn.Location = new Point(481, 206);
            PatchToFilelistBtn.Name = "PatchToFilelistBtn";
            PatchToFilelistBtn.Size = new Size(230, 47);
            PatchToFilelistBtn.TabIndex = 13;
            PatchToFilelistBtn.Text = "Patch to Filelist";
            PatchToFilelistBtn.UseVisualStyleBackColor = true;
            PatchToFilelistBtn.Click += PatchToFilelistBtn_Click;
            // 
            // GenTxtDirBtn
            // 
            GenTxtDirBtn.Anchor = AnchorStyles.None;
            GenTxtDirBtn.Location = new Point(481, 134);
            GenTxtDirBtn.Name = "GenTxtDirBtn";
            GenTxtDirBtn.Size = new Size(230, 47);
            GenTxtDirBtn.TabIndex = 12;
            GenTxtDirBtn.Text = "Generate TXT for Directory";
            GenTxtDirBtn.UseVisualStyleBackColor = true;
            GenTxtDirBtn.Click += GenTxtDirBtn_Click;
            // 
            // GenFilelistBtn
            // 
            GenFilelistBtn.Anchor = AnchorStyles.None;
            GenFilelistBtn.Location = new Point(198, 206);
            GenFilelistBtn.Name = "GenFilelistBtn";
            GenFilelistBtn.Size = new Size(230, 47);
            GenFilelistBtn.TabIndex = 11;
            GenFilelistBtn.Text = "Generate Filelist";
            GenFilelistBtn.UseVisualStyleBackColor = true;
            GenFilelistBtn.Click += GenFilelistBtn_Click;
            // 
            // GenJsonDirBtn
            // 
            GenJsonDirBtn.Anchor = AnchorStyles.None;
            GenJsonDirBtn.Location = new Point(198, 134);
            GenJsonDirBtn.Name = "GenJsonDirBtn";
            GenJsonDirBtn.Size = new Size(230, 47);
            GenJsonDirBtn.TabIndex = 10;
            GenJsonDirBtn.Text = "Generate JSON for Directory";
            GenJsonDirBtn.UseVisualStyleBackColor = true;
            GenJsonDirBtn.Click += GenJsonDirBtn_Click;
            // 
            // AppStatusStrip
            // 
            AppStatusStrip.Items.AddRange(new ToolStripItem[] { AppStatusLabel });
            AppStatusStrip.Location = new Point(0, 618);
            AppStatusStrip.Name = "AppStatusStrip";
            AppStatusStrip.Size = new Size(961, 22);
            AppStatusStrip.SizingGrip = false;
            AppStatusStrip.TabIndex = 2;
            AppStatusStrip.Text = "statusStrip1";
            // 
            // AppStatusLabel
            // 
            AppStatusLabel.Name = "AppStatusLabel";
            AppStatusLabel.Size = new Size(67, 17);
            AppStatusLabel.Text = "App Status!";
            // 
            // FilelistManagerProgressBar
            // 
            FilelistManagerProgressBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            FilelistManagerProgressBar.Location = new Point(12, 585);
            FilelistManagerProgressBar.MarqueeAnimationSpeed = 5;
            FilelistManagerProgressBar.Name = "FilelistManagerProgressBar";
            FilelistManagerProgressBar.Size = new Size(933, 23);
            FilelistManagerProgressBar.TabIndex = 3;
            // 
            // FilelistTreeViewMenuStrip
            // 
            FilelistTreeViewMenuStrip.Items.AddRange(new ToolStripItem[] { CopyPathOption });
            FilelistTreeViewMenuStrip.Name = "FilelistTreeViewMenuStrip";
            FilelistTreeViewMenuStrip.Size = new Size(139, 26);
            // 
            // CopyPathOption
            // 
            CopyPathOption.Name = "CopyPathOption";
            CopyPathOption.Size = new Size(138, 22);
            CopyPathOption.Text = "Copy Path...";
            CopyPathOption.Click += CopyPathOption_Click;
            // 
            // CoreForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(961, 640);
            Controls.Add(FilelistManagerProgressBar);
            Controls.Add(AppStatusStrip);
            Controls.Add(CoreTabControl);
            Controls.Add(GameGrpBox);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "CoreForm";
            Text = "WhiteFilelistManager";
            FormClosing += CoreForm_FormClosing;
            GameGrpBox.ResumeLayout(false);
            GameGrpBox.PerformLayout();
            CoreTabControl.ResumeLayout(false);
            FilelistToolsTabPage.ResumeLayout(false);
            FilelistToolsTabPage.PerformLayout();
            PathGenToolsTabPage.ResumeLayout(false);
            PathGenToolsTabControl.ResumeLayout(false);
            SingleModeTabPage.ResumeLayout(false);
            SingleModeTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)FileIDNumUpDown).EndInit();
            BatchModeTabPage.ResumeLayout(false);
            AppStatusStrip.ResumeLayout(false);
            AppStatusStrip.PerformLayout();
            FilelistTreeViewMenuStrip.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox GameGrpBox;
        private TabControl CoreTabControl;
        private TabPage FilelistToolsTabPage;
        private TabPage PathGenToolsTabPage;
        private TabControl PathGenToolsTabControl;
        private TabPage SingleModeTabPage;
        private TabPage BatchModeTabPage;
        private StatusStrip AppStatusStrip;
        private ToolStripStatusLabel AppStatusLabel;
        private RadioButton XIIILRRadioBtn;
        private RadioButton XIII2RadioBtn;
        private RadioButton XIIIRadioBtn;
        private TextBox OutputTxtBox;
        private Button GenTxtDataBtn;
        private Button GenJsonDataBtn;
        private TextBox VirtualPathTxtBox;
        private Button ClearOutputBtn;
        private Label PathInfoLabel;
        private Label OutputLabel;
        private Button LoadFilelistBtn;
        private TreeView FilelistTreeView;
        private Button UnpkFilelistJsonBtn;
        private Label ViewerLabel;
        private Button ClearViewerBtn;
        private Button RpkFilelistTxtBtn;
        private Button RpkFilelistJsonBtn;
        private Button UnpkFilelistTxtBtn;
        private Button GenJsonDirBtn;
        private Button PatchToFilelistBtn;
        private Button GenTxtDirBtn;
        private Button GenFilelistBtn;
        private ImageList NodeIconList;
        private ProgressBar FilelistManagerProgressBar;
        private Label VirtualPathLabel;
        private Label FileIDLabel;
        private NumericUpDown FileIDNumUpDown;
        private ContextMenuStrip FilelistTreeViewMenuStrip;
        private ToolStripMenuItem CopyPathOption;
    }
}
