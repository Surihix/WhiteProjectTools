namespace WhiteProjectTools.WhiteImageViewer
{
    partial class CompatForm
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
            Win32RadioBtn = new RadioButton();
            PS3RadioBtn = new RadioButton();
            X360RadioBtn = new RadioButton();
            OkBtn = new Button();
            SelectPlatformGrpBox = new GroupBox();
            SelectPlatformGrpBox.SuspendLayout();
            SuspendLayout();
            // 
            // Win32RadioBtn
            // 
            Win32RadioBtn.AutoSize = true;
            Win32RadioBtn.Checked = true;
            Win32RadioBtn.Location = new Point(77, 26);
            Win32RadioBtn.Name = "Win32RadioBtn";
            Win32RadioBtn.Size = new Size(56, 19);
            Win32RadioBtn.TabIndex = 0;
            Win32RadioBtn.TabStop = true;
            Win32RadioBtn.Text = "win32";
            Win32RadioBtn.UseVisualStyleBackColor = true;
            // 
            // PS3RadioBtn
            // 
            PS3RadioBtn.AutoSize = true;
            PS3RadioBtn.Location = new Point(28, 26);
            PS3RadioBtn.Name = "PS3RadioBtn";
            PS3RadioBtn.Size = new Size(43, 19);
            PS3RadioBtn.TabIndex = 1;
            PS3RadioBtn.Text = "ps3";
            PS3RadioBtn.UseVisualStyleBackColor = true;
            // 
            // X360RadioBtn
            // 
            X360RadioBtn.AutoSize = true;
            X360RadioBtn.Location = new Point(140, 26);
            X360RadioBtn.Name = "X360RadioBtn";
            X360RadioBtn.Size = new Size(48, 19);
            X360RadioBtn.TabIndex = 2;
            X360RadioBtn.Text = "x360";
            X360RadioBtn.UseVisualStyleBackColor = true;
            // 
            // OkBtn
            // 
            OkBtn.Location = new Point(85, 92);
            OkBtn.Name = "OkBtn";
            OkBtn.Size = new Size(75, 23);
            OkBtn.TabIndex = 3;
            OkBtn.Text = "OK";
            OkBtn.UseVisualStyleBackColor = true;
            OkBtn.Click += OkBtn_Click;
            // 
            // SelectPlatformGrpBox
            // 
            SelectPlatformGrpBox.Controls.Add(PS3RadioBtn);
            SelectPlatformGrpBox.Controls.Add(Win32RadioBtn);
            SelectPlatformGrpBox.Controls.Add(X360RadioBtn);
            SelectPlatformGrpBox.Location = new Point(12, 12);
            SelectPlatformGrpBox.Name = "SelectPlatformGrpBox";
            SelectPlatformGrpBox.Size = new Size(221, 63);
            SelectPlatformGrpBox.TabIndex = 5;
            SelectPlatformGrpBox.TabStop = false;
            SelectPlatformGrpBox.Text = "Select Platform :";
            // 
            // CompatForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(245, 132);
            Controls.Add(SelectPlatformGrpBox);
            Controls.Add(OkBtn);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "CompatForm";
            Text = "Compatibility";
            SelectPlatformGrpBox.ResumeLayout(false);
            SelectPlatformGrpBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private RadioButton Win32RadioBtn;
        private RadioButton PS3RadioBtn;
        private RadioButton X360RadioBtn;
        private Button OkBtn;
        private GroupBox SelectPlatformGrpBox;
    }
}