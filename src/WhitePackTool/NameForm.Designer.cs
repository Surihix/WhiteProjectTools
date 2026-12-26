namespace WhiteProjectTools.WhitePackTool
{
    partial class NameForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NameForm));
            PackNameTxtBox = new TextBox();
            PackNameOKBtn = new Button();
            PaackNameLabel = new Label();
            SuspendLayout();
            // 
            // PackNameTxtBox
            // 
            PackNameTxtBox.Location = new Point(12, 46);
            PackNameTxtBox.Name = "PackNameTxtBox";
            PackNameTxtBox.Size = new Size(231, 23);
            PackNameTxtBox.TabIndex = 0;
            // 
            // PackNameOKBtn
            // 
            PackNameOKBtn.Location = new Point(91, 89);
            PackNameOKBtn.Name = "PackNameOKBtn";
            PackNameOKBtn.Size = new Size(75, 23);
            PackNameOKBtn.TabIndex = 1;
            PackNameOKBtn.Text = "OK";
            PackNameOKBtn.UseVisualStyleBackColor = true;
            PackNameOKBtn.Click += PackNameOKBtn_Click;
            // 
            // PaackNameLabel
            // 
            PaackNameLabel.AutoSize = true;
            PaackNameLabel.Location = new Point(12, 28);
            PaackNameLabel.Name = "PaackNameLabel";
            PaackNameLabel.Size = new Size(73, 15);
            PaackNameLabel.TabIndex = 2;
            PaackNameLabel.Text = "Pack Name :";
            // 
            // NameForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(255, 130);
            Controls.Add(PaackNameLabel);
            Controls.Add(PackNameOKBtn);
            Controls.Add(PackNameTxtBox);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "NameForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Set Pack Name";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox PackNameTxtBox;
        private Button PackNameOKBtn;
        private Label PaackNameLabel;
    }
}