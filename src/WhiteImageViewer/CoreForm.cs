using IMGBlibrary_Core.Support;
using WhiteProjectTools.Support;
using WhiteProjectTools.Support.Structures;
using WhiteProjectTools.WhiteImageViewer.Support.Structures;

namespace WhiteProjectTools.WhiteImageViewer
{
    public partial class CoreForm : Form
    {
        private static string GroupedIMGBFile = string.Empty;

        private static readonly List<DDSData> LoadedDDSDataList = new();
        private static DDSData CurrentLoadedDDSData = new();

        private static int SelectedImgIndex = 0;

        private static int SelectedFaceIndex = 0;
        private static int MaxImgFaceIndex = 0;


        private void ClearViewer()
        {
            ImgBox.Image = null;
            ImgBox.BackColor = SystemColors.Window;
            DimensionStatusLabel.Text = "W x H : 0 x 0";
            MipsStatusLabel.Text = "Mips : 0";
            FormatStatusLabel.Text = "Format : None";
            TypeStatusLabel.Text = "Type : None";
            GroupedIMGBFile = string.Empty;
            LoadedDDSDataList.Clear();
            ImgListBox.Items.Clear();
            ImgNameTxtBox.Text = "Image Name";
            ImgGroupTxtBox.Text = "Image Group";
            PrevFaceBtn.Enabled = false;
            NextFaceBtn.Enabled = false;
            SelectedImgIndex = 0;
            SelectedFaceIndex = 0;
            MaxImgFaceIndex = 0;
            FaceIndexLabel.Text = "0";
            FaceTotalLabel.Text = "/0";
            CurrentLoadedDDSData = new();
            ImgBox.ContextMenuStrip = null;
        }

        private static readonly int _msgLength = 105;
        public void LogStatus(string msg)
        {
            int msgSize;
            if ((msgSize = msg.Length) < _msgLength)
            {
                var padAmount = _msgLength - msgSize;
                var paddedString = new string(' ', padAmount);
                msg += paddedString;
            }

            StatusStripLabel.Text = msg;
        }

        public CoreForm()
        {
            InitializeComponent();
            ClearViewer();
            ImgNameTxtBox.BackColor = SystemColors.Window;
            ImgGroupTxtBox.BackColor = SystemColors.Window;
            LogStatus("Viewer Launched!");
        }

        private void EnableDisableGUI(bool enabledState)
        {
            if (CurrentLoadedDDSData.DcmpPixelsPngDataList != null && CurrentLoadedDDSData.DcmpPixelsPngDataList.Count > 1)
            {
                PrevFaceBtn.Enabled = enabledState;
                NextFaceBtn.Enabled = enabledState;
            }

            FileToolStripMenuItem.Enabled = enabledState;
        }

        private void StartProgressbar()
        {
            ImgViewerProgressBar.Style = ProgressBarStyle.Marquee;
        }

        private void StopProgressbar()
        {
            ImgViewerProgressBar.Style = ProgressBarStyle.Blocks;
        }

        private void LoadImageToBox()
        {
            using (var pngStream = new MemoryStream(CurrentLoadedDDSData.DcmpPixelsPngDataList[SelectedFaceIndex]))
            {
                if (CurrentLoadedDDSData.Width > ImgBox.Width || CurrentLoadedDDSData.Height > ImgBox.Height)
                {
                    ImgBox.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    ImgBox.SizeMode = PictureBoxSizeMode.CenterImage;
                }

                if (CurrentLoadedDDSData.SurfaceType == DDSFlags.SurfaceType.Cubemap)
                {
                    ImgBox.BackColor = SystemColors.ControlText;
                }
                else
                {
                    ImgBox.BackColor = SystemColors.Window;
                }

                ImgBox.Image = Image.FromStream(pngStream);
                ImgBox.ContextMenuStrip = ImgBoxMenuStrip;
            }
        }

