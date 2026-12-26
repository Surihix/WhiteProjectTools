namespace WhiteProjectTools.WhiteArchiveManager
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
            GameGrpBox = new GroupBox();
            XIIILRRadioBtn = new RadioButton();
            XIII2RadioBtn = new RadioButton();
            XIIIRadioBtn = new RadioButton();
            PlatformGrpBox = new GroupBox();
            PS3RadioBtn = new RadioButton();
            Win32RadioBtn = new RadioButton();
            X360RadioBtn = new RadioButton();
            UnpackGameDataBtn = new Button();
            StatusLabel = new Label();
            StatusTxtBox = new TextBox();
            BuildArchiveBtn = new Button();
            ArchiveManagerProgressBar = new ProgressBar();
            VoGrpBox = new GroupBox();
            JpnVoRadioBtn = new RadioButton();
            EnVoRadioBtn = new RadioButton();
            ClearStatusLinkLabel = new LinkLabel();
            GameDataGrpBox = new GroupBox();
            ArchiveGrpBox = new GroupBox();
            UnpkArchiveBtn = new Button();
            GameGrpBox.SuspendLayout();
            PlatformGrpBox.SuspendLayout();
            VoGrpBox.SuspendLayout();
            GameDataGrpBox.SuspendLayout();
            ArchiveGrpBox.SuspendLayout();
            SuspendLayout();
            // 
            // GameGrpBox
            // 
            GameGrpBox.Controls.Add(XIIILRRadioBtn);
            GameGrpBox.Controls.Add(XIII2RadioBtn);
            GameGrpBox.Controls.Add(XIIIRadioBtn);
            GameGrpBox.Location = new Point(12, 12);
            GameGrpBox.Name = "GameGrpBox";
            GameGrpBox.Size = new Size(176, 51);
            GameGrpBox.TabIndex = 1;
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
            // PlatformGrpBox
            // 
            PlatformGrpBox.Controls.Add(PS3RadioBtn);
            PlatformGrpBox.Controls.Add(Win32RadioBtn);
            PlatformGrpBox.Controls.Add(X360RadioBtn);
            PlatformGrpBox.Location = new Point(251, 31);
            PlatformGrpBox.Name = "PlatformGrpBox";
            PlatformGrpBox.Size = new Size(210, 51);
            PlatformGrpBox.TabIndex = 4;
            PlatformGrpBox.TabStop = false;
            PlatformGrpBox.Text = "Platform :";
            // 
            // PS3RadioBtn
            // 
            PS3RadioBtn.AutoSize = true;
            PS3RadioBtn.Location = new Point(79, 21);
            PS3RadioBtn.Name = "PS3RadioBtn";
            PS3RadioBtn.Size = new Size(43, 19);
            PS3RadioBtn.TabIndex = 4;
            PS3RadioBtn.Text = "ps3";
            PS3RadioBtn.UseVisualStyleBackColor = true;
            // 
            // Win32RadioBtn
            // 
            Win32RadioBtn.AutoSize = true;
            Win32RadioBtn.Checked = true;
            Win32RadioBtn.Location = new Point(17, 22);
            Win32RadioBtn.Name = "Win32RadioBtn";
            Win32RadioBtn.Size = new Size(56, 19);
            Win32RadioBtn.TabIndex = 3;
            Win32RadioBtn.TabStop = true;
            Win32RadioBtn.Text = "win32";
            Win32RadioBtn.UseVisualStyleBackColor = true;
            // 
            // X360RadioBtn
            // 
            X360RadioBtn.AutoSize = true;
            X360RadioBtn.Location = new Point(128, 21);
            X360RadioBtn.Name = "X360RadioBtn";
            X360RadioBtn.Size = new Size(48, 19);
            X360RadioBtn.TabIndex = 5;
            X360RadioBtn.Text = "x360";
            X360RadioBtn.UseVisualStyleBackColor = true;
            // 
            // UnpackGameDataBtn
            // 
            UnpackGameDataBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            UnpackGameDataBtn.Location = new Point(140, 98);
            UnpackGameDataBtn.Name = "UnpackGameDataBtn";
            UnpackGameDataBtn.Size = new Size(205, 41);
            UnpackGameDataBtn.TabIndex = 7;
            UnpackGameDataBtn.Text = "Unpack GameData";
            UnpackGameDataBtn.UseVisualStyleBackColor = true;
            UnpackGameDataBtn.Click += UnpackGameDataBtn_Click;
            // 
            // StatusLabel
            // 
            StatusLabel.AutoSize = true;
            StatusLabel.Location = new Point(12, 259);
            StatusLabel.Name = "StatusLabel";
            StatusLabel.Size = new Size(45, 15);
            StatusLabel.TabIndex = 4;
            StatusLabel.Text = "Status :";
            // 
            // StatusTxtBox
            // 
            StatusTxtBox.BackColor = SystemColors.Window;
            StatusTxtBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            StatusTxtBox.Location = new Point(12, 277);
            StatusTxtBox.Multiline = true;
            StatusTxtBox.Name = "StatusTxtBox";
            StatusTxtBox.ReadOnly = true;
            StatusTxtBox.ScrollBars = ScrollBars.Both;
            StatusTxtBox.Size = new Size(751, 126);
            StatusTxtBox.TabIndex = 9;
            // 
            // BuildArchiveBtn
            // 
            BuildArchiveBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            BuildArchiveBtn.Location = new Point(23, 85);
            BuildArchiveBtn.Name = "BuildArchiveBtn";
            BuildArchiveBtn.Size = new Size(205, 41);
            BuildArchiveBtn.TabIndex = 10;
            BuildArchiveBtn.Text = "Build Archive";
            BuildArchiveBtn.UseVisualStyleBackColor = true;
            BuildArchiveBtn.Click += BuildArchiveBtn_Click;
            // 
            // ArchiveManagerProgressBar
            // 
            ArchiveManagerProgressBar.Location = new Point(12, 418);
            ArchiveManagerProgressBar.MarqueeAnimationSpeed = 5;
            ArchiveManagerProgressBar.Name = "ArchiveManagerProgressBar";
            ArchiveManagerProgressBar.Size = new Size(751, 23);
            ArchiveManagerProgressBar.TabIndex = 11;
            // 
            // VoGrpBox
            // 
            VoGrpBox.Controls.Add(JpnVoRadioBtn);
            VoGrpBox.Controls.Add(EnVoRadioBtn);
            VoGrpBox.Location = new Point(23, 31);
            VoGrpBox.Name = "VoGrpBox";
            VoGrpBox.Size = new Size(210, 51);
            VoGrpBox.TabIndex = 12;
            VoGrpBox.TabStop = false;
            VoGrpBox.Text = "Voiceover :";
            // 
            // JpnVoRadioBtn
            // 
            JpnVoRadioBtn.AutoSize = true;
            JpnVoRadioBtn.Location = new Point(101, 22);
            JpnVoRadioBtn.Name = "JpnVoRadioBtn";
            JpnVoRadioBtn.Size = new Size(91, 19);
            JpnVoRadioBtn.TabIndex = 1;
            JpnVoRadioBtn.TabStop = true;
            JpnVoRadioBtn.Text = "Japanese VO";
            JpnVoRadioBtn.UseVisualStyleBackColor = true;
            // 
            // EnVoRadioBtn
            // 
            EnVoRadioBtn.AutoSize = true;
            EnVoRadioBtn.Checked = true;
            EnVoRadioBtn.Location = new Point(13, 22);
            EnVoRadioBtn.Name = "EnVoRadioBtn";
            EnVoRadioBtn.Size = new Size(82, 19);
            EnVoRadioBtn.TabIndex = 0;
            EnVoRadioBtn.TabStop = true;
            EnVoRadioBtn.Text = "English VO";
            EnVoRadioBtn.UseVisualStyleBackColor = true;
            // 
            // ClearStatusLinkLabel
            // 
            ClearStatusLinkLabel.AutoSize = true;
            ClearStatusLinkLabel.Location = new Point(694, 253);
            ClearStatusLinkLabel.Name = "ClearStatusLinkLabel";
            ClearStatusLinkLabel.Size = new Size(69, 21);
            ClearStatusLinkLabel.TabIndex = 13;
            ClearStatusLinkLabel.TabStop = true;
            ClearStatusLinkLabel.Text = "Clear Status";
            ClearStatusLinkLabel.UseCompatibleTextRendering = true;
            ClearStatusLinkLabel.LinkClicked += ClearStatusLinkLabel_LinkClicked;
            // 
            // GameDataGrpBox
            // 
            GameDataGrpBox.Controls.Add(VoGrpBox);
            GameDataGrpBox.Controls.Add(PlatformGrpBox);
            GameDataGrpBox.Controls.Add(UnpackGameDataBtn);
            GameDataGrpBox.Location = new Point(12, 69);
            GameDataGrpBox.Name = "GameDataGrpBox";
            GameDataGrpBox.Size = new Size(485, 158);
            GameDataGrpBox.TabIndex = 14;
            GameDataGrpBox.TabStop = false;
            GameDataGrpBox.Text = "Game Data :";
            // 
            // ArchiveGrpBox
            // 
            ArchiveGrpBox.Controls.Add(UnpkArchiveBtn);
            ArchiveGrpBox.Controls.Add(BuildArchiveBtn);
            ArchiveGrpBox.Location = new Point(509, 69);
            ArchiveGrpBox.Name = "ArchiveGrpBox";
            ArchiveGrpBox.Size = new Size(254, 158);
            ArchiveGrpBox.TabIndex = 15;
            ArchiveGrpBox.TabStop = false;
            ArchiveGrpBox.Text = "Archive :";
            // 
            // UnpkArchiveBtn
            // 
            UnpkArchiveBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            UnpkArchiveBtn.Location = new Point(23, 38);
            UnpkArchiveBtn.Name = "UnpkArchiveBtn";
            UnpkArchiveBtn.Size = new Size(205, 41);
            UnpkArchiveBtn.TabIndex = 11;
            UnpkArchiveBtn.Text = "Unpack Archive";
            UnpkArchiveBtn.UseVisualStyleBackColor = true;
            UnpkArchiveBtn.Click += UnpkArchiveBtn_Click;
            // 
            // CoreForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(775, 455);
            Controls.Add(ArchiveGrpBox);
            Controls.Add(GameDataGrpBox);
            Controls.Add(ClearStatusLinkLabel);
            Controls.Add(ArchiveManagerProgressBar);
            Controls.Add(StatusTxtBox);
            Controls.Add(StatusLabel);
            Controls.Add(GameGrpBox);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "CoreForm";
            Text = "WhiteArchiveManager";
            FormClosing += CoreForm_FormClosing;
            GameGrpBox.ResumeLayout(false);
            GameGrpBox.PerformLayout();
            PlatformGrpBox.ResumeLayout(false);
            PlatformGrpBox.PerformLayout();
            VoGrpBox.ResumeLayout(false);
            VoGrpBox.PerformLayout();
            GameDataGrpBox.ResumeLayout(false);
            ArchiveGrpBox.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox GameGrpBox;
        private RadioButton XIIILRRadioBtn;
        private RadioButton XIII2RadioBtn;
        private RadioButton XIIIRadioBtn;
        private GroupBox PlatformGrpBox;
        private Button UnpackGameDataBtn;
        private RadioButton PS3RadioBtn;
        private RadioButton Win32RadioBtn;
        private RadioButton X360RadioBtn;
        private Label StatusLabel;
        private TextBox StatusTxtBox;
        private Button BuildArchiveBtn;
        private ProgressBar ArchiveManagerProgressBar;
        private GroupBox VoGrpBox;
        private RadioButton EnVoRadioBtn;
        private RadioButton JpnVoRadioBtn;
        private LinkLabel ClearStatusLinkLabel;
        private GroupBox GameDataGrpBox;
        private GroupBox ArchiveGrpBox;
        private Button UnpkArchiveBtn;
    }
}