using WhiteProjectTools.Support;
using WhiteProjectTools.Support.Structures;
using WhiteProjectTools.WhitePackViewer.Support.Structures;

namespace WhiteProjectTools.WhitePackViewer
{
    public partial class CoreForm : Form
    {
        private static WPDData? LoadedWPDData = new();
        private static bool HasLoadedWPD = false;

        public void LogStatus(string msg)
        {
            StatusStripLabel.Text = msg;
        }

        public CoreForm()
        {
            InitializeComponent();
            LogStatus("Viewer Opened!");
        }

        private void EnableDisableGUI(bool enabledState)
        {
            MainMenuStrip.Enabled = enabledState;
            WPDTreeView.Enabled = enabledState;
            PackOrderGenGrpBox.Enabled = enabledState;
        }

        private void LoadWPDOption_Click(object sender, EventArgs e)
        {
            var wpdFileSelect = new OpenFileDialog()
            {
                Title = "Select a WPD File",
                Filter = "WPD File (*.bin;*.wdb;*.wpd;*.wpk;*.xfv;*.xgr;*.xwb;*.xwp)|*.bin;*.wdb;*.wpd;*.wpk;*.xfv;*.xgr;*.xwb;*.xwp",
                AutoUpgradeEnabled = true
            };

            if (wpdFileSelect.ShowDialog() == DialogResult.OK)
            {
                var wpdFile = wpdFileSelect.FileName;

                LogStatus("Loading WPD file....");

                EnableDisableGUI(false);

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();
                    var hasLoaded = false;
                    var wpdData = new WPDData();

                    try
                    {
                        wpdData = PackViewerHelpers.LoadWPDData(wpdFile);

                        BeginInvoke(() =>
                        {
                            LoadedWPDData = wpdData;
                            HasLoadedWPD = true;
                            LoadWPDDataToViewer(wpdData);
                        });

                        hasLoaded = true;
                    }
                    catch (Exception errorOrEx)
                    {
                        taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
                    }
                    finally
                    {
                        if (hasLoaded)
                        {
                            BeginInvoke(() =>
                            {
                                LogStatus("Finished loading WPD file!");
                                EnableDisableGUI(true);
                            });
                        }
                        else
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                LogStatus("Failed to load WPD file!");
                                EnableDisableGUI(true);
                            });
                        }
                    }
                });
            }
        }

        private void LoadWPDDataToViewer(WPDData wpdData)
        {
            for (int i = 0; i < wpdData.WPDItemCount; i++)
            {
                var currentNodeName = wpdData.WPDItems[i].Name;

                if (!string.IsNullOrEmpty(wpdData.WPDItems[i].Extn))
                {
                    currentNodeName += $".{wpdData.WPDItems[i].Extn}";
                }

                var currentNode = WPDTreeView.Nodes.Add(currentNodeName);
                _ = currentNode.Nodes.Add($"Size: {wpdData.WPDItems[i].Size} bytes");
            }
        }

        private void UnloadWPD()
        {
            LoadedWPDData = new();
            HasLoadedWPD = false;
            WPDTreeView.Nodes.Clear();
        }

        private void UnloadWPDOption_Click(object sender, EventArgs e)
        {
            LogStatus("Unloading WPD file....");

            EnableDisableGUI(false);
            UnloadWPD();

            LogStatus("Unloaded WPD!");
            EnableDisableGUI(true);
        }

        private SaveFileDialog SaveFileDialogBox = new()
        {
            AddExtension = true,
            OverwritePrompt = true,
            SupportMultiDottedExtensions = true,
            AutoUpgradeEnabled = true
        };
        private void GenTxtBtn_Click(object sender, EventArgs e)
        {
            if (!HasLoadedWPD)
            {
                return;
            }

            SaveFileDialogBox.Title = "Select save location for TXT file";
            SaveFileDialogBox.Filter = "Text file (*.txt)|*.txt";
            SaveFileDialogBox.DefaultExt = ".txt";

            if (SaveFileDialogBox.ShowDialog() == DialogResult.OK)
            {
                LogStatus("Generating TXT...");

                EnableDisableGUI(false);

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();

                    var wpdData = LoadedWPDData;
                    var txtFile = SaveFileDialogBox.FileName;

                    var hasLoaded = false;

                    try
                    {
                        PackViewerHelpers.GenerateTXTData(wpdData, txtFile);
                        hasLoaded = true;
                    }
                    catch (Exception errorOrEx)
                    {
                        taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
                    }
                    finally
                    {
                        if (hasLoaded)
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show("Finished generating TXT pack order file", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LogStatus("Finished generating TXT file!");
                                EnableDisableGUI(true);
                            });
                        }
                        else
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                LogStatus("Failed to generate TXT file!");
                                EnableDisableGUI(true);
                            });
                        }
                    }
                });
            }
        }

        private void GenJsonBtn_Click(object sender, EventArgs e)
        {
            if (!HasLoadedWPD)
            {
                return;
            }

            SaveFileDialogBox.Title = "Select save location for JSON file";
            SaveFileDialogBox.Filter = "JSON file (*.json)|*.json";
            SaveFileDialogBox.DefaultExt = ".json";

            if (SaveFileDialogBox.ShowDialog() == DialogResult.OK)
            {
                LogStatus("Generating JSON...");

                EnableDisableGUI(false);

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();

                    var wpdData = LoadedWPDData;
                    var jsonFile = SaveFileDialogBox.FileName;

                    var hasLoaded = false;

                    try
                    {
                        PackViewerHelpers.GenerateJSONData(wpdData, jsonFile);
                        hasLoaded = true;
                    }
                    catch (Exception errorOrEx)
                    {
                        taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
                    }
                    finally
                    {
                        if (hasLoaded)
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show("Finished generating JSON pack order file", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LogStatus("Finished generating JSON file!");
                                EnableDisableGUI(true);
                            });
                        }
                        else
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                LogStatus("Failed to generate JSON file!");
                                EnableDisableGUI(true);
                            });
                        }
                    }
                });
            }
        }
    }
}