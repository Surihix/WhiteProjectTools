namespace WhiteProjectTools.WhitePackViewer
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CoreForm));
            StatusStrip = new StatusStrip();
            StatusStripLabel = new ToolStripStatusLabel();
            MenuStrip = new MenuStrip();
            FileOption = new ToolStripMenuItem();
            LoadWPDOption = new ToolStripMenuItem();
            UnpackLoadedFileOption = new ToolStripMenuItem();
            UnloadWPDOption = new ToolStripMenuItem();
            WPDTreeView = new TreeView();
            GenJsonBtn = new Button();
            GenTxtBtn = new Button();
            PackOrderGenGrpBox = new GroupBox();
            WPDTreeViewMenuStrip = new ContextMenuStrip(components);
            SaveItemOption = new ToolStripMenuItem();
            StatusStrip.SuspendLayout();
            MenuStrip.SuspendLayout();
            PackOrderGenGrpBox.SuspendLayout();
            WPDTreeViewMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // StatusStrip
            // 
            StatusStrip.Items.AddRange(new ToolStripItem[] { StatusStripLabel });
            StatusStrip.Location = new Point(0, 609);
            StatusStrip.Name = "StatusStrip";
            StatusStrip.Size = new Size(384, 22);
            StatusStrip.SizingGrip = false;
            StatusStrip.TabIndex = 3;
            StatusStrip.Text = "statusStrip1";
            // 
            // StatusStripLabel
            // 
            StatusStripLabel.Name = "StatusStripLabel";
            StatusStripLabel.Size = new Size(42, 17);
            StatusStripLabel.Text = "Status:";
            // 
            // MenuStrip
            // 
            MenuStrip.Items.AddRange(new ToolStripItem[] { FileOption });
            MenuStrip.Location = new Point(0, 0);
            MenuStrip.Name = "MenuStrip";
            MenuStrip.Size = new Size(384, 24);
            MenuStrip.TabIndex = 0;
            MenuStrip.Text = "menuStrip1";
            // 
            // FileOption
            // 
            FileOption.DropDownItems.AddRange(new ToolStripItem[] { LoadWPDOption, UnpackLoadedFileOption, UnloadWPDOption });
            FileOption.Name = "FileOption";
            FileOption.Size = new Size(37, 20);
            FileOption.Text = "File";
            // 
            // LoadWPDOption
            // 
            LoadWPDOption.Name = "LoadWPDOption";
            LoadWPDOption.Size = new Size(180, 22);
            LoadWPDOption.Text = "Load WPD file...";
            LoadWPDOption.Click += LoadWPDOption_Click;
            // 
            // UnpackLoadedFileOption
            // 
            UnpackLoadedFileOption.Name = "UnpackLoadedFileOption";
            UnpackLoadedFileOption.Size = new Size(180, 22);
            UnpackLoadedFileOption.Text = "Unpack loaded file";
            UnpackLoadedFileOption.Click += UnpackLoadedFileOption_Click;
            // 
            // UnloadWPDOption
            // 
            UnloadWPDOption.Name = "UnloadWPDOption";
            UnloadWPDOption.Size = new Size(180, 22);
            UnloadWPDOption.Text = "Unload WPD file";
            UnloadWPDOption.Click += UnloadWPDOption_Click;
            // 
            // WPDTreeView
            // 
            WPDTreeView.Location = new Point(12, 36);
            WPDTreeView.Name = "WPDTreeView";
            WPDTreeView.Size = new Size(360, 437);
            WPDTreeView.TabIndex = 1;
            WPDTreeView.MouseDown += WPDTreeView_MouseDown;
            // 
            // GenJsonBtn
            // 
            GenJsonBtn.Location = new Point(185, 42);
            GenJsonBtn.Name = "GenJsonBtn";
            GenJsonBtn.Size = new Size(131, 28);
            GenJsonBtn.TabIndex = 1;
            GenJsonBtn.Text = "Generate JSON";
            GenJsonBtn.UseVisualStyleBackColor = true;
            GenJsonBtn.Click += GenJsonBtn_Click;
            // 
            // GenTxtBtn
            // 
            GenTxtBtn.Location = new Point(39, 42);
            GenTxtBtn.Name = "GenTxtBtn";
            GenTxtBtn.Size = new Size(131, 28);
            GenTxtBtn.TabIndex = 0;
            GenTxtBtn.Text = "Generate TXT";
            GenTxtBtn.UseVisualStyleBackColor = true;
            GenTxtBtn.Click += GenTxtBtn_Click;
            // 
            // PackOrderGenGrpBox
            // 
            PackOrderGenGrpBox.Controls.Add(GenTxtBtn);
            PackOrderGenGrpBox.Controls.Add(GenJsonBtn);
            PackOrderGenGrpBox.Location = new Point(12, 492);
            PackOrderGenGrpBox.Name = "PackOrderGenGrpBox";
            PackOrderGenGrpBox.Size = new Size(360, 100);
            PackOrderGenGrpBox.TabIndex = 2;
            PackOrderGenGrpBox.TabStop = false;
            PackOrderGenGrpBox.Text = "Pack Order Generators :";
            // 
            // WPDTreeViewMenuStrip
            // 
            WPDTreeViewMenuStrip.Items.AddRange(new ToolStripItem[] { SaveItemOption });
            WPDTreeViewMenuStrip.Name = "WPDTreeViewMenuStrip";
            WPDTreeViewMenuStrip.Size = new Size(135, 26);
            // 
            // SaveItemOption
            // 
            SaveItemOption.Name = "SaveItemOption";
            SaveItemOption.Size = new Size(134, 22);
            SaveItemOption.Text = "Save Item...";
            SaveItemOption.Click += SaveItemOption_Click;
            // 
            // CoreForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 631);
            Controls.Add(PackOrderGenGrpBox);
            Controls.Add(WPDTreeView);
            Controls.Add(StatusStrip);
            Controls.Add(MenuStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = MenuStrip;
            MaximizeBox = false;
            Name = "CoreForm";
            Text = "WhitePackViewer";
            StatusStrip.ResumeLayout(false);
            StatusStrip.PerformLayout();
            MenuStrip.ResumeLayout(false);
            MenuStrip.PerformLayout();
            PackOrderGenGrpBox.ResumeLayout(false);
            WPDTreeViewMenuStrip.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip StatusStrip;
        private ToolStripStatusLabel StatusStripLabel;
        private MenuStrip MenuStrip;
        private ToolStripMenuItem FileOption;
        private ToolStripMenuItem LoadWPDOption;
        private ToolStripMenuItem UnloadWPDOption;
        private TreeView WPDTreeView;
        private Button GenJsonBtn;
        private Button GenTxtBtn;
        private GroupBox PackOrderGenGrpBox;
        private ToolStripMenuItem UnpackLoadedFileOption;
        private ContextMenuStrip WPDTreeViewMenuStrip;
        private ToolStripMenuItem SaveItemOption;
    }
}