namespace WhiteProjectTools.WhiteImageViewer
{
    public partial class CompatForm : Form
    {
        public string? PlatformCode;

        public CompatForm()
        {
            InitializeComponent();
            PlatformCode = "win32";
        }

        private void OkBtn_Click(object sender, EventArgs e)
        {
            if (PS3RadioBtn.Checked)
            {
                PlatformCode = "ps3";
            }
            else if (X360RadioBtn.Checked)
            {
                PlatformCode = "x360";
            }
            else
            {
                PlatformCode = "win32";
            }

            Close();
        }
    }
}