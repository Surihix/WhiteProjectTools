using WhiteBinTools_Core.Repack;
using WhiteBinTools_Core.Unpack;
using WhiteBinTools_Core_dll.Support;
using WhiteProjectTools.Support;
using WhiteProjectTools.Support.Structures;
using WhiteProjectTools.WhiteArchiveManager.Support;
using static WhiteBinTools_Core.Support.Enumerators;
using static WhiteProjectTools.WhiteArchiveManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteArchiveManager
{
    public partial class CoreForm : Form
    {
        public CoreForm()
        {
            InitializeComponent();

            LoggingMethods.IsOnThread = false;
            LoggingMethods.StatusTxtBoxObject = StatusTxtBox;

            LoggingMethods.LogStatus("Archive Manager launched!");
        }

        private void EnableDisableGUI(bool isEnabled)
        {
            GameGrpBox.Enabled = isEnabled;
            GameDataGrpBox.Enabled = isEnabled;
            ArchiveGrpBox.Enabled = isEnabled;
            ClearStatusLinkLabel.Enabled = isEnabled;
        }

        private void StartProgressbar()
        {
            ArchiveManagerProgressBar.Style = ProgressBarStyle.Marquee;
        }

        private void StopProgressbar()
        {
            ArchiveManagerProgressBar.Style = ProgressBarStyle.Blocks;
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

        private Voiceover GetVoiceover()
        {
            if (EnVoRadioBtn.Checked)
            {
                return Voiceover.english;
            }
            else
            {
                return Voiceover.japanese;
            }
        }

        private ArchivePlatform GetArchivePlatform()
        {
            if (PS3RadioBtn.Checked)
            {
                return ArchivePlatform.ps3;
            }
            else if (Win32RadioBtn.Checked)
            {
                return ArchivePlatform.win32;
            }
            else
            {
                return ArchivePlatform.x360;
            }
        }

        private bool JapanRegionCheck()
        {
            var isJpnRegionFiles = false;

            if (XIIIRadioBtn.Checked || XIIILRRadioBtn.Checked && JpnVoRadioBtn.Checked)
            {
                var dialogResult = MessageBox.Show("Set compatibility for Japan region files?", "Compatibility", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                isJpnRegionFiles = dialogResult == DialogResult.Yes;
            }

            return isJpnRegionFiles;
        }

        private void UnpackGameDataBtn_Click(object sender, EventArgs e)
        {
            var gameDataDirSelect = new FolderBrowserDialog()
            {
                Description = "Select the game's data folder",
                UseDescriptionForTitle = true,
                AutoUpgradeEnabled = true,
            };

            if (gameDataDirSelect.ShowDialog() == DialogResult.OK)
            {
                var gameID = GetID();
                var voiceOver = GetVoiceover();
                var archivePlatform = GetArchivePlatform();
                var isJpnRegionFiles = JapanRegionCheck();

                LoggingMethods.LogStatus("");
                EnableDisableGUI(false);
                StartProgressbar();
                HandleWhiteBinToolsLogger(true);
                LoggingMethods.IsOnThread = true;

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();
                    var hasUnpacked = false;

                    try
                    {
                        GameDataHelpers.InitiateUnpack(archivePlatform, gameID, gameDataDirSelect.SelectedPath, voiceOver, isJpnRegionFiles);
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
                                MessageBox.Show("Finished unpacking game data!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoggingMethods.LogStatus("Finished unpacking game data!");
                                LoggingMethods.IsOnThread = false;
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
                                LoggingMethods.LogStatus("Failed to unpack game data!");
                                LoggingMethods.IsOnThread = false;
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                    }
                });
            }
        }

        private void UnpkArchiveBtn_Click(object sender, EventArgs e)
        {
            var filelistFile = string.Empty;
            var whiteArchiveFile = string.Empty;
            var hasSelectedBoth = false;

            var filelistSelectOFD = new OpenFileDialog()
            {
                Filter = "Filelist file (*.bin)|*.bin",
                AutoUpgradeEnabled = true,
                Title = "Select a Filelist file"
            };

            if (filelistSelectOFD.ShowDialog() == DialogResult.OK)
            {
                var whiteArchiveSelect = new OpenFileDialog()
                {
                    Filter = "White archive file (*.bin)|*.bin",
                    AutoUpgradeEnabled = true,
                    Title = "Select paired white archive file"
                };

                if (whiteArchiveSelect.ShowDialog() == DialogResult.OK)
                {
                    filelistFile = filelistSelectOFD.FileName;
                    whiteArchiveFile = whiteArchiveSelect.FileName;
                    hasSelectedBoth = true;
                }
            }

            if (hasSelectedBoth)
            {
                var gameID = GetID();

                LoggingMethods.LogStatus("");
                EnableDisableGUI(false);
                StartProgressbar();
                HandleWhiteBinToolsLogger(true);
                LoggingMethods.IsOnThread = true;

                Task.Run(() =>
                {
                    LoggingMethods.IsOnThread = true;
                    var taskErrorException = new TaskErrorException();
                    var hasGenerated = false;

                    GameCode gameCode;

                    if (gameID == GameID.xiii)
                    {
                        gameCode = GameCode.ff131;
                    }
                    else
                    {
                        gameCode = GameCode.ff132;
                    }

                    try
                    {
                        LoggingMethods.LogStatus($"Unpacking archive '{Path.GetFileName(whiteArchiveFile)}'...");
                        UnpackTypeA.UnpackFull(gameCode, filelistFile, whiteArchiveFile);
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
                                MessageBox.Show("Finished unpacking archive!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoggingMethods.LogStatus("Finished unpacking archive!");
                                LoggingMethods.IsOnThread = false;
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
                                LoggingMethods.LogStatus("Failed to unpack archive!");
                                LoggingMethods.IsOnThread = false;
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                    }
                });
            }
        }

        private void BuildArchiveBtn_Click(object sender, EventArgs e)
        {
            var filelistFile = string.Empty;
            var archiveDir = string.Empty;
            var hasSelectedBoth = false;

            var filelistSelectOFD = new OpenFileDialog()
            {
                Filter = "Filelist file (*.bin)|*.bin",
                AutoUpgradeEnabled = true,
                Title = "Select a Filelist file"
            };

            if (filelistSelectOFD.ShowDialog() == DialogResult.OK)
            {
                var archiveDirSelect = new FolderBrowserDialog()
                {
                    Description = "Select folder to generate archive",
                    UseDescriptionForTitle = true,
                    AutoUpgradeEnabled = true,
                };

                if (archiveDirSelect.ShowDialog() == DialogResult.OK)
                {
                    filelistFile = filelistSelectOFD.FileName;
                    archiveDir = archiveDirSelect.SelectedPath;
                    hasSelectedBoth = true;
                }
            }

            if (hasSelectedBoth)
            {
                var gameID = GetID();

                LoggingMethods.LogStatus("");
                EnableDisableGUI(false);
                StartProgressbar();
                HandleWhiteBinToolsLogger(true);
                LoggingMethods.IsOnThread = true;

                Task.Run(() =>
                {
                    LoggingMethods.IsOnThread = true;
                    var taskErrorException = new TaskErrorException();
                    var hasGenerated = false;

                    GameCode gameCode;

                    if (gameID == GameID.xiii)
                    {
                        gameCode = GameCode.ff131;
                    }
                    else
                    {
                        gameCode = GameCode.ff132;
                    }

                    try
                    {
                        LoggingMethods.LogStatus($"Generating archive '{Path.GetFileName(archiveDir)}'...");
                        RepackTypeA.RepackAll(gameCode, filelistFile, archiveDir, false);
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
                                MessageBox.Show("Finished generating archive!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoggingMethods.LogStatus("Finished generating archive!");
                                LoggingMethods.IsOnThread = false;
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
                                LoggingMethods.LogStatus("Failed to generate archive!");
                                LoggingMethods.IsOnThread = false;
                                EnableDisableGUI(true);
                                HandleWhiteBinToolsLogger(false);
                                StopProgressbar();
                            });
                        }
                    }
                });
            }
        }

        private void ClearStatusLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            StatusTxtBox.Clear();
        }

        private void CoreForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            HandleWhiteBinToolsLogger(false);
        }
    }
}