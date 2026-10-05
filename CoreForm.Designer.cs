namespace WhiteProjectTools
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
            OpenImgToolBtn = new Button();
            ImgBox = new PictureBox();
            VersionLabel = new Label();
            StatusLabel = new Label();
            ImgBoxPanel = new Panel();
            ToolsViewersGrpBox = new GroupBox();
            OpenPackViewerBtn = new Button();
            OpenPackToolBtn = new Button();
            OpenImgViewerBtn = new Button();
            ManagersGrpBox = new GroupBox();
            OpenBuildManagerBtn = new Button();
            OpenFilelistManagerBtn = new Button();
            OpenArchiveManagerBtn = new Button();
            StatusTxtBox = new TextBox();
            ClearStatusLinkLabel = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)ImgBox).BeginInit();
            ImgBoxPanel.SuspendLayout();
            ToolsViewersGrpBox.SuspendLayout();
            ManagersGrpBox.SuspendLayout();
            SuspendLayout();
            // 
            // OpenImgToolBtn
            // 
            OpenImgToolBtn.FlatStyle = FlatStyle.System;
            OpenImgToolBtn.Font = new Font("Segoe UI", 12F);
            OpenImgToolBtn.Location = new Point(38, 37);
            OpenImgToolBtn.Name = "OpenImgToolBtn";
            OpenImgToolBtn.Size = new Size(189, 68);
            OpenImgToolBtn.TabIndex = 0;
            OpenImgToolBtn.Text = "Open Image Tool";
            OpenImgToolBtn.UseVisualStyleBackColor = true;
            OpenImgToolBtn.Click += OpenImgToolBtn_Click;
            // 
            // ImgBox
            // 
            ImgBox.BackgroundImage = Properties.Resources.app_image;
            ImgBox.ErrorImage = null;
            ImgBox.Location = new Point(0, 0);
            ImgBox.Name = "ImgBox";
            ImgBox.Size = new Size(923, 122);
            ImgBox.SizeMode = PictureBoxSizeMode.CenterImage;
            ImgBox.TabIndex = 1;
            ImgBox.TabStop = false;
            // 
            // VersionLabel
            // 
            VersionLabel.AutoSize = true;
            VersionLabel.Location = new Point(459, 564);
            VersionLabel.Name = "VersionLabel";
            VersionLabel.Size = new Size(28, 15);
            VersionLabel.TabIndex = 5;
            VersionLabel.Text = "v1.0";
            // 
            // StatusLabel
            // 
            StatusLabel.AutoSize = true;
            StatusLabel.Font = new Font("Segoe UI", 9.75F);
            StatusLabel.Location = new Point(12, 392);
            StatusLabel.Name = "StatusLabel";
            StatusLabel.Size = new Size(50, 17);
            StatusLabel.TabIndex = 3;
            StatusLabel.Text = "Status :";
            // 
            // ImgBoxPanel
            // 
            ImgBoxPanel.Controls.Add(ImgBox);
            ImgBoxPanel.Location = new Point(12, 12);
            ImgBoxPanel.Name = "ImgBoxPanel";
            ImgBoxPanel.Size = new Size(923, 122);
            ImgBoxPanel.TabIndex = 0;
            // 
            // ToolsViewersGrpBox
            // 
            ToolsViewersGrpBox.Controls.Add(OpenPackViewerBtn);
            ToolsViewersGrpBox.Controls.Add(OpenPackToolBtn);
            ToolsViewersGrpBox.Controls.Add(OpenImgViewerBtn);
            ToolsViewersGrpBox.Controls.Add(OpenImgToolBtn);
            ToolsViewersGrpBox.Font = new Font("Segoe UI", 9.75F);
            ToolsViewersGrpBox.Location = new Point(12, 148);
            ToolsViewersGrpBox.Name = "ToolsViewersGrpBox";
            ToolsViewersGrpBox.Size = new Size(484, 212);
            ToolsViewersGrpBox.TabIndex = 1;
            ToolsViewersGrpBox.TabStop = false;
            ToolsViewersGrpBox.Text = "Tools and Viewers :";
            // 
            // OpenPackViewerBtn
            // 
            OpenPackViewerBtn.FlatStyle = FlatStyle.System;
            OpenPackViewerBtn.Font = new Font("Segoe UI", 12F);
            OpenPackViewerBtn.Location = new Point(250, 123);
            OpenPackViewerBtn.Name = "OpenPackViewerBtn";
            OpenPackViewerBtn.Size = new Size(189, 68);
            OpenPackViewerBtn.TabIndex = 3;
            OpenPackViewerBtn.Text = "Open Pack Viewer";
            OpenPackViewerBtn.UseVisualStyleBackColor = true;
            OpenPackViewerBtn.Click += OpenPackViewerBtn_Click;
            // 
            // OpenPackToolBtn
            // 
            OpenPackToolBtn.FlatStyle = FlatStyle.System;
            OpenPackToolBtn.Font = new Font("Segoe UI", 12F);
            OpenPackToolBtn.Location = new Point(250, 37);
            OpenPackToolBtn.Name = "OpenPackToolBtn";
            OpenPackToolBtn.Size = new Size(189, 68);
            OpenPackToolBtn.TabIndex = 2;
            OpenPackToolBtn.Text = "Open Pack Tool";
            OpenPackToolBtn.UseVisualStyleBackColor = true;
            OpenPackToolBtn.Click += OpenPackToolBtn_Click;
            // 
            // OpenImgViewerBtn
            // 
            OpenImgViewerBtn.FlatStyle = FlatStyle.System;
            OpenImgViewerBtn.Font = new Font("Segoe UI", 12F);
            OpenImgViewerBtn.Location = new Point(38, 123);
            OpenImgViewerBtn.Name = "OpenImgViewerBtn";
            OpenImgViewerBtn.Size = new Size(189, 68);
            OpenImgViewerBtn.TabIndex = 1;
            OpenImgViewerBtn.Text = "Open Image Viewer";
            OpenImgViewerBtn.UseVisualStyleBackColor = true;
            OpenImgViewerBtn.Click += OpenImgViewerBtn_Click;
            // 
            // ManagersGrpBox
            // 
            ManagersGrpBox.Controls.Add(OpenBuildManagerBtn);
            ManagersGrpBox.Controls.Add(OpenFilelistManagerBtn);
            ManagersGrpBox.Controls.Add(OpenArchiveManagerBtn);
            ManagersGrpBox.Font = new Font("Segoe UI", 9.75F);
            ManagersGrpBox.Location = new Point(521, 148);
            ManagersGrpBox.Name = "ManagersGrpBox";
            ManagersGrpBox.Size = new Size(414, 212);
            ManagersGrpBox.TabIndex = 2;
            ManagersGrpBox.TabStop = false;
            ManagersGrpBox.Text = "Managers :";
            // 
            // OpenBuildManagerBtn
            // 
            OpenBuildManagerBtn.FlatStyle = FlatStyle.System;
            OpenBuildManagerBtn.Font = new Font("Segoe UI", 12F);
            OpenBuildManagerBtn.Location = new Point(115, 87);
            OpenBuildManagerBtn.Name = "OpenBuildManagerBtn";
            OpenBuildManagerBtn.Size = new Size(178, 46);
            OpenBuildManagerBtn.TabIndex = 2;
            OpenBuildManagerBtn.Text = "Build Manager";
            OpenBuildManagerBtn.UseVisualStyleBackColor = true;
            OpenBuildManagerBtn.Click += OpenBuildManagerBtn_Click;
            // 
            // OpenFilelistManagerBtn
            // 
            OpenFilelistManagerBtn.FlatStyle = FlatStyle.System;
            OpenFilelistManagerBtn.Font = new Font("Segoe UI", 12F);
            OpenFilelistManagerBtn.Location = new Point(115, 139);
            OpenFilelistManagerBtn.Name = "OpenFilelistManagerBtn";
            OpenFilelistManagerBtn.Size = new Size(178, 46);
            OpenFilelistManagerBtn.TabIndex = 1;
            OpenFilelistManagerBtn.Text = "Filelist Manager";
            OpenFilelistManagerBtn.UseVisualStyleBackColor = true;
            OpenFilelistManagerBtn.Click += OpenFilelistManagerBtn_Click;
            // 
            // OpenArchiveManagerBtn
            // 
            OpenArchiveManagerBtn.FlatStyle = FlatStyle.System;
            OpenArchiveManagerBtn.Font = new Font("Segoe UI", 12F);
            OpenArchiveManagerBtn.Location = new Point(115, 35);
            OpenArchiveManagerBtn.Name = "OpenArchiveManagerBtn";
            OpenArchiveManagerBtn.Size = new Size(178, 46);
            OpenArchiveManagerBtn.TabIndex = 0;
            OpenArchiveManagerBtn.Text = "Archive Manager";
            OpenArchiveManagerBtn.UseVisualStyleBackColor = true;
            OpenArchiveManagerBtn.Click += OpenArchiveManagerBtn_Click;
            // 
            // StatusTxtBox
            // 
            StatusTxtBox.BackColor = SystemColors.Window;
            StatusTxtBox.Font = new Font("Segoe UI", 9.75F);
            StatusTxtBox.Location = new Point(12, 412);
            StatusTxtBox.Multiline = true;
            StatusTxtBox.Name = "StatusTxtBox";
            StatusTxtBox.ReadOnly = true;
            StatusTxtBox.ScrollBars = ScrollBars.Vertical;
            StatusTxtBox.Size = new Size(923, 139);
            StatusTxtBox.TabIndex = 6;
            // 
            // ClearStatusLinkLabel
            // 
            ClearStatusLinkLabel.AutoSize = true;
            ClearStatusLinkLabel.Location = new Point(866, 392);
            ClearStatusLinkLabel.Name = "ClearStatusLinkLabel";
            ClearStatusLinkLabel.Size = new Size(69, 21);
            ClearStatusLinkLabel.TabIndex = 7;
            ClearStatusLinkLabel.TabStop = true;
            ClearStatusLinkLabel.Text = "Clear Status";
            ClearStatusLinkLabel.UseCompatibleTextRendering = true;
            ClearStatusLinkLabel.LinkClicked += ClearStatusLinkLabel_LinkClicked;
            // 
            // CoreForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(947, 589);
            Controls.Add(ClearStatusLinkLabel);
            Controls.Add(StatusTxtBox);
            Controls.Add(ManagersGrpBox);
            Controls.Add(ToolsViewersGrpBox);
            Controls.Add(ImgBoxPanel);
            Controls.Add(StatusLabel);
            Controls.Add(VersionLabel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CoreForm";
            Text = "WhiteProjectTools";
            ((System.ComponentModel.ISupportInitialize)ImgBox).EndInit();
            ImgBoxPanel.ResumeLayout(false);
            ToolsViewersGrpBox.ResumeLayout(false);
            ManagersGrpBox.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button OpenImgToolBtn;
        private PictureBox ImgBox;
        private Label VersionLabel;
        private Label StatusLabel;
        private Panel ImgBoxPanel;
        private GroupBox ToolsViewersGrpBox;
        private Button OpenPackToolBtn;
        private Button OpenImgViewerBtn;
        private Button OpenPackViewerBtn;
        private GroupBox ManagersGrpBox;
        private Button OpenArchiveManagerBtn;
        private Button OpenFilelistManagerBtn;
        private TextBox StatusTxtBox;
        private LinkLabel ClearStatusLinkLabel;
        private Button OpenBuildManagerBtn;
    }
}