        private void UpdateInfoDataOnLoad()
        {
            ImgNameTxtBox.Text = $"{CurrentLoadedDDSData.Name}.dds";

            var appendFace = CurrentLoadedDDSData.SurfaceType == DDSFlags.SurfaceType.Cubemap ? " (Face)" : "";
            DimensionStatusLabel.Text = $"W x H : {CurrentLoadedDDSData.Width.ToString()} x {CurrentLoadedDDSData.Height.ToString()}{appendFace}";

            MipsStatusLabel.Text = $"Mips : {CurrentLoadedDDSData.MipCount.ToString()}";

            switch (CurrentLoadedDDSData.Format)
            {
                case DDSFlags.Format.BC1:
                    FormatStatusLabel.Text = "Format : DXT1";
                    break;

                case DDSFlags.Format.BC2:
                    FormatStatusLabel.Text = "Format : DXT3";
                    break;

                case DDSFlags.Format.BC3:
                    FormatStatusLabel.Text = "Format : DXT5";
                    break;

                case DDSFlags.Format.R8G8B8A8:
                    FormatStatusLabel.Text = "Format : R8G8B8A8";
                    break;

                case DDSFlags.Format.R8:
                    FormatStatusLabel.Text = "Format : R8";
                    break;
            }

            switch (CurrentLoadedDDSData.SurfaceType)
            {
                case DDSFlags.SurfaceType.Classic:
                    TypeStatusLabel.Text = "Type : Classic";
                    break;

                case DDSFlags.SurfaceType.Cubemap:
                    TypeStatusLabel.Text = "Type : Cubemap";
                    break;

                case DDSFlags.SurfaceType.Volumemap:
                    TypeStatusLabel.Text = "Type : Volumemap";
                    break;
            }
        }

        private void LoadUngroupedImage(byte[] headerBlockData, string headerBlockName)
        {
            ClearViewer();
            LogStatus("Loading image file....");

            EnableDisableGUI(false);
            StartProgressbar();

            Task.Run(() =>
            {
                var taskErrorException = new TaskErrorException();
                var hasLoaded = false;

                try
                {
                    var ddsData = ImgLoader.LoadImageFile(headerBlockData, headerBlockName, IMGBSelectOFD.FileName);
                    IMGBLibraryHandler.EndCurrentLibrarySession();

                    hasLoaded = true;

                    BeginInvoke(new Action(() =>
                    {
                        LoadedDDSDataList.Add(ddsData);
                        ImgListBox.Items.Add($"{ddsData.Name}.dds");

                        ImgGroupTxtBox.Text = "Ungrouped";

                        CurrentLoadedDDSData = LoadedDDSDataList[0];
                        ImgListBox.SelectedIndex = SelectedImgIndex;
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
                            LogStatus("Finished loading image file!");
                            EnableDisableGUI(true);
                            StopProgressbar();
                        });
                    }
                    else
                    {
                        BeginInvoke(() =>
                        {
                            MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            LogStatus("Failed to load image file!");
                            EnableDisableGUI(true);
                            StopProgressbar();
                        });
                    }
                }
            });
        }

