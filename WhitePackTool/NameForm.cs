namespace WhiteProjectTools.WhitePackTool
{
    public partial class NameForm : Form
    {
        public string? PackName;

        public NameForm()
        {
            InitializeComponent();
        }

        private readonly char[] _illegalChars = new char[] { '\\', '/', ':', '?', '<', '>', '|' };
        private bool CheckPackName()
        {
            var packNameRead = PackNameTxtBox.Text;

            for (int i = 0; i < PackNameTxtBox.Text.Length; i++)
            {
                if (_illegalChars.Contains(packNameRead[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private void PackNameOKBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(PackNameTxtBox.Text))
            {
                MessageBox.Show("Pack name is unspecified!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!CheckPackName())
            {
                MessageBox.Show("Specified Pack name contains illegal characters!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            PackName = PackNameTxtBox.Text;
            Close();
        }
    }
}