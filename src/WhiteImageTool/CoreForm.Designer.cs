namespace WhiteProjectTools.WhiteImageTool
{
    partial class CoreForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CoreForm));
            MenuStrip = new MenuStrip();
            FileOption = new ToolStripMenuItem();
            OpenImgOption = new ToolStripMenuItem();
            ClearImgOption = new ToolStripMenuItem();
            StatusStrip = new StatusStrip();
            StatusStripLabel = new ToolStripStatusLabel();
            DimensionStatusLabel = new ToolStripStatusLabel();
            MipsStatusLabel = new ToolStripStatusLabel();
            FormatStatusLabel = new ToolStripStatusLabel();
            TypeStatusLabel = new ToolStripStatusLabel();
            ImgTabControl = new TabControl();
            SingleModeTabPage = new TabPage();
            GTEXOptionsGrpBox = new GroupBox();
            R8G8B8A8TypeLabel = new Label();
            R8G8B8A8TypeComboBox = new ComboBox();
            GTEXVerLabel = new Label();
            GTEXVerNumUpDown = new NumericUpDown();
            FaceTotalLabel = new Label();
            FaceIndexLabel = new Label();
            NextFaceBtn = new Button();
            PrevFaceBtn = new Button();
            FaceIndexTxtLabel = new Label();
            ConvtImgBtn = new Button();
            IMGBPackTypeGrpBox = new GroupBox();
            ExistingIMGBRadioBtn = new RadioButton();
            NewIMGBRadioBtn = new RadioButton();
            BlockTypeGrpBox = new GroupBox();
            VFXTypeRadioBtn = new RadioButton();
            GenTypeRadioBtn = new RadioButton();
            ImgNameLabel = new Label();
            ImgNameTxtBox = new TextBox();
            PreviewLabel = new Label();
            ImgPanel = new Panel();
            ImgBox = new PictureBox();
            BatchModeTabPage = new TabPage();
            ConvtImgBatchBtn = new Button();
            BatchConvtSettingsGrpBox = new GroupBox();
            GlobalSettingsGrpBox = new GroupBox();
            GTEXOptionsBatchGrpBox = new GroupBox();
            R8G8B8A8TypeBatchLabel = new Label();
            R8G8B8A8TypeBatchComboBox = new ComboBox();
            GTEXVerBatchLabel = new Label();
            GTEXVerBatchNumUpDown = new NumericUpDown();
            IMGBPackTypeBatchGrpBox = new GroupBox();
            NewIMGBBatchRadioBtn = new RadioButton();
            SingleIMGBBatchRadioBtn = new RadioButton();
            BlockTypeBatchGrpBox = new GroupBox();
            GenTypeBatchRadioBtn = new RadioButton();
            VFXTypeBatchRadioBtn = new RadioButton();
            UseInfoJSONRadioBtn = new RadioButton();
            UseGlobalSettingsRadioBtn = new RadioButton();
            BatchImgDirBrowseBtn = new Button();
            ImgDirTxtBox = new TextBox();
            ImgDirLabel = new Label();
            ImgToolProgressBar = new ProgressBar();
            MenuStrip.SuspendLayout();
            StatusStrip.SuspendLayout();
            ImgTabControl.SuspendLayout();
            SingleModeTabPage.SuspendLayout();
            GTEXOptionsGrpBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)GTEXVerNumUpDown).BeginInit();
            IMGBPackTypeGrpBox.SuspendLayout();
            BlockTypeGrpBox.SuspendLayout();
            ImgPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ImgBox).BeginInit();
            BatchModeTabPage.SuspendLayout();
            BatchConvtSettingsGrpBox.SuspendLayout();
            GlobalSettingsGrpBox.SuspendLayout();
            GTEXOptionsBatchGrpBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)GTEXVerBatchNumUpDown).BeginInit();
            IMGBPackTypeBatchGrpBox.SuspendLayout();
            BlockTypeBatchGrpBox.SuspendLayout();
            SuspendLayout();
            // 
            // MenuStrip
            // 
            MenuStrip.Items.AddRange(new ToolStripItem[] { FileOption });
            MenuStrip.Location = new Point(0, 0);
            MenuStrip.Name = "MenuStrip";
            MenuStrip.Size = new Size(940, 24);
            MenuStrip.TabIndex = 0;
            MenuStrip.Text = "menuStrip1";
            // 
            // FileOption
            // 
            FileOption.DropDownItems.AddRange(new ToolStripItem[] { OpenImgOption, ClearImgOption });
            FileOption.Name = "FileOption";
            FileOption.Size = new Size(37, 20);
            FileOption.Text = "File";
            // 
            // OpenImgOption
            // 
            OpenImgOption.Name = "OpenImgOption";
            OpenImgOption.Size = new Size(167, 22);
            OpenImgOption.Text = "Open image file...";
            OpenImgOption.Click += OpenImgOption_Click;
            // 
            // ClearImgOption
            // 
            ClearImgOption.Name = "ClearImgOption";
            ClearImgOption.Size = new Size(167, 22);
            ClearImgOption.Text = "Clear image file";
            ClearImgOption.Click += ClearImgOption_Click;
            // 
            // StatusStrip
            // 
            StatusStrip.Items.AddRange(new ToolStripItem[] { StatusStripLabel, DimensionStatusLabel, MipsStatusLabel, FormatStatusLabel, TypeStatusLabel });
            StatusStrip.Location = new Point(0, 850);
            StatusStrip.Name = "StatusStrip";
            StatusStrip.Size = new Size(940, 24);
            StatusStrip.SizingGrip = false;
            StatusStrip.TabIndex = 1;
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
            DimensionStatusLabel.Size = new Size(219, 19);
            DimensionStatusLabel.Spring = true;
            DimensionStatusLabel.Text = "W x H : 0 x 0";
            DimensionStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MipsStatusLabel
            // 
            MipsStatusLabel.BorderSides = ToolStripStatusLabelBorderSides.Right;
            MipsStatusLabel.BorderStyle = Border3DStyle.Etched;
            MipsStatusLabel.Name = "MipsStatusLabel";
            MipsStatusLabel.Size = new Size(219, 19);
            MipsStatusLabel.Spring = true;
            MipsStatusLabel.Text = "Mips : 0";
            MipsStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormatStatusLabel
            // 
            FormatStatusLabel.BorderSides = ToolStripStatusLabelBorderSides.Right;
            FormatStatusLabel.BorderStyle = Border3DStyle.Etched;
            FormatStatusLabel.Name = "FormatStatusLabel";
            FormatStatusLabel.Size = new Size(219, 19);
            FormatStatusLabel.Spring = true;
            FormatStatusLabel.Text = "Format : None";
            FormatStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // TypeStatusLabel
            // 
            TypeStatusLabel.Name = "TypeStatusLabel";
            TypeStatusLabel.Size = new Size(219, 19);
            TypeStatusLabel.Spring = true;
            TypeStatusLabel.Text = "Type : None";
            TypeStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ImgTabControl
            // 
            ImgTabControl.Controls.Add(SingleModeTabPage);
            ImgTabControl.Controls.Add(BatchModeTabPage);
            ImgTabControl.Location = new Point(12, 27);
            ImgTabControl.Name = "ImgTabControl";
            ImgTabControl.SelectedIndex = 0;
            ImgTabControl.Size = new Size(916, 783);
            ImgTabControl.TabIndex = 2;
            // 
            // SingleModeTabPage
            // 
            SingleModeTabPage.Controls.Add(GTEXOptionsGrpBox);
            SingleModeTabPage.Controls.Add(FaceTotalLabel);
            SingleModeTabPage.Controls.Add(FaceIndexLabel);
            SingleModeTabPage.Controls.Add(NextFaceBtn);
            SingleModeTabPage.Controls.Add(PrevFaceBtn);
            SingleModeTabPage.Controls.Add(FaceIndexTxtLabel);
            SingleModeTabPage.Controls.Add(ConvtImgBtn);
            SingleModeTabPage.Controls.Add(IMGBPackTypeGrpBox);
            SingleModeTabPage.Controls.Add(BlockTypeGrpBox);
            SingleModeTabPage.Controls.Add(ImgNameLabel);
            SingleModeTabPage.Controls.Add(ImgNameTxtBox);
            SingleModeTabPage.Controls.Add(PreviewLabel);
            SingleModeTabPage.Controls.Add(ImgPanel);
            SingleModeTabPage.Location = new Point(4, 24);
            SingleModeTabPage.Name = "SingleModeTabPage";
            SingleModeTabPage.Padding = new Padding(3);
            SingleModeTabPage.Size = new Size(908, 755);
            SingleModeTabPage.TabIndex = 0;
            SingleModeTabPage.Text = "Single Mode";
            SingleModeTabPage.UseVisualStyleBackColor = true;
            // 
            // GTEXOptionsGrpBox
            // 
            GTEXOptionsGrpBox.Controls.Add(R8G8B8A8TypeLabel);
            GTEXOptionsGrpBox.Controls.Add(R8G8B8A8TypeComboBox);
            GTEXOptionsGrpBox.Controls.Add(GTEXVerLabel);
            GTEXOptionsGrpBox.Controls.Add(GTEXVerNumUpDown);
            GTEXOptionsGrpBox.Location = new Point(687, 365);
            GTEXOptionsGrpBox.Name = "GTEXOptionsGrpBox";
            GTEXOptionsGrpBox.Size = new Size(204, 143);
            GTEXOptionsGrpBox.TabIndex = 14;
            GTEXOptionsGrpBox.TabStop = false;
            GTEXOptionsGrpBox.Text = "GTEX Options :";
            // 
            // R8G8B8A8TypeLabel
            // 
            R8G8B8A8TypeLabel.AutoSize = true;
            R8G8B8A8TypeLabel.Location = new Point(54, 86);
            R8G8B8A8TypeLabel.Name = "R8G8B8A8TypeLabel";
            R8G8B8A8TypeLabel.Size = new Size(95, 15);
            R8G8B8A8TypeLabel.TabIndex = 11;
            R8G8B8A8TypeLabel.Text = "R8G8B8A8 Type :";
            // 
            // R8G8B8A8TypeComboBox
            // 
            R8G8B8A8TypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            R8G8B8A8TypeComboBox.FormattingEnabled = true;
            R8G8B8A8TypeComboBox.Items.AddRange(new object[] { "Default", "Type3" });
            R8G8B8A8TypeComboBox.Location = new Point(49, 104);
            R8G8B8A8TypeComboBox.Name = "R8G8B8A8TypeComboBox";
            R8G8B8A8TypeComboBox.Size = new Size(106, 23);
            R8G8B8A8TypeComboBox.TabIndex = 10;
            // 
            // GTEXVerLabel
            // 
            GTEXVerLabel.AutoSize = true;
            GTEXVerLabel.Location = new Point(57, 29);
            GTEXVerLabel.Name = "GTEXVerLabel";
            GTEXVerLabel.Size = new Size(82, 15);
            GTEXVerLabel.TabIndex = 5;
            GTEXVerLabel.Text = "GTEX version :";
            // 
            // GTEXVerNumUpDown
            // 
            GTEXVerNumUpDown.Location = new Point(57, 47);
            GTEXVerNumUpDown.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            GTEXVerNumUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            GTEXVerNumUpDown.Name = "GTEXVerNumUpDown";
            GTEXVerNumUpDown.Size = new Size(83, 23);
            GTEXVerNumUpDown.TabIndex = 6;
            GTEXVerNumUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // FaceTotalLabel
            // 
            FaceTotalLabel.AutoSize = true;
            FaceTotalLabel.Location = new Point(344, 718);
            FaceTotalLabel.Name = "FaceTotalLabel";
            FaceTotalLabel.Size = new Size(21, 15);
            FaceTotalLabel.TabIndex = 13;
            FaceTotalLabel.Text = "/ 0";
            // 
            // FaceIndexLabel
            // 
            FaceIndexLabel.AutoSize = true;
            FaceIndexLabel.Location = new Point(328, 718);
            FaceIndexLabel.Name = "FaceIndexLabel";
            FaceIndexLabel.Size = new Size(13, 15);
            FaceIndexLabel.TabIndex = 12;
            FaceIndexLabel.Text = "0";
            // 
            // NextFaceBtn
            // 
            NextFaceBtn.Enabled = false;
            NextFaceBtn.Location = new Point(381, 711);
            NextFaceBtn.Name = "NextFaceBtn";
            NextFaceBtn.Size = new Size(86, 29);
            NextFaceBtn.TabIndex = 11;
            NextFaceBtn.Text = ">>";
            NextFaceBtn.UseVisualStyleBackColor = true;
            NextFaceBtn.Click += NextFaceBtn_Click;
            // 
            // PrevFaceBtn
            // 
            PrevFaceBtn.Enabled = false;
            PrevFaceBtn.Location = new Point(226, 711);
            PrevFaceBtn.Name = "PrevFaceBtn";
            PrevFaceBtn.Size = new Size(86, 29);
            PrevFaceBtn.TabIndex = 10;
            PrevFaceBtn.Text = "<<";
            PrevFaceBtn.UseVisualStyleBackColor = true;
            PrevFaceBtn.Click += PrevFaceBtn_Click;
            // 
            // FaceIndexTxtLabel
            // 
            FaceIndexTxtLabel.AutoSize = true;
            FaceIndexTxtLabel.Location = new Point(315, 694);
            FaceIndexTxtLabel.Name = "FaceIndexTxtLabel";
            FaceIndexTxtLabel.Size = new Size(62, 15);
            FaceIndexTxtLabel.TabIndex = 9;
            FaceIndexTxtLabel.Text = "Face Index";
            // 
            // ConvtImgBtn
            // 
            ConvtImgBtn.Location = new Point(715, 596);
            ConvtImgBtn.Name = "ConvtImgBtn";
            ConvtImgBtn.Size = new Size(148, 40);
            ConvtImgBtn.TabIndex = 8;
            ConvtImgBtn.Text = "Convert Image";
            ConvtImgBtn.UseVisualStyleBackColor = true;
            ConvtImgBtn.Click += ConvtImgBtn_Click;
            // 
            // IMGBPackTypeGrpBox
            // 
            IMGBPackTypeGrpBox.Controls.Add(ExistingIMGBRadioBtn);
            IMGBPackTypeGrpBox.Controls.Add(NewIMGBRadioBtn);
            IMGBPackTypeGrpBox.Location = new Point(687, 265);
            IMGBPackTypeGrpBox.Name = "IMGBPackTypeGrpBox";
            IMGBPackTypeGrpBox.Size = new Size(204, 83);
            IMGBPackTypeGrpBox.TabIndex = 7;
            IMGBPackTypeGrpBox.TabStop = false;
            IMGBPackTypeGrpBox.Text = "IMGB Pack type :";
            // 
            // ExistingIMGBRadioBtn
            // 
            ExistingIMGBRadioBtn.AutoSize = true;
            ExistingIMGBRadioBtn.Location = new Point(6, 47);
            ExistingIMGBRadioBtn.Name = "ExistingIMGBRadioBtn";
            ExistingIMGBRadioBtn.Size = new Size(119, 19);
            ExistingIMGBRadioBtn.TabIndex = 1;
            ExistingIMGBRadioBtn.TabStop = true;
            ExistingIMGBRadioBtn.Text = "Use existing IMGB";
            ExistingIMGBRadioBtn.UseVisualStyleBackColor = true;
            // 
            // NewIMGBRadioBtn
            // 
            NewIMGBRadioBtn.AutoSize = true;
            NewIMGBRadioBtn.Checked = true;
            NewIMGBRadioBtn.Location = new Point(6, 22);
            NewIMGBRadioBtn.Name = "NewIMGBRadioBtn";
            NewIMGBRadioBtn.Size = new Size(116, 19);
            NewIMGBRadioBtn.TabIndex = 0;
            NewIMGBRadioBtn.TabStop = true;
            NewIMGBRadioBtn.Text = "Create new IMGB";
            NewIMGBRadioBtn.UseVisualStyleBackColor = true;
            // 
            // BlockTypeGrpBox
            // 
            BlockTypeGrpBox.Controls.Add(VFXTypeRadioBtn);
            BlockTypeGrpBox.Controls.Add(GenTypeRadioBtn);
            BlockTypeGrpBox.Location = new Point(687, 168);
            BlockTypeGrpBox.Name = "BlockTypeGrpBox";
            BlockTypeGrpBox.Size = new Size(204, 83);
            BlockTypeGrpBox.TabIndex = 4;
            BlockTypeGrpBox.TabStop = false;
            BlockTypeGrpBox.Text = "Block type :";
            // 
            // VFXTypeRadioBtn
            // 
            VFXTypeRadioBtn.AutoSize = true;
            VFXTypeRadioBtn.Location = new Point(6, 47);
            VFXTypeRadioBtn.Name = "VFXTypeRadioBtn";
            VFXTypeRadioBtn.Size = new Size(77, 19);
            VFXTypeRadioBtn.TabIndex = 1;
            VFXTypeRadioBtn.TabStop = true;
            VFXTypeRadioBtn.Text = "VFX (vtex)";
            VFXTypeRadioBtn.UseVisualStyleBackColor = true;
            // 
            // GenTypeRadioBtn
            // 
            GenTypeRadioBtn.AutoSize = true;
            GenTypeRadioBtn.Checked = true;
            GenTypeRadioBtn.Location = new Point(6, 22);
            GenTypeRadioBtn.Name = "GenTypeRadioBtn";
            GenTypeRadioBtn.Size = new Size(120, 19);
            GenTypeRadioBtn.TabIndex = 0;
            GenTypeRadioBtn.TabStop = true;
            GenTypeRadioBtn.Text = "General (txb/txbh)";
            GenTypeRadioBtn.UseVisualStyleBackColor = true;
            // 
            // ImgNameLabel
            // 
            ImgNameLabel.AutoSize = true;
            ImgNameLabel.Location = new Point(687, 34);
            ImgNameLabel.Name = "ImgNameLabel";
            ImgNameLabel.Size = new Size(81, 15);
            ImgNameLabel.TabIndex = 3;
            ImgNameLabel.Text = "Image Name :";
            // 
            // ImgNameTxtBox
            // 
            ImgNameTxtBox.Location = new Point(687, 52);
            ImgNameTxtBox.Name = "ImgNameTxtBox";
            ImgNameTxtBox.ReadOnly = true;
            ImgNameTxtBox.Size = new Size(204, 23);
            ImgNameTxtBox.TabIndex = 2;
            // 
            // PreviewLabel
            // 
            PreviewLabel.AutoSize = true;
            PreviewLabel.Location = new Point(19, 16);
            PreviewLabel.Name = "PreviewLabel";
            PreviewLabel.Size = new Size(54, 15);
            PreviewLabel.TabIndex = 1;
            PreviewLabel.Text = "Preview :";
            // 
            // ImgPanel
            // 
            ImgPanel.Controls.Add(ImgBox);
            ImgPanel.Location = new Point(19, 34);
            ImgPanel.Name = "ImgPanel";
            ImgPanel.Size = new Size(650, 645);
            ImgPanel.TabIndex = 0;
            // 
            // ImgBox
            // 
            ImgBox.BackColor = SystemColors.ControlLight;
            ImgBox.Dock = DockStyle.Fill;
            ImgBox.Location = new Point(0, 0);
            ImgBox.Name = "ImgBox";
            ImgBox.Size = new Size(650, 645);
            ImgBox.TabIndex = 0;
            ImgBox.TabStop = false;
            // 
            // BatchModeTabPage
            // 
            BatchModeTabPage.Controls.Add(ConvtImgBatchBtn);
            BatchModeTabPage.Controls.Add(BatchConvtSettingsGrpBox);
            BatchModeTabPage.Controls.Add(BatchImgDirBrowseBtn);
            BatchModeTabPage.Controls.Add(ImgDirTxtBox);
            BatchModeTabPage.Controls.Add(ImgDirLabel);
            BatchModeTabPage.Location = new Point(4, 24);
            BatchModeTabPage.Name = "BatchModeTabPage";
            BatchModeTabPage.Padding = new Padding(3);
            BatchModeTabPage.Size = new Size(908, 755);
            BatchModeTabPage.TabIndex = 1;
            BatchModeTabPage.Text = "Batch Mode";
            BatchModeTabPage.UseVisualStyleBackColor = true;
            // 
            // ConvtImgBatchBtn
            // 
            ConvtImgBatchBtn.Location = new Point(379, 553);
            ConvtImgBatchBtn.Name = "ConvtImgBatchBtn";
            ConvtImgBatchBtn.Size = new Size(148, 40);
            ConvtImgBatchBtn.TabIndex = 4;
            ConvtImgBatchBtn.Text = "Convert Images";
            ConvtImgBatchBtn.UseVisualStyleBackColor = true;
            ConvtImgBatchBtn.Click += ConvtImgBatchBtn_Click;
            // 
            // BatchConvtSettingsGrpBox
            // 
            BatchConvtSettingsGrpBox.Controls.Add(GlobalSettingsGrpBox);
            BatchConvtSettingsGrpBox.Controls.Add(UseInfoJSONRadioBtn);
            BatchConvtSettingsGrpBox.Controls.Add(UseGlobalSettingsRadioBtn);
            BatchConvtSettingsGrpBox.Location = new Point(30, 275);
            BatchConvtSettingsGrpBox.Name = "BatchConvtSettingsGrpBox";
            BatchConvtSettingsGrpBox.Size = new Size(847, 250);
            BatchConvtSettingsGrpBox.TabIndex = 3;
            BatchConvtSettingsGrpBox.TabStop = false;
            BatchConvtSettingsGrpBox.Text = "Batch Conversion settings :";
            // 
            // GlobalSettingsGrpBox
            // 
            GlobalSettingsGrpBox.Controls.Add(GTEXOptionsBatchGrpBox);
            GlobalSettingsGrpBox.Controls.Add(IMGBPackTypeBatchGrpBox);
            GlobalSettingsGrpBox.Controls.Add(BlockTypeBatchGrpBox);
            GlobalSettingsGrpBox.Location = new Point(349, 22);
            GlobalSettingsGrpBox.Name = "GlobalSettingsGrpBox";
            GlobalSettingsGrpBox.Size = new Size(483, 208);
            GlobalSettingsGrpBox.TabIndex = 2;
            GlobalSettingsGrpBox.TabStop = false;
            GlobalSettingsGrpBox.Text = "Global settings :";
            // 
            // GTEXOptionsBatchGrpBox
            // 
            GTEXOptionsBatchGrpBox.Controls.Add(R8G8B8A8TypeBatchLabel);
            GTEXOptionsBatchGrpBox.Controls.Add(R8G8B8A8TypeBatchComboBox);
            GTEXOptionsBatchGrpBox.Controls.Add(GTEXVerBatchLabel);
            GTEXOptionsBatchGrpBox.Controls.Add(GTEXVerBatchNumUpDown);
            GTEXOptionsBatchGrpBox.Location = new Point(16, 128);
            GTEXOptionsBatchGrpBox.Name = "GTEXOptionsBatchGrpBox";
            GTEXOptionsBatchGrpBox.Size = new Size(450, 65);
            GTEXOptionsBatchGrpBox.TabIndex = 6;
            GTEXOptionsBatchGrpBox.TabStop = false;
            GTEXOptionsBatchGrpBox.Text = "GTEX Options :";
            // 
            // R8G8B8A8TypeBatchLabel
            // 
            R8G8B8A8TypeBatchLabel.AutoSize = true;
            R8G8B8A8TypeBatchLabel.Location = new Point(218, 30);
            R8G8B8A8TypeBatchLabel.Name = "R8G8B8A8TypeBatchLabel";
            R8G8B8A8TypeBatchLabel.Size = new Size(95, 15);
            R8G8B8A8TypeBatchLabel.TabIndex = 9;
            R8G8B8A8TypeBatchLabel.Text = "R8G8B8A8 Type :";
            // 
            // R8G8B8A8TypeBatchComboBox
            // 
            R8G8B8A8TypeBatchComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            R8G8B8A8TypeBatchComboBox.FormattingEnabled = true;
            R8G8B8A8TypeBatchComboBox.Items.AddRange(new object[] { "Default", "Type 3", "Type 5" });
            R8G8B8A8TypeBatchComboBox.Location = new Point(319, 27);
            R8G8B8A8TypeBatchComboBox.Name = "R8G8B8A8TypeBatchComboBox";
            R8G8B8A8TypeBatchComboBox.Size = new Size(106, 23);
            R8G8B8A8TypeBatchComboBox.TabIndex = 8;
            // 
            // GTEXVerBatchLabel
            // 
            GTEXVerBatchLabel.AutoSize = true;
            GTEXVerBatchLabel.Location = new Point(6, 30);
            GTEXVerBatchLabel.Name = "GTEXVerBatchLabel";
            GTEXVerBatchLabel.Size = new Size(82, 15);
            GTEXVerBatchLabel.TabIndex = 7;
            GTEXVerBatchLabel.Text = "GTEX version :";
            // 
            // GTEXVerBatchNumUpDown
            // 
            GTEXVerBatchNumUpDown.Location = new Point(94, 28);
            GTEXVerBatchNumUpDown.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            GTEXVerBatchNumUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            GTEXVerBatchNumUpDown.Name = "GTEXVerBatchNumUpDown";
            GTEXVerBatchNumUpDown.Size = new Size(83, 23);
            GTEXVerBatchNumUpDown.TabIndex = 6;
            GTEXVerBatchNumUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // IMGBPackTypeBatchGrpBox
            // 
            IMGBPackTypeBatchGrpBox.Controls.Add(NewIMGBBatchRadioBtn);
            IMGBPackTypeBatchGrpBox.Controls.Add(SingleIMGBBatchRadioBtn);
            IMGBPackTypeBatchGrpBox.Location = new Point(262, 39);
            IMGBPackTypeBatchGrpBox.Name = "IMGBPackTypeBatchGrpBox";
            IMGBPackTypeBatchGrpBox.Size = new Size(204, 83);
            IMGBPackTypeBatchGrpBox.TabIndex = 5;
            IMGBPackTypeBatchGrpBox.TabStop = false;
            IMGBPackTypeBatchGrpBox.Text = "IMGB Pack type :";
            // 
            // NewIMGBBatchRadioBtn
            // 
            NewIMGBBatchRadioBtn.AutoSize = true;
            NewIMGBBatchRadioBtn.Checked = true;
            NewIMGBBatchRadioBtn.Location = new Point(6, 22);
            NewIMGBBatchRadioBtn.Name = "NewIMGBBatchRadioBtn";
            NewIMGBBatchRadioBtn.Size = new Size(116, 19);
            NewIMGBBatchRadioBtn.TabIndex = 3;
            NewIMGBBatchRadioBtn.TabStop = true;
            NewIMGBBatchRadioBtn.Text = "Create new IMGB";
            NewIMGBBatchRadioBtn.UseVisualStyleBackColor = true;
            // 
            // SingleIMGBBatchRadioBtn
            // 
            SingleIMGBBatchRadioBtn.AutoSize = true;
            SingleIMGBBatchRadioBtn.Location = new Point(6, 47);
            SingleIMGBBatchRadioBtn.Name = "SingleIMGBBatchRadioBtn";
            SingleIMGBBatchRadioBtn.Size = new Size(110, 19);
            SingleIMGBBatchRadioBtn.TabIndex = 2;
            SingleIMGBBatchRadioBtn.TabStop = true;
            SingleIMGBBatchRadioBtn.Text = "Use single IMGB";
            SingleIMGBBatchRadioBtn.UseVisualStyleBackColor = true;
            // 
            // BlockTypeBatchGrpBox
            // 
            BlockTypeBatchGrpBox.Controls.Add(GenTypeBatchRadioBtn);
            BlockTypeBatchGrpBox.Controls.Add(VFXTypeBatchRadioBtn);
            BlockTypeBatchGrpBox.Location = new Point(16, 38);
            BlockTypeBatchGrpBox.Name = "BlockTypeBatchGrpBox";
            BlockTypeBatchGrpBox.Size = new Size(204, 83);
            BlockTypeBatchGrpBox.TabIndex = 4;
            BlockTypeBatchGrpBox.TabStop = false;
            BlockTypeBatchGrpBox.Text = "Block type :";
            // 
            // GenTypeBatchRadioBtn
            // 
            GenTypeBatchRadioBtn.AutoSize = true;
            GenTypeBatchRadioBtn.Checked = true;
            GenTypeBatchRadioBtn.Location = new Point(6, 22);
            GenTypeBatchRadioBtn.Name = "GenTypeBatchRadioBtn";
            GenTypeBatchRadioBtn.Size = new Size(120, 19);
            GenTypeBatchRadioBtn.TabIndex = 0;
            GenTypeBatchRadioBtn.TabStop = true;
            GenTypeBatchRadioBtn.Text = "General (txb/txbh)";
            GenTypeBatchRadioBtn.UseVisualStyleBackColor = true;
            // 
            // VFXTypeBatchRadioBtn
            // 
            VFXTypeBatchRadioBtn.AutoSize = true;
            VFXTypeBatchRadioBtn.Location = new Point(6, 47);
            VFXTypeBatchRadioBtn.Name = "VFXTypeBatchRadioBtn";
            VFXTypeBatchRadioBtn.Size = new Size(77, 19);
            VFXTypeBatchRadioBtn.TabIndex = 1;
            VFXTypeBatchRadioBtn.Text = "VFX (vtex)";
            VFXTypeBatchRadioBtn.UseVisualStyleBackColor = true;
            // 
            // UseInfoJSONRadioBtn
            // 
            UseInfoJSONRadioBtn.AutoSize = true;
            UseInfoJSONRadioBtn.Location = new Point(16, 61);
            UseInfoJSONRadioBtn.Name = "UseInfoJSONRadioBtn";
            UseInfoJSONRadioBtn.Size = new Size(128, 19);
            UseInfoJSONRadioBtn.TabIndex = 1;
            UseInfoJSONRadioBtn.Text = "Use info from JSON";
            UseInfoJSONRadioBtn.UseVisualStyleBackColor = true;
            UseInfoJSONRadioBtn.CheckedChanged += UseInfoJSONRadioBtn_CheckedChanged;
            // 
            // UseGlobalSettingsRadioBtn
            // 
            UseGlobalSettingsRadioBtn.AutoSize = true;
            UseGlobalSettingsRadioBtn.Checked = true;
            UseGlobalSettingsRadioBtn.Location = new Point(16, 36);
            UseGlobalSettingsRadioBtn.Name = "UseGlobalSettingsRadioBtn";
            UseGlobalSettingsRadioBtn.Size = new Size(124, 19);
            UseGlobalSettingsRadioBtn.TabIndex = 0;
            UseGlobalSettingsRadioBtn.TabStop = true;
            UseGlobalSettingsRadioBtn.Text = "Use global settings";
            UseGlobalSettingsRadioBtn.UseVisualStyleBackColor = true;
            UseGlobalSettingsRadioBtn.CheckedChanged += UseGlobalSettingsRadioBtn_CheckedChanged;
            // 
            // BatchImgDirBrowseBtn
            // 
            BatchImgDirBrowseBtn.Location = new Point(777, 202);
            BatchImgDirBrowseBtn.Name = "BatchImgDirBrowseBtn";
            BatchImgDirBrowseBtn.Size = new Size(100, 23);
            BatchImgDirBrowseBtn.TabIndex = 2;
            BatchImgDirBrowseBtn.Text = "Browse...";
            BatchImgDirBrowseBtn.UseVisualStyleBackColor = true;
            BatchImgDirBrowseBtn.Click += BatchImgDirBrowseBtn_Click;
            // 
            // ImgDirTxtBox
            // 
            ImgDirTxtBox.Location = new Point(30, 202);
            ImgDirTxtBox.Name = "ImgDirTxtBox";
            ImgDirTxtBox.Size = new Size(741, 23);
            ImgDirTxtBox.TabIndex = 1;
            // 
            // ImgDirLabel
            // 
            ImgDirLabel.AutoSize = true;
            ImgDirLabel.Location = new Point(30, 184);
            ImgDirLabel.Name = "ImgDirLabel";
            ImgDirLabel.Size = new Size(97, 15);
            ImgDirLabel.TabIndex = 0;
            ImgDirLabel.Text = "Image Directory :";
            // 
            // ImgToolProgressBar
            // 
            ImgToolProgressBar.Location = new Point(16, 817);
            ImgToolProgressBar.MarqueeAnimationSpeed = 5;
            ImgToolProgressBar.Name = "ImgToolProgressBar";
            ImgToolProgressBar.Size = new Size(908, 23);
            ImgToolProgressBar.TabIndex = 3;
            // 
            // CoreForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 874);
            Controls.Add(ImgToolProgressBar);
            Controls.Add(ImgTabControl);
            Controls.Add(StatusStrip);
            Controls.Add(MenuStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = MenuStrip;
            MaximizeBox = false;
            Name = "CoreForm";
            Text = "WhiteImageTool";
            FormClosing += CoreForm_FormClosing;
            MenuStrip.ResumeLayout(false);
            MenuStrip.PerformLayout();
            StatusStrip.ResumeLayout(false);
            StatusStrip.PerformLayout();
            ImgTabControl.ResumeLayout(false);
            SingleModeTabPage.ResumeLayout(false);
            SingleModeTabPage.PerformLayout();
            GTEXOptionsGrpBox.ResumeLayout(false);
            GTEXOptionsGrpBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)GTEXVerNumUpDown).EndInit();
            IMGBPackTypeGrpBox.ResumeLayout(false);
            IMGBPackTypeGrpBox.PerformLayout();
            BlockTypeGrpBox.ResumeLayout(false);
            BlockTypeGrpBox.PerformLayout();
            ImgPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ImgBox).EndInit();
            BatchModeTabPage.ResumeLayout(false);
            BatchModeTabPage.PerformLayout();
            BatchConvtSettingsGrpBox.ResumeLayout(false);
            BatchConvtSettingsGrpBox.PerformLayout();
            GlobalSettingsGrpBox.ResumeLayout(false);
            GTEXOptionsBatchGrpBox.ResumeLayout(false);
            GTEXOptionsBatchGrpBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)GTEXVerBatchNumUpDown).EndInit();
            IMGBPackTypeBatchGrpBox.ResumeLayout(false);
            IMGBPackTypeBatchGrpBox.PerformLayout();
            BlockTypeBatchGrpBox.ResumeLayout(false);
            BlockTypeBatchGrpBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip MenuStrip;
        private ToolStripMenuItem FileOption;
        private StatusStrip StatusStrip;
        private ToolStripStatusLabel StatusStripLabel;
        private ToolStripStatusLabel DimensionStatusLabel;
        private ToolStripStatusLabel MipsStatusLabel;
        private ToolStripStatusLabel FormatStatusLabel;
        private ToolStripStatusLabel TypeStatusLabel;
        private TabControl ImgTabControl;
        private TabPage SingleModeTabPage;
        private TabPage BatchModeTabPage;
        private Label PreviewLabel;
        private Panel ImgPanel;
        private PictureBox ImgBox;
        private Label ImgNameLabel;
        private TextBox ImgNameTxtBox;
        private Button ConvtImgBtn;
        private GroupBox IMGBPackTypeGrpBox;
        private NumericUpDown GTEXVerNumUpDown;
        private Label GTEXVerLabel;
        private GroupBox BlockTypeGrpBox;
        private Label FaceTotalLabel;
        private Label FaceIndexLabel;
        private Button NextFaceBtn;
        private Button PrevFaceBtn;
        private Label FaceIndexTxtLabel;
        private RadioButton ExistingIMGBRadioBtn;
        private RadioButton NewIMGBRadioBtn;
        private RadioButton VFXTypeRadioBtn;
        private RadioButton GenTypeRadioBtn;
        private Label ImgDirLabel;
        private Button BatchImgDirBrowseBtn;
        private TextBox ImgDirTxtBox;
        private GroupBox BatchConvtSettingsGrpBox;
        private GroupBox GlobalSettingsGrpBox;
        private RadioButton UseInfoJSONRadioBtn;
        private RadioButton UseGlobalSettingsRadioBtn;
        private GroupBox IMGBPackTypeBatchGrpBox;
        private RadioButton NewIMGBBatchRadioBtn;
        private GroupBox BlockTypeBatchGrpBox;
        private RadioButton GenTypeBatchRadioBtn;
        private RadioButton VFXTypeBatchRadioBtn;
        private RadioButton SingleIMGBBatchRadioBtn;
        private Label GTEXVerBatchLabel;
        private NumericUpDown GTEXVerBatchNumUpDown;
        private ToolStripMenuItem OpenImgOption;
        private ToolStripMenuItem ClearImgOption;
        private Button ConvtImgBatchBtn;
        private ProgressBar ImgToolProgressBar;
        private ComboBox R8G8B8A8TypeBatchComboBox;
        private GroupBox GTEXOptionsBatchGrpBox;
        private Label R8G8B8A8TypeBatchLabel;
        private GroupBox GTEXOptionsGrpBox;
        private Label R8G8B8A8TypeLabel;
        private ComboBox R8G8B8A8TypeComboBox;
    }
}