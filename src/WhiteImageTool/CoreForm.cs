using IMGBlibrary_Core.Support;
using WhiteProjectTools.Support;
using WhiteProjectTools.Support.Structures;
using WhiteProjectTools.WhiteImageTool.Support.Structures;

namespace WhiteProjectTools.WhiteImageTool
{
    public partial class CoreForm : Form
    {
        private static DDSData LoadedDDSData = new();

        private static int SelectedImgFaceIndex = 0;
        private static int MaxImgFaceIndex = 0;

        private void ClearImage()
        {
            ImgBox.Image = null;
            ImgNameTxtBox.Text = "";
            DimensionStatusLabel.Text = "W x H : 0 x 0";
            MipsStatusLabel.Text = "Mips : 0";
            FormatStatusLabel.Text = "Format : None";
            TypeStatusLabel.Text = "Type : None";
            FaceIndexLabel.Text = "0";
            FaceTotalLabel.Text = "/ 0";
            PrevFaceBtn.Enabled = false;
            NextFaceBtn.Enabled = false;
            SelectedImgFaceIndex = 0;
            MaxImgFaceIndex = 0;
            R8G8B8A8TypeComboBox.SelectedIndex = 0;
            R8G8B8A8TypeBatchComboBox.SelectedIndex = 0;
            LoadedDDSData = new();
        }

        private static readonly int _msgLength = 120;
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
            ClearImage();
            ImgNameTxtBox.BackColor = SystemColors.Window;
            LogStatus("Tool Opened!");
        }

        private void EnableDisableGUI(bool enabledState)
        {
            FileOption.Enabled = enabledState;
            ImgNameTxtBox.Enabled = enabledState;
            BlockTypeGrpBox.Enabled = enabledState;
            GTEXVerNumUpDown.Enabled = enabledState;
            IMGBPackTypeGrpBox.Enabled = enabledState;
            ConvtImgBtn.Enabled = enabledState;
            ImgTabControl.Enabled = enabledState;

            if (LoadedDDSData.DcmpPixelsPngDataList != null && LoadedDDSData.DcmpPixelsPngDataList.Count > 1)
            {
                PrevFaceBtn.Enabled = enabledState;
                NextFaceBtn.Enabled = enabledState;
            }
        }

        private void StartProgressbar()
        {
            ImgToolProgressBar.Style = ProgressBarStyle.Marquee;
        }

        private void StopProgressbar()
        {
            ImgToolProgressBar.Style = ProgressBarStyle.Blocks;
        }

        private void LoadImageToBox()
        {
            using (var pngStream = new MemoryStream(LoadedDDSData.DcmpPixelsPngDataList[SelectedImgFaceIndex]))
            {
                if (LoadedDDSData.Width > ImgBox.Width || LoadedDDSData.Height > ImgBox.Height)
                {
                    ImgBox.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    ImgBox.SizeMode = PictureBoxSizeMode.CenterImage;
                }

                ImgBox.Image = Image.FromStream(pngStream);
            }
        }

        private void UpdateInfoDataOnLoad(DDSData ddsData)
        {
            ImgNameTxtBox.Text = ddsData.Name;
            DimensionStatusLabel.Text = $"W x H : {ddsData.Width.ToString()} x {ddsData.Height.ToString()}";
            MipsStatusLabel.Text = $"Mips : {ddsData.MipCount.ToString()}";

            switch (ddsData.Format)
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

                case DDSFlags.Format.R8:
                    FormatStatusLabel.Text = "Format : R8";
                    break;

                case DDSFlags.Format.R8G8B8A8:
                    FormatStatusLabel.Text = "Format : R8G8B8A8";
                    break;
            }

            switch (ddsData.SurfaceType)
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

