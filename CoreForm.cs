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

        private void OpenImgToolBtn_Click(object sender, EventArgs e)
        {
            LogStatusInfo("Opened WhiteImageTool");
            WhiteImageTool.CoreForm whiteImgToolForm = new();
            whiteImgToolForm.Show();
        }

        private void OpenImgViewerBtn_Click(object sender, EventArgs e)
        {
            LogStatusInfo("Opened WhiteImageViewer");
            WhiteImageViewer.CoreForm whiteImgviewerForm = new();
            whiteImgviewerForm.Show();
        }

        private void OpenPackToolBtn_Click(object sender, EventArgs e)
        {
            LogStatusInfo("Opened WhitePackTool");
            WhitePackTool.CoreForm whitePackToolForm = new();
            whitePackToolForm.Show();
        }

        private void OpenPackViewerBtn_Click(object sender, EventArgs e)
        {
            LogStatusInfo("Opened WhitePackViewer");
            WhitePackViewer.CoreForm whitePackViewerForm = new();
            whitePackViewerForm.Show();
        }

        private void OpenArchiveManagerBtn_Click(object sender, EventArgs e)
        {
            LogStatusInfo("Opened WhiteArchiveManager");
            WhiteArchiveManager.CoreForm whiteArchiveManagerForm = new();
            whiteArchiveManagerForm.Show();
        }

        private void OpenBuildManagerBtn_Click(object sender, EventArgs e)
        {
            LogStatusInfo("Opened WhiteBuildManager");
            WhiteBuildManager.CoreForm whiteBuildManagerForm = new();
            whiteBuildManagerForm.Show();
        }

        private void OpenFilelistManagerBtn_Click(object sender, EventArgs e)
        {
            LogStatusInfo("Opened WhiteFilelistManager");
            WhiteFilelistManager.CoreForm whiteFilelistManager = new();
            whiteFilelistManager.Show();
        }

        private void ClearStatusLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            StatusTxtBox.Clear();
        }
    }
}