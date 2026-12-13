using WhiteBinTools_Core.Filelist;
using WhiteBinTools_Core.Repack;
using WhiteBinTools_Core.Support;
using WhiteBinTools_Core.Unpack;
using WhiteBinTools_Core_dll.Support;
using WhiteProjectTools.Support;
using WhiteProjectTools.Support.Structures;
using WhiteProjectTools.WhiteFilelistManager.PathGenHelpers;
using WhiteProjectTools.WhiteFilelistManager.Support;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager
{
    public partial class CoreForm : Form
    {
        private void ClearViewer()
        {
            FilelistTreeViewData.Clear();
            FilelistTreeView.Nodes.Clear();
            FilelistTreeView.ContextMenuStrip = null;
        }

        public CoreForm()
        {
            InitializeComponent();
            ClearViewer();
            AppStatusLabel.Text = "Manager Launched!";
        }

        private Enumerators.GameCode GetWhiteGameCode()
        {
            if (XIIIRadioBtn.Checked)
            {
                return Enumerators.GameCode.ff131;
            }
            else
            {
                return Enumerators.GameCode.ff132;
            }
        }

        private void EnableDisableGUI(bool isEnabled)
        {
            GameGrpBox.Enabled = isEnabled;
            CoreTabControl.Enabled = isEnabled;
        }

        private void StartProgressbar()
        {
            FilelistManagerProgressBar.Style = ProgressBarStyle.Marquee;
        }

        private void StopProgressbar()
        {
            FilelistManagerProgressBar.Style = ProgressBarStyle.Blocks;
        }

        private static void HandleWhiteBinToolsLogger(bool shouldRegister)
        {
            if (shouldRegister)
            {
                WhiteBinToolsLogger.LogWritten += LoggingMethods.LogStatus;
            }
            else
            {
                WhiteBinToolsLogger.LogWritten -= LoggingMethods.LogStatus;
            }
        }

        private GameID GetID()
        {
            if (XIIIRadioBtn.Checked)
            {
                return GameID.xiii;
            }
            else if (XIII2RadioBtn.Checked)
            {
                return GameID.xiii2;
            }
            else
            {
                return GameID.xiiilr;
            }
        }


        #region Filelist tools
        private static readonly HashSet<string> FilelistTreeViewData = new();
        private static readonly string _loadingNode = "loading...";
        private void LoadFilelistBtn_Click(object sender, EventArgs e)
        {
            var filelistSelectOFD = new OpenFileDialog()
            {
                Filter = "Filelist file (*.bin)|*.bin",
                AutoUpgradeEnabled = true,
                Title = "Select a Filelist file"
            };

            if (filelistSelectOFD.ShowDialog() == DialogResult.OK)
            {
                ClearViewer();
                AppStatusLabel.Text = "Loading filelist....";

                EnableDisableGUI(false);
                StartProgressbar();

                var gameCode = GetWhiteGameCode();
                HandleWhiteBinToolsLogger(true);

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();
                    var hasLoaded = false;

                    try
                    {
                        var filelistLoadData = FilelistLoader.LoadFilelist(gameCode, filelistSelectOFD.FileName);
                        var filelistEntryV1Table = filelistLoadData.FilelistEntryV1Table;
                        var filelistEntryV2Table = filelistLoadData.FilelistEntryV2Table;
                        var filelistHeader = filelistLoadData.FilelistHeader;
                        var filelistChunks = filelistLoadData.FilelistChunks;

                        var filelistTreeViewData = new HashSet<string>();

                        for (int i = 0; i < filelistHeader.FileCount; i++)
                        {
                            string whiteFileInfoString;

                            if (gameCode == Enumerators.GameCode.ff131)
                            {
                                var filelistEntryV1 = filelistEntryV1Table[i];
                                whiteFileInfoString = FilelistLoader.GetWhiteFileInfoString(filelistEntryV1.FileInfoPos, filelistChunks, filelistEntryV1.ChunkID);
                            }
                            else
                            {
                                var filelistEntryV2 = filelistEntryV2Table[i];
                                whiteFileInfoString = FilelistLoader.GetWhiteFileInfoString(filelistEntryV2.FileInfoPos, filelistChunks, filelistEntryV2.ChunkID);
                            }

                            filelistTreeViewData.Add(whiteFileInfoString.Split(':')[3]);
                        }

                        hasLoaded = true;

                        BeginInvoke(new Action(() =>
                        {
                            string[] pathData;
                            TreeNode currentNode;

                            foreach (var path in filelistTreeViewData)
                            {
                                FilelistTreeViewData.Add(path);

                                pathData = path.Split('/');
                                currentNode = new TreeNode();

                                if (pathData.Length > 1)
                                {
                                    if (!FilelistTreeView.Nodes.ContainsKey(pathData[0]))
                                    {
                                        currentNode = FilelistTreeView.Nodes.Add(pathData[0], pathData[0], 0, 0);
                                        currentNode.Nodes.Add(_loadingNode);
                                    }
                                    else
                                    {
                                        continue;
                                    }
                                }
                                else
                                {
                                    if (!FilelistTreeView.Nodes.ContainsKey(pathData[0]))
                                    {
                                        FilelistTreeView.Nodes.Add(pathData[0], pathData[0], 1, 1);
                                    }
                                    else
                                    {
                                        continue;
                                    }
                                }
                            }

                            FilelistTreeView.ContextMenuStrip = FilelistTreeViewMenuStrip;
                        }));
                    }
                    catch (Exception errorOrEx)
                    {
                        taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
                        hasLoaded = false;
                    }
                    finally
                    {
                        if (hasLoaded)
                        {
                            BeginInvoke(() =>
                            {
                                AppStatusLabel.Text = "Loaded filelist!";
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                        else
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                AppStatusLabel.Text = "Failed to load filelist!";
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                    }
                });
            }
        }

        private static bool CheckSubNodeIsPresent(TreeNode currentNode, string nodeToAdd)
        {
            var isPresent = false;

            for (int c = 0; c < currentNode.Nodes.Count; c++)
            {
                if (currentNode.Nodes[c].Text == nodeToAdd)
                {
                    isPresent = true;
                }
            }

            return isPresent;
        }

        private void FilelistTreeView_AfterExpand(object sender, TreeViewEventArgs e)
        {
            if (FilelistTreeViewData.Count == 0)
            {
                return;
            }

            if (e.Node == null)
            {
                return;
            }

            var selectedNode = e.Node;

            EnableDisableGUI(false);

            var taskErrorException = new TaskErrorException();
            var hasLoaded = false;

            try
            {
                string[] pathData;
                TreeNode currentNode;
                string assembledPath;
                int fileIndex;

                var fullNodeName = selectedNode.FullPath + "\\";
                string nodeToAdd;
                bool isSubNodePresent;
                TreeNode updatedNode;

                foreach (var path in FilelistTreeViewData)
                {
                    pathData = path.Split('/');
                    currentNode = new TreeNode();
                    assembledPath = string.Empty;
                    fileIndex = pathData.Length - 1;

                    for (int n = 0; n < pathData.Length; n++)
                    {
                        assembledPath += pathData[n] + "\\";

                        if (fullNodeName == assembledPath)
                        {
                            currentNode = selectedNode;

                            if (currentNode.Nodes.Count > 0 && currentNode.Nodes[0].Text == _loadingNode)
                            {
                                currentNode.Nodes[0].Remove();
                            }

                            nodeToAdd = pathData[n + 1];
                            isSubNodePresent = CheckSubNodeIsPresent(currentNode, nodeToAdd);

                            if (!isSubNodePresent)
                            {
                                if (n + 1 == fileIndex)
                                {
                                    currentNode.Nodes.Add(selectedNode + "\\" + nodeToAdd, nodeToAdd, 1, 1);
                                }
                                else
                                {
                                    updatedNode = currentNode.Nodes.Add(selectedNode + "\\" + nodeToAdd, nodeToAdd, 0, 0);
                                    updatedNode.Nodes.Add(_loadingNode);
                                }

                                break;
                            }
                        }
                    }
                }

                hasLoaded = true;
            }
            catch (Exception errorOrEx)
            {
                taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
                hasLoaded = false;
            }
            finally
            {
                if (!hasLoaded)
                {
                    MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    AppStatusLabel.Text = "Filelist Viewer expand failed!";
                }

                EnableDisableGUI(true);
            }
        }

        private void CopyPathOption_Click(object sender, EventArgs e)
        {
            var selectedNode = FilelistTreeView.SelectedNode;
            Clipboard.SetText(selectedNode.FullPath.Replace("\\", "/"));
        }

        private void ClearViewerBtn_Click(object sender, EventArgs e)
        {
            ClearViewer();
            AppStatusLabel.Text = "Filelist Viewer cleared!";
        }

        private void UnpkFilelistTxtBtn_Click(object sender, EventArgs e)
        {
            var filelistSelectOFD = new OpenFileDialog()
            {
                Filter = "Filelist file (*.bin)|*.bin",
                AutoUpgradeEnabled = true,
                Title = "Select a Filelist file"
            };

            if (filelistSelectOFD.ShowDialog() == DialogResult.OK)
            {
                AppStatusLabel.Text = "Unpacking data to text files....";

                EnableDisableGUI(false);
                StartProgressbar();

                var gameCode = GetWhiteGameCode();
                HandleWhiteBinToolsLogger(true);

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();
                    var hasUnpacked = false;

                    try
                    {
                        UnpackTypeD.UnpackFilelist(gameCode, filelistSelectOFD.FileName);
                        hasUnpacked = true;
                    }
                    catch (Exception errorOrEx)
                    {
                        taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
                        hasUnpacked = false;
                    }
                    finally
                    {
                        if (hasUnpacked)
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show("Selected filelist is now unpacked as text files", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                AppStatusLabel.Text = "Unpacked filelist data to text files!";
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                        else
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                AppStatusLabel.Text = "Failed to unpack filelist!";
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                    }
                });
            }
        }

        private void UnpkFilelistJsonBtn_Click(object sender, EventArgs e)
        {
            var filelistSelectOFD = new OpenFileDialog()
            {
                Filter = "Filelist file (*.bin)|*.bin",
                AutoUpgradeEnabled = true,
                Title = "Select a Filelist file"
            };

            if (filelistSelectOFD.ShowDialog() == DialogResult.OK)
            {
                AppStatusLabel.Text = "Unpacking data to JSON file....";

                var gameCode = GetWhiteGameCode();
                EnableDisableGUI(false);
                StartProgressbar();
                HandleWhiteBinToolsLogger(true);

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();
                    var hasUnpacked = false;

                    try
                    {
                        UnpackTypeE.UnpackFilelistJson(gameCode, filelistSelectOFD.FileName);
                        hasUnpacked = true;
                    }
                    catch (Exception errorOrEx)
                    {
                        taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
                        hasUnpacked = false;
                    }
                    finally
                    {
                        if (hasUnpacked)
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show("Selected filelist is now unpacked as JSON file", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                AppStatusLabel.Text = "Unpacked filelist data to JSON file!";
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                        else
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                AppStatusLabel.Text = "Failed to unpack filelist!";
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                    }
                });
            }
        }

        private static bool BackupPrompt()
        {
            var shouldBckupResult = MessageBox.Show("Backup old filelist file if present?", "Backup", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            bool shouldBckup;

            if (shouldBckupResult == DialogResult.Yes)
            {
                shouldBckup = true;
            }
            else
            {
                shouldBckup = false;
            }

            return shouldBckup;
        }

        private void RpkFilelistTxtBtn_Click(object sender, EventArgs e)
        {
            var filelistTxtDirSelectFbd = new FolderBrowserDialog()
            {
                Description = "Select unpacked filelist folder",
                UseDescriptionForTitle = true,
                AutoUpgradeEnabled = true
            };

            if (filelistTxtDirSelectFbd.ShowDialog() == DialogResult.OK)
            {
                var shouldBckup = BackupPrompt();
                AppStatusLabel.Text = "Repacking data from text files....";

                var gameCode = GetWhiteGameCode();
                EnableDisableGUI(false);
                StartProgressbar();
                HandleWhiteBinToolsLogger(true);

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();
                    var hasRepacked = false;

                    try
                    {
                        RepackTypeD.RepackFilelist(gameCode, filelistTxtDirSelectFbd.SelectedPath, shouldBckup);
                        hasRepacked = true;
                    }
                    catch (Exception errorOrEx)
                    {
                        taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
                        hasRepacked = false;
                    }
                    finally
                    {
                        if (hasRepacked)
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show("Selected directory with text files is now repacked as a filelist", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                AppStatusLabel.Text = "Repacked filelist data from text files!";
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                        else
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                AppStatusLabel.Text = "Failed to repack filelist!";
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                    }
                });
            }
        }

        private void RpkFilelistJsonBtn_Click(object sender, EventArgs e)
        {
            var jsonFileSelectOFD = new OpenFileDialog
            {
                Title = "Select JSON file",
                Filter = "JSON files (*.json)|*.json"
            };

            if (jsonFileSelectOFD.ShowDialog() == DialogResult.OK)
            {
                var shouldBckup = BackupPrompt();
                AppStatusLabel.Text = "Repacking data from JSON file....";

                var gameCode = GetWhiteGameCode();
                EnableDisableGUI(false);
                StartProgressbar();
                HandleWhiteBinToolsLogger(true);

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();
                    var hasRepacked = false;

                    try
                    {
                        RepackTypeE.RepackJsonFilelist(gameCode, jsonFileSelectOFD.FileName, shouldBckup);
                        hasRepacked = true;
                    }
                    catch (Exception errorOrEx)
                    {
                        taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
                        hasRepacked = false;
                    }
                    finally
                    {
                        if (hasRepacked)
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show("Selected JSON file is now repacked as a filelist", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                AppStatusLabel.Text = "Repacked filelist data from JSON file!";
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                        else
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                AppStatusLabel.Text = "Failed to repack filelist!";
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                    }
                });
            }
        }
        #endregion


        #region Path Generation tools  -  Single Mode
        private void ProcessOutPut(string virtualPath, bool isJson)
        {
            var gameID = GetID();
            var fileID = (int)FileIDNumUpDown.Value;
            EnableDisableGUI(false);
            StartProgressbar();
            HandleWhiteBinToolsLogger(true);

            var outputType = isJson == true ? "JSON" : "TXT";

            Task.Run(() =>
            {
                var taskErrorException = new TaskErrorException();
                var hasGenerated = false;

                try
                {
                    string output;

                    if (isJson)
                    {
                        output = PathGenCore.GetJSONOutput(virtualPath, gameID, fileID);
                    }
                    else
                    {
                        output = PathGenCore.GetTxtOutput(virtualPath, gameID, fileID);
                    }

                    hasGenerated = true;

                    BeginInvoke(() =>
                    {
                        OutputTxtBox.Text = output;
                    });
                }
                catch (Exception errorOrEx)
                {
                    taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
                    hasGenerated = false;
                }
                finally
                {
                    if (hasGenerated)
                    {
                        BeginInvoke(() =>
                        {
                            MessageBox.Show($"Generated {outputType} output for the specified virtual path", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            AppStatusLabel.Text = $"Finished generating {outputType} output!";
                            EnableDisableGUI(true);
                            HandleWhiteBinToolsLogger(false);
                            StopProgressbar();
                        });
                    }
                    else
                    {
                        BeginInvoke(() =>
                        {
                            MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            AppStatusLabel.Text = $"Failed to generate {outputType} output!";
                            EnableDisableGUI(true);
                            HandleWhiteBinToolsLogger(false);
                            StopProgressbar();
                        });
                    }
                }
            });
        }

        private void GenJsonDataBtn_Click(object sender, EventArgs e)
        {
            var virtualPath = VirtualPathTxtBox.Text;

            if (string.IsNullOrEmpty(virtualPath))
            {
                return;
            }

            AppStatusLabel.Text = "Generating JSON output....";
            ProcessOutPut(virtualPath, true);
        }

        private void GenTxtDataBtn_Click(object sender, EventArgs e)
        {
            var virtualPath = VirtualPathTxtBox.Text;

            if (string.IsNullOrEmpty(virtualPath))
            {
                return;
            }

            AppStatusLabel.Text = "Generating TXT output....";
            ProcessOutPut(virtualPath, false);
        }

        private void ClearOutputBtn_Click(object sender, EventArgs e)
        {
            AppStatusLabel.Text = "Output cleared!";
            ClearOutputTxtBox();
        }

        private void ClearOutputTxtBox()
        {
            OutputTxtBox.Clear();
        }
        #endregion


        #region Path Generation tools  -  Batch Mode
        private void ProcessBatchOutPut(string dirToGeneratePaths, bool isJson)
        {
            var gameID = GetID();
            EnableDisableGUI(false);
            StartProgressbar();

            var outputType = isJson == true ? "JSON" : "TXT";

            Task.Run(() =>
            {
                var taskErrorException = new TaskErrorException();
                var hasGenerated = false;

                try
                {
                    if (isJson)
                    {
                        PathGenBatch.GenerateJSONForDir(dirToGeneratePaths, gameID);
                    }
                    else
                    {
                        PathGenBatch.GenerateTxtForDir(dirToGeneratePaths, gameID);
                    }

                    hasGenerated = true;
                }
                catch (Exception errorOrEx)
                {
                    taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
                    hasGenerated = false;
                }
                finally
                {
                    if (hasGenerated)
                    {
                        BeginInvoke(() =>
                        {
                            MessageBox.Show($"Generated {outputType} for the specified directory", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            AppStatusLabel.Text = $"Finished generating {outputType} for the directory!";
                            EnableDisableGUI(true);
                            StopProgressbar();
                        });
                    }
                    else
                    {
                        BeginInvoke(() =>
                        {
                            MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            AppStatusLabel.Text = $"Failed to generate {outputType} for the directory!";
                            EnableDisableGUI(true);
                            StopProgressbar();
                        });
                    }
                }
            });
        }

        private void GenJsonDirBtn_Click(object sender, EventArgs e)
        {
            var directorySelect = new FolderBrowserDialog()
            {
                Description = "Select a directory containing valid files",
                UseDescriptionForTitle = true,
                AutoUpgradeEnabled = true
            };

            if (directorySelect.ShowDialog() == DialogResult.OK)
            {
                AppStatusLabel.Text = "Generating JSON for directory....";
                ProcessBatchOutPut(directorySelect.SelectedPath, true);
            }
        }

        private void GenTxtDirBtn_Click(object sender, EventArgs e)
        {
            var directorySelect = new FolderBrowserDialog()
            {
                Description = "Select a directory containing valid files",
                UseDescriptionForTitle = true,
                AutoUpgradeEnabled = true
            };

            if (directorySelect.ShowDialog() == DialogResult.OK)
            {
                AppStatusLabel.Text = "Generating TXT for directory....";
                ProcessBatchOutPut(directorySelect.SelectedPath, false);
            }
        }

        private void GenFilelistBtn_Click(object sender, EventArgs e)
        {
            var directorySelect = new FolderBrowserDialog()
            {
                Description = "Select a directory containing valid files",
                UseDescriptionForTitle = true,
                AutoUpgradeEnabled = true
            };

            if (directorySelect.ShowDialog() == DialogResult.OK)
            {
                AppStatusLabel.Text = "Generating filelist for directory....";

                var gameID = GetID();
                var shouldEncrypt = false;

                if (gameID == GameID.xiii2 || gameID == GameID.xiiilr)
                {
                    var shouldEncryptResult = MessageBox.Show("Encrypt the generated filelist?", "Encryption", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    shouldEncrypt = shouldEncryptResult == DialogResult.Yes;
                }

                EnableDisableGUI(false);
                StartProgressbar();
                HandleWhiteBinToolsLogger(true);

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();
                    var hasGenerated = false;

                    try
                    {
                        PathGenBatch.GenerateFilelistForDir(directorySelect.SelectedPath, gameID, shouldEncrypt);
                        hasGenerated = true;
                    }
                    catch (Exception errorOrEx)
                    {
                        taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
                        hasGenerated = false;
                    }
                    finally
                    {
                        if (hasGenerated)
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show($"Generated filelist for the specified directory", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                AppStatusLabel.Text = $"Finished generating filelist for the directory!";
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                        else
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                AppStatusLabel.Text = $"Failed to generate filelist for the directory!";
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                    }
                });
            }
        }

        private void PatchToFilelistBtn_Click(object sender, EventArgs e)
        {
            var filelistSelectOFD = new OpenFileDialog()
            {
                Filter = "Filelist file (*.bin)|*.bin",
                AutoUpgradeEnabled = true,
                Title = "Select a Filelist file"
            };

            var hasSelectedBoth = false;
            var filelistFile = string.Empty;
            var directorySelected = string.Empty;

            if (filelistSelectOFD.ShowDialog() == DialogResult.OK)
            {
                var directorySelect = new FolderBrowserDialog()
                {
                    Description = "Select a directory containing valid files",
                    UseDescriptionForTitle = true,
                    AutoUpgradeEnabled = true
                };

                if (directorySelect.ShowDialog() == DialogResult.OK)
                {
                    filelistFile = filelistSelectOFD.FileName;
                    directorySelected = directorySelect.SelectedPath;
                    hasSelectedBoth = true;
                }
            }

            if (hasSelectedBoth)
            {
                var shouldBckup = BackupPrompt();
                AppStatusLabel.Text = "Patching filelist....";

                var gameID = GetID();
                EnableDisableGUI(false);
                StartProgressbar();
                HandleWhiteBinToolsLogger(true);

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();
                    var hasPatched = false;

                    try
                    {
                        PathGenBatch.PatchFilelist(directorySelected, gameID, filelistFile, shouldBckup);
                        hasPatched = true;
                    }
                    catch (Exception errorOrEx)
                    {
                        taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
                        hasPatched = false;
                    }
                    finally
                    {
                        if (hasPatched)
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show("Selected filelist has been patched with new file paths.\nPlease rebuild the paried white_img archive file", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                AppStatusLabel.Text = "Patched filelist!";
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                        else
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                AppStatusLabel.Text = "Failed to patch filelist!";
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                    }
                });
            }
        }
        #endregion


        private void CoreForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            HandleWhiteBinToolsLogger(false);
        }
    }
}