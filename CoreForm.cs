namespace WhiteProjectTools
{
    public partial class CoreForm : Form
    {
        private static readonly string NewLineChara = "\r\n";
        private void LogStatusInfo(string message)
        {
            var lines = StatusTxtBox.Text.Split(NewLineChara);

            if (lines.Length > 50)
            {
                StatusTxtBox.Text = string.Join(NewLineChara, lines.Skip(lines.Length - 50));
            }

            StatusTxtBox.AppendText($"[INFO] : {message}!{NewLineChara}");
        }

        public CoreForm()
        {
            InitializeComponent();
            LogStatusInfo("Welcome to WhiteProjectTools");
        }

        private void EnableDisableGUI(bool enabledState)
        {
            OpenImgToolBtn.Enabled = enabledState;
            OpenImgViewerBtn.Enabled = enabledState;
            OpenPackToolBtn.Enabled = enabledState;
            OpenPackViewerBtn.Enabled = enabledState;
            OpenArchiveManagerBtn.Enabled = enabledState;
            OpenFilelistManagerBtn.Enabled = enabledState;
        }

        private static bool CheckIfFormIsOpen(string formTextName)
        {
            var isOpen = false;
            var openForms = Application.OpenForms.Cast<Form>();

            foreach (var form in openForms)
            {
                if (form.Text == formTextName)
                {
                    isOpen = true;
                    break;
                }
            }

            return isOpen;
        }

        private void OpenImgToolBtn_Click(object sender, EventArgs e)
        {
            EnableDisableGUI(false);

            if (!CheckIfFormIsOpen("WhiteImageTool"))
            {
                LogStatusInfo("Opened WhiteImageTool");
                WhiteImageTool.CoreForm whiteImgToolForm = new();
                whiteImgToolForm.Show();
            }
            else
            {
                LogStatusInfo("WhiteImageTool is already open!");
            }

            EnableDisableGUI(true);
        }

        private void OpenImgViewerBtn_Click(object sender, EventArgs e)
        {
            EnableDisableGUI(false);

            if (!CheckIfFormIsOpen("WhiteImageViewer"))
            {
                LogStatusInfo("Opened WhiteImageViewer");
                WhiteImageViewer.CoreForm whiteImgviewerForm = new();
                whiteImgviewerForm.Show();
            }
            else
            {
                LogStatusInfo("WhiteImageViewer is already open!");
            }

            EnableDisableGUI(true);
        }

        private void OpenPackToolBtn_Click(object sender, EventArgs e)
        {
            EnableDisableGUI(false);

            if (!CheckIfFormIsOpen("WhitePackTool"))
            {
                LogStatusInfo("Opened WhitePackTool");
                WhitePackTool.CoreForm whitePackToolForm = new();
                whitePackToolForm.Show();
            }
            else
            {
                LogStatusInfo("WhitePackTool is already open!");
            }

            EnableDisableGUI(true);
        }

        private void OpenPackViewerBtn_Click(object sender, EventArgs e)
        {
            EnableDisableGUI(false);

            if (!CheckIfFormIsOpen("WhitePackViewer"))
            {
                LogStatusInfo("Opened WhitePackViewer");
                WhitePackViewer.CoreForm whitePackViewerForm = new();
                whitePackViewerForm.Show();
            }
            else
            {
                LogStatusInfo("WhitePackViewer is already open!");
            }

            EnableDisableGUI(true);
        }

        private void OpenArchiveManagerBtn_Click(object sender, EventArgs e)
        {
            EnableDisableGUI(false);

            if (!CheckIfFormIsOpen("WhiteArchiveManager"))
            {
                LogStatusInfo("Opened WhiteArchiveManager");
                WhiteArchiveManager.CoreForm whiteArchiveManagerForm = new();
                whiteArchiveManagerForm.Show();
            }
            else
            {
                LogStatusInfo("WhiteArchiveManager is already open!");
            }

            EnableDisableGUI(true);
        }

        private void OpenFilelistManagerBtn_Click(object sender, EventArgs e)
        {
            EnableDisableGUI(false);

            if (!CheckIfFormIsOpen("WhiteFilelistManager"))
            {
                LogStatusInfo("Opened WhiteFilelistManager");
                WhiteFilelistManager.CoreForm whiteFilelistManager = new();
                whiteFilelistManager.Show();
            }
            else
            {
                LogStatusInfo("WhiteFilelistManager is already open!");
            }

            EnableDisableGUI(true);
        }

        private void ClearStatusLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            StatusTxtBox.Clear();
        }
    }
}