        private static bool LoadGroupedIMGBFile(string groupedFile, string groupedFileType)
        {
            var isPresent = false;

            GroupedIMGBFile = Path.Combine(Path.GetDirectoryName(groupedFile), $"{Path.GetFileNameWithoutExtension(groupedFile)}.imgb");

            if (File.Exists(GroupedIMGBFile))
            {
                isPresent = true;
            }
            else
            {
                MessageBox.Show($"Paried IMGB file '{Path.GetFileName(GroupedIMGBFile)}' does not exist!\nPlease ensure that the IMGB file is present next to the selected {groupedFileType} file", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                GroupedIMGBFile = string.Empty;
            }

            return isPresent;
        }

        private void LoadGroupedImage(List<DDSData> ddsDataList, string groupedFileName)
        {
            foreach (var ddsData in ddsDataList)
            {
                LoadedDDSDataList.Add(ddsData);
                ImgListBox.Items.Add($"{ddsData.Name}.dds");
            }

            ImgGroupTxtBox.Text = $"{Path.GetFileName(groupedFileName)}";

            CurrentLoadedDDSData = LoadedDDSDataList[0];
            ImgListBox.SelectedIndex = SelectedImgIndex;
        }

        private static readonly OpenFileDialog IMGBSelectOFD = new()
        {
            Title = "Select IMGB file",
            Filter = "IMGB files (*.imgb)|*.imgb",
            AutoUpgradeEnabled = true
        };

        #region Open BIN_IMGB
        private void OpenBINIMGBOption_Click(object sender, EventArgs e)
        {
            var hasLoadedBoth = false;

            var binSelectOFD = new OpenFileDialog()
            {
                Title = "Select BIN file",
                Filter = "BIN files (*.bin)|*.bin",
                AutoUpgradeEnabled = true
            };

            var groupedIMGBFile = string.Empty;

            if (binSelectOFD.ShowDialog() == DialogResult.OK)
            {
                var hasLoadedIMGB = LoadGroupedIMGBFile(binSelectOFD.FileName, "bin");

                if (hasLoadedIMGB)
                {
                    groupedIMGBFile = GroupedIMGBFile;
                    hasLoadedBoth = true;
                }
            }

            if (hasLoadedBoth)
            {
                ClearViewer();
                LogStatus("Loading image file(s) from BIN_IMGB....");

                EnableDisableGUI(false);
                StartProgressbar();

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();
                    var hasLoaded = false;

                    try
                    {
                        var imgHeaderBlocks = WPDHelpers.GetImgHeaderBlocks(binSelectOFD.FileName);
                        var ddsDataList = ImgLoader.LoadImageDataBatch(imgHeaderBlocks, groupedIMGBFile);
                        hasLoaded = true;

                        BeginInvoke(new Action(() =>
                        {
                            LoadGroupedImage(ddsDataList, binSelectOFD.FileName);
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
                                LogStatus("Finished loading image file(s) from BIN_IMGB!");
                                EnableDisableGUI(true);
                                StopProgressbar();
                            });
                        }
                        else
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                LogStatus("Failed to load image file(s) from BIN_IMGB!");
                                EnableDisableGUI(true);
                                StopProgressbar();
                            });
                        }
                    }
                });
            }
        }
        #endregion

        #region Open TXB/TXBH_IMGB
        private void OpenTXBIMGBOption_Click(object sender, EventArgs e)
        {
            var hasSelectedBoth = false;

            var txbSelectOFD = new OpenFileDialog()
            {
                Title = "Select TXB file",
                Filter = "TXB files (*.txb;*.txbh)|*.txb;*.txbh",
                AutoUpgradeEnabled = true
            };

            if (txbSelectOFD.ShowDialog() == DialogResult.OK)
            {
                if (IMGBSelectOFD.ShowDialog() == DialogResult.OK)
                {
                    hasSelectedBoth = true;
                }
            }

            if (hasSelectedBoth)
            {
                LoadUngroupedImage(File.ReadAllBytes(txbSelectOFD.FileName), Path.GetFileName(txbSelectOFD.FileName));
            }
        }
        #endregion

        #region Open VTEX_IMGB
        private void OpenVTEXIMGBOption_Click(object sender, EventArgs e)
        {
            var hasSelectedBoth = false;

            var vtexSelectOFD = new OpenFileDialog()
            {
                Title = "Select VTEX file",
                Filter = "VTEX files (*.vtex)|*.vtex",
                AutoUpgradeEnabled = true
            };

            if (vtexSelectOFD.ShowDialog() == DialogResult.OK)
            {
                if (IMGBSelectOFD.ShowDialog() == DialogResult.OK)
                {
                    hasSelectedBoth = true;
                }
            }

            if (hasSelectedBoth)
            {
                LoadUngroupedImage(File.ReadAllBytes(vtexSelectOFD.FileName), Path.GetFileName(vtexSelectOFD.FileName));
            }
        }
        #endregion

        #region Open TRB_IMGB
        private void OpenTRBIMGBoption_Click(object sender, EventArgs e)
        {
            var hasLoadedBoth = false;

            var trbSelectOFD = new OpenFileDialog()
            {
                Title = "Select TRB file",
                Filter = "TRB files (*.trb)|*.trb",
                AutoUpgradeEnabled = true
            };

            var groupedIMGBFile = string.Empty;

            if (trbSelectOFD.ShowDialog() == DialogResult.OK)
            {
                var hasLoadedIMGB = LoadGroupedIMGBFile(trbSelectOFD.FileName, "trb");

                if (hasLoadedIMGB)
                {
                    groupedIMGBFile = GroupedIMGBFile;
                    hasLoadedBoth = true;
                }
            }

            if (hasLoadedBoth)
            {
                ClearViewer();
                LogStatus("Loading image file(s) from TRB_IMGB....");

                EnableDisableGUI(false);
                StartProgressbar();

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();
                    var hasLoaded = false;

                    try
                    {
                        var imgHeaderBlocks = TRBHelpers.GetImgHeaderBlocks(trbSelectOFD.FileName);
                        var ddsDataList = ImgLoader.LoadImageDataBatch(imgHeaderBlocks, groupedIMGBFile);
                        hasLoaded = true;

                        BeginInvoke(new Action(() =>
                        {
                            LoadGroupedImage(ddsDataList, trbSelectOFD.FileName);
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
                                LogStatus("Finished loading image file(s) from TRB_IMGB!");
                                EnableDisableGUI(true);
                                StopProgressbar();
                            });
                        }
                        else
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                LogStatus("Failed to load image file(s) from TRB_IMGB!");
                                EnableDisableGUI(true);
                                StopProgressbar();
                            });
                        }
                    }
                });
            }
        }
        #endregion

        #region Open XGR_IMGB
        private void OpenXGRIMGBOption_Click(object sender, EventArgs e)
        {
            var hasLoadedBoth = false;

            var xgrSelectOFD = new OpenFileDialog()
            {
                Title = "Select XGR file",
                Filter = "XGR files (*.xgr)|*.xgr",
                AutoUpgradeEnabled = true
            };

            var groupedIMGBFile = string.Empty;

            if (xgrSelectOFD.ShowDialog() == DialogResult.OK)
            {
                var hasLoadedIMGB = LoadGroupedIMGBFile(xgrSelectOFD.FileName, "xgr");

                if (hasLoadedIMGB)
                {
                    groupedIMGBFile = GroupedIMGBFile;
                    hasLoadedBoth = true;
                }
            }

            if (hasLoadedBoth)
            {
                ClearViewer();
                LogStatus("Loading image file(s) from XGR_IMGB....");

                EnableDisableGUI(false);
                StartProgressbar();

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();
                    var hasLoaded = false;

                    try
                    {
                        var imgHeaderBlocks = WPDHelpers.GetImgHeaderBlocks(xgrSelectOFD.FileName);
                        var ddsDataList = ImgLoader.LoadImageDataBatch(imgHeaderBlocks, groupedIMGBFile);
                        hasLoaded = true;

                        BeginInvoke(new Action(() =>
                        {
                            LoadGroupedImage(ddsDataList, xgrSelectOFD.FileName);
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
                                LogStatus("Finished loading image file(s) from XGR_IMGB!");
                                EnableDisableGUI(true);
                                StopProgressbar();
                            });
                        }
                        else
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                LogStatus("Failed to load image file(s) from XGR_IMGB!");
                                EnableDisableGUI(true);
                                StopProgressbar();
                            });
                        }
                    }
                });
            }
        }
        #endregion

        #region Open XFV_IMGB
        private void OpenXFVIMGBOption_Click(object sender, EventArgs e)
        {
            var hasLoadedBoth = false;

            var xfvSelectOFD = new OpenFileDialog()
            {
                Title = "Select XFV file",
                Filter = "XFV files (*.xfv)|*.xfv",
                AutoUpgradeEnabled = true
            };

            var groupedIMGBFile = string.Empty;

            if (xfvSelectOFD.ShowDialog() == DialogResult.OK)
            {
                var hasLoadedIMGB = LoadGroupedIMGBFile(xfvSelectOFD.FileName, "xfv");

                if (hasLoadedIMGB)
                {
                    groupedIMGBFile = GroupedIMGBFile;
                    hasLoadedBoth = true;
                }
            }

            if (hasLoadedBoth)
            {
                ClearViewer();
                LogStatus("Loading image file(s) from XFV_IMGB....");

                EnableDisableGUI(false);
                StartProgressbar();

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();
                    var hasLoaded = false;

                    try
                    {
                        var imgHeaderBlocks = WPDHelpers.GetImgHeaderBlocks(xfvSelectOFD.FileName);
                        var ddsDataList = ImgLoader.LoadImageDataBatch(imgHeaderBlocks, groupedIMGBFile);
                        hasLoaded = true;

                        BeginInvoke(new Action(() =>
                        {
                            LoadGroupedImage(ddsDataList, xfvSelectOFD.FileName);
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
                                LogStatus("Finished loading image file(s) from XFV_IMGB!");
                                EnableDisableGUI(true);
                                StopProgressbar();
                            });
                        }
                        else
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                LogStatus("Failed to load image file(s) from XFV_IMGB!");
                                EnableDisableGUI(true);
                                StopProgressbar();
                            });
                        }
                    }
                });
            }
        }
        #endregion

        #region Open XWB_IMGB
        private void OpenXWBIMGBOption_Click(object sender, EventArgs e)
        {
            var hasLoadedBoth = false;

            var xwbSelectOFD = new OpenFileDialog()
            {
                Title = "Select XWB file",
                Filter = "XWB files (*.xwb)|*.xwb",
                AutoUpgradeEnabled = true
            };

            var groupedIMGBFile = string.Empty;

            if (xwbSelectOFD.ShowDialog() == DialogResult.OK)
            {
                var hasLoadedIMGB = LoadGroupedIMGBFile(xwbSelectOFD.FileName, "xwb");

                if (hasLoadedIMGB)
                {
                    groupedIMGBFile = GroupedIMGBFile;
                    hasLoadedBoth = true;
                }
            }

            if (hasLoadedBoth)
            {
                ClearViewer();
                LogStatus("Loading image file(s) from XWB_IMGB....");

                EnableDisableGUI(false);
                StartProgressbar();

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();
                    var hasLoaded = false;

                    try
                    {
                        var imgHeaderBlocks = WPDHelpers.GetImgHeaderBlocks(xwbSelectOFD.FileName);
                        var ddsDataList = ImgLoader.LoadImageDataBatch(imgHeaderBlocks, groupedIMGBFile);
                        hasLoaded = true;

                        BeginInvoke(new Action(() =>
                        {
                            LoadGroupedImage(ddsDataList, xwbSelectOFD.FileName);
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
                                LogStatus("Finished loading image file(s) from XWB_IMGB!");
                                EnableDisableGUI(true);
                                StopProgressbar();
                            });
                        }
                        else
                        {
                            BeginInvoke(() =>
                            {
                                MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                LogStatus("Failed to load image file(s) from XWB_IMGB!");
                                EnableDisableGUI(true);
                                StopProgressbar();
                            });
                        }
                    }
                });
            }
        }
        #endregion

        #region Open IMGB
        private void OpenIMGBOption_Click(object sender, EventArgs e)
        {
            if (IMGBSelectOFD.ShowDialog() == DialogResult.OK)
            {
                var imgbLoadForm = new IMGBLoadForm(IMGBSelectOFD.FileName);
                imgbLoadForm.ShowDialog();
                var headerBlockData = imgbLoadForm.HeaderBlockData;

                var saveData = MessageBox.Show("Would you like to save the info to a txbh file?", "Save Info?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (saveData == DialogResult.Yes)
                {
                    var headerBlockFile = Path.Combine(Path.GetDirectoryName(IMGBSelectOFD.FileName), $"{Path.GetFileNameWithoutExtension(IMGBSelectOFD.FileName)}.txbh");
                    File.WriteAllBytes(headerBlockFile, headerBlockData);
                }

                LoadUngroupedImage(headerBlockData, Path.GetFileName(IMGBSelectOFD.FileName));
            }
        }
        #endregion

        #region Save Image As...
        private void SaveImgAsOption_Click(object sender, EventArgs e)
        {
            var saveImgDialog = new SaveFileDialog()
            {
                Title = "Save Image file",
                Filter = "Portable Network Graphics (*.png)|*.png|Direct Draw Surface (*.dds)|*.dds",
                FileName = CurrentLoadedDDSData.Name,
                AddExtension = true,
                OverwritePrompt = true,
                RestoreDirectory = true,
                AutoUpgradeEnabled = true
            };

            if (saveImgDialog.ShowDialog() == DialogResult.OK)
            {
                SharedMethods.IfFileExistsDel(saveImgDialog.FileName);

                switch (saveImgDialog.FilterIndex)
                {
                    case 1:
                        var imgType = LoadedDDSDataList[SelectedImgIndex].SurfaceType;

                        if (imgType == DDSFlags.SurfaceType.Cubemap)
                        {
                            MessageBox.Show("The loaded image is a manually stitched Cubemap image and the saved png file will be this stitched image.\nUse this file only for viewing purpose!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                        if (imgType == DDSFlags.SurfaceType.Volumemap)
                        {
                            MessageBox.Show("The loaded image is part of a Volumemap image.\nOnly the currently visible face will be saved as a png file!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                        ImgBox.Image.Save(saveImgDialog.FileName, System.Drawing.Imaging.ImageFormat.Png);
                        break;

                    case 2:
                        using (var ddsStream = new FileStream(saveImgDialog.FileName, FileMode.CreateNew, FileAccess.Write))
                        {
                            var imgData = LoadedDDSDataList[SelectedImgIndex].ImageFileData;

                            ddsStream.Seek(0, SeekOrigin.Begin);
                            ddsStream.Write(imgData, 0, imgData.Length);
                        }
                        break;
                }

                LogStatus("Saved image!");
            }
        }
        #endregion

        private void ClearViewerOption_Click(object sender, EventArgs e)
        {
            ClearViewer();
            LogStatus("Cleared viewer!");
        }

        #region ImgListBox Control
        private void ImgListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedImgIndex = ImgListBox.SelectedIndex;
            EnableDisableGUI(false);

            ImgControl();

            EnableDisableGUI(true);
        }

        private void ImgControl()
        {
            CurrentLoadedDDSData = LoadedDDSDataList[SelectedImgIndex];
            SelectedFaceIndex = 0;
            MaxImgFaceIndex = CurrentLoadedDDSData.DcmpPixelsPngDataList.Count - 1;

            LoadImageToBox();
            UpdateInfoDataOnLoad();

            FaceIndexLabel.Text = "1";
            FaceTotalLabel.Text = $"/{CurrentLoadedDDSData.DcmpPixelsPngDataList.Count.ToString()}";
        }
        #endregion

        #region Face Control
        private void NextFaceBtn_Click(object sender, EventArgs e)
        {
            if (SelectedFaceIndex + 1 > MaxImgFaceIndex)
            {
                return;
            }

            EnableDisableGUI(false);
            SelectedFaceIndex++;

            var hasLoaded = false;
            var taskErrorException = new TaskErrorException();

            try
            {
                LoadImageToBox();
                FaceIndexLabel.Text = (SelectedFaceIndex + 1).ToString();
                hasLoaded = true;
            }
            catch (Exception errorOrEx)
            {
                taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
            }
            finally
            {
                if (!hasLoaded)
                {
                    MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                EnableDisableGUI(true);
            }
        }

        private void PrevFaceBtn_Click(object sender, EventArgs e)
        {
            if (SelectedFaceIndex - 1 < 0)
            {
                return;
            }

            EnableDisableGUI(false);
            SelectedFaceIndex--;

            var hasLoaded = false;
            var taskErrorException = new TaskErrorException();

            try
            {
                LoadImageToBox();
                FaceIndexLabel.Text = (SelectedFaceIndex + 1).ToString();
                hasLoaded = true;
            }
            catch (Exception errorOrEx)
            {
                taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
            }
            finally
            {
                if (!hasLoaded)
                {
                    MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                EnableDisableGUI(true);
            }
        }
        #endregion

        private void CoreForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            IMGBLibraryHandler.EndCurrentLibrarySession();
        }
    }
}