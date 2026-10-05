using WhiteProjectTools.Support;
using WhiteProjectTools.Support.Structures;
using static WhiteProjectTools.WhitePackTool.Support.Enumerators;

namespace WhiteProjectTools.WhitePackTool
{
    public partial class CoreForm : Form
    {
        public CoreForm()
        {
            InitializeComponent();
            PackTypeComboBox.SelectedIndex = 5;
        }


        private void EnableDisableGUI(bool isEnabled)
        {
            BrowseDirBtn.Enabled = isEnabled;
            PackTypeComboBox.Enabled = isEnabled;
            PackOrderGrpBox.Enabled = isEnabled;
            CreatePackBtn.Enabled = isEnabled;
        }


        private void BrowseDirBtn_Click(object sender, EventArgs e)
        {
            var dirSelect = new FolderBrowserDialog()
            {
                Description = "Select directory to pack",
                UseDescriptionForTitle = true,
                AutoUpgradeEnabled = true,
            };

            if (dirSelect.ShowDialog() == DialogResult.OK)
            {
                DirTxtBox.Text = dirSelect.SelectedPath;
                StatusLabel.Text = "Directory selected!";
            }
            else
            {
                StatusLabel.Text = "Directory selection cancelled!";
            }
        }


        private PackType GetPackType()
        {
            var packType = new PackType();

            switch (PackTypeComboBox.SelectedIndex)
            {
                case 0:
                    packType = PackType.bin;
                    break;

                case 1:
                    packType = PackType.xfv;
                    break;

                case 2:
                    packType = PackType.xgr;
                    break;

                case 3:
                    packType = PackType.xwb;
                    break;

                case 4:
                    packType = PackType.xwp;
                    break;

                case 5:
                    packType = PackType.wpd;
                    break;

                case 6:
                    packType = PackType.wpk;
                    break;
            }

            return packType;
        }


        private static string? SetPackName()
        {
            var packName = string.Empty;

            var nameForm = new NameForm();
            nameForm.ShowDialog();
            packName = nameForm.PackName;

            return packName;
        }


        private static void ProcessIMGBFile(string dirSelected, string packName)
        {
            var imgbFile = Path.Combine(Path.GetDirectoryName(dirSelected), $"{packName}.win32.imgb");

            MessageBox.Show("Detected xgr/xfv type WPD container!\nSelect the IMGB file containing multiple image mip data. if not selected, then an empty IMGB file will be created.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            var imgbSelect = new OpenFileDialog()
            {
                Title = "Select IMGB file",
                Filter = "IMGB files (*.imgb)|*.imgb",
                AutoUpgradeEnabled = true
            };

            if (imgbSelect.ShowDialog() == DialogResult.OK)
            {
                if (imgbSelect.FileName != imgbFile && !File.Exists(imgbFile))
                {
                    File.Copy(imgbSelect.FileName, imgbFile);
                }
            }
            else
            {
                if (!File.Exists(imgbFile))
                {
                    File.Create(imgbFile);
                }
            }
        }


        private static string? ProcessPackOrder()
        {
            var packOrderFile = string.Empty;

            var orderFileSelect = new OpenFileDialog()
            {
                Title = "Select Json/Text file",
                Filter = "JSON or Text files (*.json, *.txt)|*.json;*.txt",
            };

            if (orderFileSelect.ShowDialog() == DialogResult.OK)
            {
                packOrderFile = orderFileSelect.FileName;
            }

            return packOrderFile;
        }


        private void CreatePackBtn_Click(object sender, EventArgs e)
        {
            var dirSelected = DirTxtBox.Text;

            if (string.IsNullOrEmpty(dirSelected))
            {
                MessageBox.Show("Directory is unspecified!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                StatusLabel.Text = "Packing failed!";
                return;
            }

            if (!Directory.Exists(dirSelected))
            {
                MessageBox.Show("Specified directory doesn't exist!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                StatusLabel.Text = "Packing failed!";
                return;
            }

            var packType = GetPackType();
            var packName = SetPackName();
            var packOrderJsonTxt = JsonTxtOrderRadioBtn.Checked;

            if (string.IsNullOrEmpty(packName))
            {
                MessageBox.Show("Pack name is unspecified!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                StatusLabel.Text = "Packing failed!";
                return;
            }

            if (packType == PackType.xgr || packType == PackType.xfv)
            {
                ProcessIMGBFile(dirSelected, packName);
            }

            var packOrderFile = string.Empty;

            if (packOrderJsonTxt)
            {
                packOrderFile = ProcessPackOrder();

                if (string.IsNullOrEmpty(packOrderFile))
                {
                    MessageBox.Show("Json or Text file is not selected!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    StatusLabel.Text = "Packing failed!";
                    return;
                }
            }

            EnableDisableGUI(false);

            Task.Run(() =>
            {
                var taskErrorException = new TaskErrorException();
                var hasPacked = false;

                try
                {
                    PackBuilder.BuildPackFile(dirSelected, packName, packType, packOrderJsonTxt, packOrderFile);
                    MessageBox.Show($"Finished packing files to '{packName}.{packType.ToString()}'.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    hasPacked = true;
                }
                catch (Exception errorOrEx)
                {
                    taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
                }
                finally
                {
                    if (hasPacked)
                    {
                        BeginInvoke(new Action(() =>
                        {
                            StatusLabel.Text = "Packing finished!";
                            EnableDisableGUI(true);
                        }));
                    }
                    else
                    {
                        BeginInvoke(new Action(() =>
                        {
                            StatusLabel.Text = "Packing failed!";
                            EnableDisableGUI(true);
                        }));
                    }
                }
            });
        }
    }
}