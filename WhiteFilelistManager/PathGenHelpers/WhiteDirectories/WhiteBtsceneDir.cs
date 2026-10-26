using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories
{
    internal class WhiteBtsceneDir
    {
        private static readonly string[] _validExtensions = new string[2]
        {
            ".bin", ".wdb"
        };

        public static FileCodeOutput ProcessBtscenePath(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            if (gameID == GameID.xiii)
            {
                return BtscenePathXIII(virtualPathData, virtualPath, gameID);
            }
            else if (gameID == GameID.xiii2)
            {
                return BtscenePathXIII2(virtualPathData, virtualPath, gameID);
            }
            else
            {
                return BtscenePathXIIILR(virtualPathData, virtualPath, gameID);
            }
        }

        #region XIII
        private static FileCodeOutput BtscenePathXIII(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (fileExtn != ".wdb")
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            if (!virtualPath.StartsWith(PathGenConstants.BtsceneWdbEntryPath))
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var mainType = 11;

            var categoryVal = 2;

            var btsceneEntryID = PathGenMethods.DeriveNumFromString(virtualPathData[3]);
            var isValid = PathGenMethods.CheckDerivedNumber(btsceneEntryID, 65535);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified btscene ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
            }

            btsceneEntryID++;

            if (btsceneEntryID > 65535)
            {
                SharedMethods.ErrorInTask($"Specified btscene ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
            }

            long fileCodeMerged = 0;
            var bitIndex = 0;

            // 16 bits
            fileCodeMerged = fileCodeMerged.MergeBits(btsceneEntryID, bitIndex);
            bitIndex += 16;

            // 10 bits
            fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
            bitIndex += 10;

            // 2 bits
            fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
            bitIndex += 2;

            // 4 bits
            fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

            fileCodeOutput.FileCode = (uint)fileCodeMerged;

            return fileCodeOutput;
        }
        #endregion

        #region XIII-2
        private static FileCodeOutput BtscenePathXIII2(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (!_validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidateBtscenePath(virtualPath, gameID);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            if (virtualPath.StartsWith(PathGenConstants.BtscenePackClbPath))
            {
                if (virtualPathData[2] == "clb" && virtualPathData[3].StartsWith("z"))
                {
                    var categoryVal = 1;

                    var category2Val = 2;

                    var zoneID = PathGenMethods.DeriveNumFromString(virtualPathData[3]);
                    isValid = PathGenMethods.CheckDerivedNumber(zoneID, 998);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified zone ID is too large!\nSpecified Path:\n{virtualPath}");
                    }

                    long fileCodeMerged = 0;
                    var bitIndex = 0;

                    // 15 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(zoneID, bitIndex);
                    bitIndex += 15;

                    // 9 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(category2Val, bitIndex);
                    bitIndex += 9;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                    fileCodeOutput.FileTypeID = 64;
                }
                else if (!virtualPath.EndsWith("vwx.bin"))
                {
                    var letter = virtualPathData[3][0];
                    var letterIndexVal = 0;

                    if (PathGenConstants.LettersList.Contains(letter))
                    {
                        letterIndexVal = Array.IndexOf(PathGenConstants.LettersList, letter);
                    }

                    var fileID = PathGenMethods.DeriveNumFromString(virtualPathData[3]);
                    isValid = PathGenMethods.CheckDerivedNumber(fileID, 999);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified file ID is too large!\nSpecified Path:\n{virtualPath}");
                    }

                    var paddingVal = short.MaxValue;

                    long fileCodeMerged = 0;
                    var bitIndex = 0;

                    // 15 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(paddingVal, bitIndex);
                    bitIndex += 15;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(fileID, bitIndex);
                    bitIndex += 12;

                    // 5 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(letterIndexVal, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                    fileCodeOutput.FileTypeID = 178;
                }
                else
                {
                    SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
                }
            }

            if (virtualPath.StartsWith(PathGenConstants.BtscenePackWdbPath))
            {
                var letter = virtualPathData[3][0];
                var letterIndexVal = 0;

                if (PathGenConstants.LettersList.Contains(letter))
                {
                    letterIndexVal = Array.IndexOf(PathGenConstants.LettersList, letter) + 1;
                }

                var fileID = PathGenMethods.DeriveNumFromString(virtualPathData[3]);
                isValid = PathGenMethods.CheckDerivedNumber(fileID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified file ID is too large!\nSpecified Path:\n{virtualPath}");
                }

                var paddingVal = short.MaxValue;

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 15 bits
                fileCodeMerged = fileCodeMerged.MergeBits(paddingVal, bitIndex);
                bitIndex += 15;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(fileID, bitIndex);
                bitIndex += 12;

                // 5 bits
                fileCodeMerged = fileCodeMerged.MergeBits(letterIndexVal, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 177;
            }

            if (virtualPath.StartsWith(PathGenConstants.BtsceneWdbEntryPath))
            {
                var categoryVal = 2;

                var btsceneEntryID = PathGenMethods.DeriveNumFromString(virtualPathData[3]);
                isValid = PathGenMethods.CheckDerivedNumber(btsceneEntryID, 65535);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified btscene ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                btsceneEntryID++;

                if (btsceneEntryID > 65535)
                {
                    SharedMethods.ErrorInTask($"Specified btscene ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 16 bits
                fileCodeMerged = fileCodeMerged.MergeBits(btsceneEntryID, bitIndex);
                bitIndex += 16;

                // 10 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 10;

                // 6 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 176;
            }

            return fileCodeOutput;
        }
        #endregion

        #region XIII-LR
        private static FileCodeOutput BtscenePathXIIILR(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (!_validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidateBtscenePath(virtualPath, gameID);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            if (virtualPath.StartsWith(PathGenConstants.BtscenePackWdbPath))
            {
                var letter = virtualPathData[3][0];
                var letterIndexVal = 0;

                if (PathGenConstants.LettersList.Contains(letter))
                {
                    letterIndexVal = Array.IndexOf(PathGenConstants.LettersList, letter) + 1;
                }

                var fileID = PathGenMethods.DeriveNumFromString(virtualPathData[3]);
                isValid = PathGenMethods.CheckDerivedNumber(fileID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified file ID is too large!\nSpecified Path:\n{virtualPath}");
                }

                var paddingVal = short.MaxValue;

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 15 bits
                fileCodeMerged = fileCodeMerged.MergeBits(paddingVal, bitIndex);
                bitIndex += 15;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(fileID, bitIndex);
                bitIndex += 12;

                // 5 bits
                fileCodeMerged = fileCodeMerged.MergeBits(letterIndexVal, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 177;
            }

            if (virtualPath.StartsWith(PathGenConstants.BtsceneWdbEntryPath))
            {
                var categoryVal = 2;

                var btsceneEntryID = PathGenMethods.DeriveNumFromString(virtualPathData[3]);
                isValid = PathGenMethods.CheckDerivedNumber(btsceneEntryID, 65535);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified btscene ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                btsceneEntryID++;

                if (btsceneEntryID > 65535)
                {
                    SharedMethods.ErrorInTask($"Specified btscene ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 16 bits
                fileCodeMerged = fileCodeMerged.MergeBits(btsceneEntryID, bitIndex);
                bitIndex += 16;

                // 10 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 10;

                // 6 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 176;
            }

            return fileCodeOutput;
        }
        #endregion

        private static bool ValidateBtscenePath(string virtualPath, GameID gameID)
        {
            var isValid = false;

            if (virtualPath.StartsWith(PathGenConstants.BtsceneWdbEntryPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.BtscenePackClbPath) && gameID == GameID.xiii2)
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.BtscenePackWdbPath))
            {
                isValid = true;
            }

            return isValid;
        }
    }
}