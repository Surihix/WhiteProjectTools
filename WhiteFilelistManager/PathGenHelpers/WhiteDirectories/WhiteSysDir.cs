using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories
{
    internal class WhiteSysDir
    {
        public static FileCodeOutput ProcessSysPath(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            if (gameID == GameID.xiii)
            {
                return SysPathXIII(virtualPathData, virtualPath);
            }
            else if (gameID == GameID.xiii2)
            {
                return SysPathXIII2(virtualPathData, virtualPath);
            }
            else
            {
                return SysPathXIIILR(virtualPathData, virtualPath);
            }
        }

        #region XIII
        private static FileCodeOutput SysPathXIII(string[] virtualPathData, string virtualPath)
        {
            var fileCodeOutput = new FileCodeOutput();

            var validExtensions = new List<string>
            {
                ".imgb", ".gtex"
            };

            var fileExtn = Path.GetExtension(virtualPath);

            if (!validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidateSysPath(virtualPath, GameID.xiii);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            if (virtualPath.StartsWith(PathGenConstants.SysX360SaveDataEtcSaveIconPath))
            {
                var mainType = 72;

                var fileExtnVal = fileExtn == ".gtex" ? 3 : 4;

                var saveFileNameSplit = Path.GetFileName(virtualPath).Split('_');

                if (saveFileNameSplit.Length < 2)
                {
                    SharedMethods.ErrorInTask($"Specified save path is invalid!\nSpecified Path:\n{virtualPath}");
                }

                var saveID = PathGenMethods.DeriveNumFromString(saveFileNameSplit[1]);
                isValid = PathGenMethods.CheckDerivedNumber(saveID, 99);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified save id 'SAVE_' is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var saveID2 = 0;

                if (saveFileNameSplit.Length > 2)
                {
                    saveID2 = PathGenMethods.DeriveNumFromString(saveFileNameSplit[2]);
                    isValid = PathGenMethods.CheckDerivedNumber(saveID2, 15);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified save id 'SAVE_##_' is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(saveID2, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(saveID, bitIndex);
                bitIndex += 8;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(fileExtnVal, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            return fileCodeOutput;
        }
        #endregion

        #region XIII-2
        private static FileCodeOutput SysPathXIII2(string[] virtualPathData, string virtualPath)
        {
            var fileCodeOutput = new FileCodeOutput();

            var validExtensions = new List<string>
            {
                ".imgb", ".dat"
            };

            var fileExtn = Path.GetExtension(virtualPath);

            if (!validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidateSysPath(virtualPath, GameID.xiii2);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            if (virtualPath == PathGenConstants.SysDlcKeyFilePath)
            {
                fileCodeOutput.FileCode = 4098;
                fileCodeOutput.FileTypeID = 224;
            }

            if (virtualPath.StartsWith(PathGenConstants.SysX360SaveDataUsSaveIconPath))
            {
                var mainType = 8;

                var fileExtnVal = 5;

                var saveID = PathGenMethods.DeriveNumFromString(Path.GetFileName(virtualPath));
                isValid = PathGenMethods.CheckDerivedNumber(saveID, 99);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified save id 'SAVE_' is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(saveID, bitIndex);
                bitIndex += 8;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(fileExtnVal, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 64;
            }

            return fileCodeOutput;
        }
        #endregion

        #region XIII-LR
        private static FileCodeOutput SysPathXIIILR(string[] virtualPathData, string virtualPath)
        {
            var fileCodeOutput = new FileCodeOutput();

            var validExtensions = new List<string>
            {
                ".png", ".dat"
            };

            var fileExtn = Path.GetExtension(virtualPath);

            if (!validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidateSysPath(virtualPath, GameID.xiiilr);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            if (virtualPath == PathGenConstants.SysDlcKeyFilePath)
            {
                fileCodeOutput.FileCode = 4098;
                fileCodeOutput.FileTypeID = 224;
            }

            if (virtualPath.StartsWith(PathGenConstants.SysPs3SaveDataUsSaveIconPath))
            {
                var mainType = 8;

                var fileExtnVal = 3;

                var saveID = PathGenMethods.DeriveNumFromString(Path.GetFileName(virtualPath));
                isValid = PathGenMethods.CheckDerivedNumber(saveID, 99);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified save id 'SAVE_' is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(saveID, bitIndex);
                bitIndex += 8;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(fileExtnVal, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 64;
            }

            return fileCodeOutput;
        }
        #endregion

        private static bool ValidateSysPath(string virtualPath, GameID gameID)
        {
            var isValid = false;

            if (virtualPath == PathGenConstants.SysDlcKeyFilePath)
            {
                if (gameID == GameID.xiii2 || gameID == GameID.xiiilr)
                {
                    isValid = true;
                }
            }
            else if (virtualPath.StartsWith(PathGenConstants.SysX360SaveDataEtcSaveIconPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.SysX360SaveDataUsSaveIconPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.SysPs3SaveDataUsSaveIconPath))
            {
                isValid = true;
            }

            return isValid;
        }
    }
}