            if (ddsData.SurfaceType == DDSFlags.SurfaceType.Volumemap)
            {
                GTEXVerNumUpDown.Value = 3;
            }
        }


        #region [Single-Mode] Open Image file
        private void OpenImgOption_Click(object sender, EventArgs e)
        {
            var imgSelectOFD = new OpenFileDialog()
            {
                Title = "Select DDS file",
                Filter = "DDS Image files (*.dds)|*.dds",
                AutoUpgradeEnabled = true
            };

            if (imgSelectOFD.ShowDialog() == DialogResult.OK)
            {
                var imgFile = imgSelectOFD.FileName;
                ClearImage();

                LogStatus("Loading image file....");

                EnableDisableGUI(false);
                StartProgressbar();

                Task.Run(() =>
                {
                    var taskErrorException = new TaskErrorException();
                    var hasLoaded = false;
                    var ddsData = new DDSData();

                    try
                    {
                        ddsData = DDSLoader.LoadDDSData(imgFile);
                        hasLoaded = true;

                        BeginInvoke(new Action(() =>
                        {
                            LoadedDDSData = ddsData;
                            MaxImgFaceIndex = LoadedDDSData.DcmpPixelsPngDataList.Count - 1;

                            LoadImageToBox();
                            UpdateInfoDataOnLoad(ddsData);

                            FaceIndexLabel.Text = "1";
                            FaceTotalLabel.Text = $"/ {LoadedDDSData.DcmpPixelsPngDataList.Count.ToString()}";
                        }));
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
        }
        #endregion


        #region [Single-Mode] >>
        private void NextFaceBtn_Click(object sender, EventArgs e)
        {
            if (SelectedImgFaceIndex + 1 > MaxImgFaceIndex)
            {
                return;
            }

            EnableDisableGUI(false);
            SelectedImgFaceIndex++;

            var hasLoaded = false;
            var taskErrorException = new TaskErrorException();

            try
            {

                LoadImageToBox();
                FaceIndexLabel.Text = (SelectedImgFaceIndex + 1).ToString();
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


        #region [Single-Mode] <<
        private void PrevFaceBtn_Click(object sender, EventArgs e)
        {
            if (SelectedImgFaceIndex - 1 < 0)
            {
                return;
            }

            EnableDisableGUI(false);
            SelectedImgFaceIndex--;

            var hasLoaded = false;
            var taskErrorException = new TaskErrorException();

            try
            {
                LoadImageToBox();
                FaceIndexLabel.Text = (SelectedImgFaceIndex + 1).ToString();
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

        private void ClearImgOption_Click(object sender, EventArgs e)
        {
            ClearImage();
            LogStatus("Cleared image!");
        }
        #endregion


        #region [Single-Mode] Convert Image
        private void ConvtImgBtn_Click(object sender, EventArgs e)
        {
            if (LoadedDDSData.DcmpPixelsPngDataList == null)
            {
                return;
            }

            if (LoadedDDSData.DcmpPixelsPngDataList.Count == 0)
            {
                return;
            }

            LogStatus("Converting image file....");
            EnableDisableGUI(false);

            var hasConverted = false;
            var ddsDataLoaded = LoadedDDSData;

            var imgbPath = string.Empty;

            if (ExistingIMGBRadioBtn.Checked)
            {
                var imgbFileDialog = new OpenFileDialog()
                {
                    Title = "Select IMGB file",
                    Filter = "IMGB files (*.imgb)|*.imgb",
                    AutoUpgradeEnabled = true
                };

                if (imgbFileDialog.ShowDialog() == DialogResult.OK)
                {
                    imgbPath = imgbFileDialog.FileName;
                }
                else
                {
                    MessageBox.Show("An existing IMGB file wasn't selected", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LogStatus("Existing IMGB file not selected!");

                    EnableDisableGUI(true);
                    return;
                }
            }

            var converterOptions = new ConverterOptions()
            {
                OutFileName = ddsDataLoaded.Name.Replace("_cbmap", "").Replace("_volume", ""),
                IMGBPath = imgbPath,
                BlockType = GenTypeRadioBtn.Checked == true ? ConverterFlags.BlockType.TXB : ConverterFlags.BlockType.VTEX,
                IsNewIMGB = NewIMGBRadioBtn.Checked,
                GTEXVersion = (byte)GTEXVerNumUpDown.Value,
                R8G8B8A8Type = R8G8B8A8TypeComboBox.SelectedItem.ToString(),
            };

            var taskErrorException = new TaskErrorException();
            StartProgressbar();

            Task.Run(() =>
            {
                try
                {
                    DDSConverter.ConverterMain(ddsDataLoaded, converterOptions);
                    IMGBLibraryHandler.EndCurrentLibrarySession();

                    hasConverted = true;
                }
                catch (Exception errorOrEx)
                {
                    taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
                }
                finally
                {
                    if (hasConverted)
                    {
                        BeginInvoke(() =>
                        {
                            MessageBox.Show("Successfully converted image file!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LogStatus("Finished converting image file!");
                            EnableDisableGUI(true);
                            StopProgressbar();
                        });
                    }
                    else
                    {
                        BeginInvoke(() =>
                        {
                            if (!hasConverted)
                            {
                                LogStatus("Failed to convert image file!");
                            }

                            EnableDisableGUI(true);
                            StopProgressbar();
                        });
                    }
                }
            });
        }
        #endregion


        #region [Batch-Mode] Global settings
        private void UseGlobalSettingsRadioBtn_CheckedChanged(object sender, EventArgs e)
        {
            GlobalSettingsGrpBox.Enabled = true;
        }

        private void UseInfoJSONRadioBtn_CheckedChanged(object sender, EventArgs e)
        {
            GlobalSettingsGrpBox.Enabled = false;
        }
        #endregion


        #region [Batch-Mode] Browse
        private void BatchImgDirBrowseBtn_Click(object sender, EventArgs e)
        {
            var imgDirSelect = new FolderBrowserDialog()
            {
                Description = "Select directory containing DDS image files",
                UseDescriptionForTitle = true,
                AutoUpgradeEnabled = true,
            };

            if (imgDirSelect.ShowDialog() == DialogResult.OK)
            {
                ImgDirTxtBox.Text = imgDirSelect.SelectedPath;
            }
        }
        #endregion


        #region [Batch-Mode] Convert Image Batch
        private void ConvtImgBatchBtn_Click(object sender, EventArgs e)
        {
            var imgDir = ImgDirTxtBox.Text;

            if (string.IsNullOrEmpty(imgDir))
            {
                return;
            }

            if (!Directory.Exists(imgDir))
            {
                return;
            }

            LogStatus("Converting image files....");
            EnableDisableGUI(false);

            var hasConverted = false;
            var taskErrorException = new TaskErrorException();
            StartProgressbar();

            Task.Run(() =>
            {
                try
                {
                    if (UseInfoJSONRadioBtn.Checked)
                    {
                        var batchModeJsonFile = Path.Combine(imgDir, "batch_mode.json");

                        if (!File.Exists(batchModeJsonFile))
                        {
                            SharedMethods.ErrorInTask("Missing 'batch_mode.json' file in the selected image directory!");
                        }

                        DDSBatchConverter.ConvertWithInfoFromJSON(imgDir);
                    }
                    else
                    {
                        var batchModeGlobalSettings = new BatchGlobalSettings()
                        {
                            BlockType = GenTypeBatchRadioBtn.Checked == true ? ConverterFlags.BlockType.TXB : ConverterFlags.BlockType.VTEX,
                            GTEXVersion = (byte)GTEXVerBatchNumUpDown.Value,
                            IsNewIMGB = NewIMGBRadioBtn.Checked,
                            R8G8B8A8Type = R8G8B8A8TypeBatchComboBox.SelectedItem.ToString(),
                        };

                        DDSBatchConverter.ConvertWithGlobalSettings(imgDir, batchModeGlobalSettings);
                    }

                    hasConverted = true;
                }
                catch (Exception errorOrEx)
                {
                    taskErrorException = SharedMethods.GetTaskErrorException(errorOrEx);
                }
                finally
                {
                    if (hasConverted)
                    {
                        BeginInvoke(() =>
                        {
                            MessageBox.Show("Successfully converted image files!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LogStatus("Finished converting image files!");
                            EnableDisableGUI(true);
                            StopProgressbar();
                        });
                    }
                    else
                    {
                        BeginInvoke(() =>
                        {
                            MessageBox.Show(taskErrorException.ErrorMsg, taskErrorException.Kind, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            LogStatus("Failed to convert image files!");
                            EnableDisableGUI(true);
                            StopProgressbar();
                        });
                    }
                }
            });
        }
        #endregion


        private void CoreForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            IMGBLibraryHandler.EndCurrentLibrarySession();
        }
    }
}