using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories
{
    internal class WhiteVfxDir
    {
        private static readonly string[] _validExtensions = new string[2]
        {
            ".imgb", ".xfv"
        };

        public static FileCodeOutput ProcessVfxPath(string[] virtualPathData, string virtualPath, GameID gameID, int fileID)
        {
            if (gameID == GameID.xiii)
            {
                return VfxPathXIII(virtualPathData, virtualPath, fileID);
            }
            else
            {
                return VfxPathXIII2LR(virtualPathData, virtualPath, fileID, gameID);
            }
        }

        private static readonly Dictionary<char, int> VfxChrCategoryDict = new()
        {
            { 'c', 2 },
            { 'f', 5 },
            { 'm', 12 },
            { 'n', 13 },
            { 's', 18 },
            { 'w', 22 }
        };

        #region XIII
        private static FileCodeOutput VfxPathXIII(string[] virtualPathData, string virtualPath, int fileID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var startingPortion = virtualPathData[0] + "/" + virtualPathData[1];
            var fileExtn = Path.GetExtension(virtualPath);

            if (!_validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidateVfxPath(startingPortion);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            if (startingPortion == PathGenConstants.VfxAcPath || startingPortion == PathGenConstants.VfxEventPath)
            {
                var mainType = 130;

                var categoryVal = 8;
                var vfxFileID = fileID;

                isValid = PathGenMethods.CheckDerivedNumber(vfxFileID, 4095);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified vfx ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(vfxFileID, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 8;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (startingPortion == PathGenConstants.VfxChrPath)
            {
                if (virtualPathData.Length < 5)
                {
                    SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var mainType = 1;

                var chrCategoryIdentifier = virtualPathData[2][0];

                if (!VfxChrCategoryDict.ContainsKey(chrCategoryIdentifier))
                {
                    SharedMethods.ErrorInTask($"Unable to determine category from the filename. check if the vfx filename, starts with a valid category string!\nSpecified Path:\n{virtualPath}");
                }

                var chrCategoryVal = VfxChrCategoryDict[chrCategoryIdentifier];

                var modelID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(modelID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified model ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var fileExtnVal = fileExtn == ".imgb" ? 2 : 3;

                var vID = PathGenMethods.DeriveNumFromString(virtualPathData[3]);
                isValid = PathGenMethods.CheckDerivedNumber(vID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified 'v' ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(vID, bitIndex);
                bitIndex += 8;

                // 5 bits
                fileCodeMerged = fileCodeMerged.MergeBits(fileExtnVal, bitIndex);
                bitIndex += 5;

                // 10 bits
                fileCodeMerged = fileCodeMerged.MergeBits(modelID, bitIndex);
                bitIndex += 10;

                // 5 bits
                fileCodeMerged = fileCodeMerged.MergeBits(chrCategoryVal, bitIndex);
                bitIndex += 5;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (startingPortion == PathGenConstants.VfxFieldPath)
            {
                if (virtualPathData.Length < 5)
                {
                    SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var mainType = 3;

                var locID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(locID, 255);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified loc ID is too large!\nSpecified Path:\n{virtualPath}");
                }

                var mID = PathGenMethods.DeriveNumFromString(virtualPathData[3]);
                isValid = PathGenMethods.CheckDerivedNumber(mID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified 'm' ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var fileExtnVal = fileExtn == ".imgb" ? 2 : 3;

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(fileExtnVal, bitIndex);
                bitIndex += 8;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mID, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(locID, bitIndex);
                bitIndex += 8;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            return fileCodeOutput;
        }
        #endregion

        #region XIII-2 and XIII-LR
        private static FileCodeOutput VfxPathXIII2LR(string[] virtualPathData, string virtualPath, int fileID, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var startingPortion = virtualPathData[0] + "/" + virtualPathData[1];
            var fileExtn = Path.GetExtension(virtualPath);

            if (!_validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidateVfxPath(startingPortion);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            if (startingPortion == PathGenConstants.VfxAcPath || startingPortion == PathGenConstants.VfxEventPath)
            {
                var categoryVal = 32;
                var category2Val = 8;

                var vfxFileID = fileID;
                isValid = PathGenMethods.CheckDerivedNumber(vfxFileID, 4095);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified vfx ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(vfxFileID, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(category2Val, bitIndex);
                bitIndex += 8;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 8;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 128;
            }

            if (startingPortion == PathGenConstants.VfxChrPath)
            {
                if (virtualPathData.Length < 5)
                {
                    SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var chrCategoryIdentifier = virtualPathData[2][0];

                if (!VfxChrCategoryDict.ContainsKey(chrCategoryIdentifier))
                {
                    SharedMethods.ErrorInTask($"Unable to determine category from the filename. check if the vfx filename, starts with a valid category string!\nSpecified Path:\n{virtualPath}");
                }

                var chrCategoryVal = VfxChrCategoryDict[chrCategoryIdentifier];

                var modelID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(modelID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified model ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var fileExtnVal = fileExtn == ".imgb" ? 2 : 3;

                var vID = PathGenMethods.DeriveNumFromString(virtualPathData[3]);
                isValid = PathGenMethods.CheckDerivedNumber(vID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified 'v' ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(vID, bitIndex);
                bitIndex += 8;

                // 5 bits
                fileCodeMerged = fileCodeMerged.MergeBits(fileExtnVal, bitIndex);
                bitIndex += 5;

                // 10 bits
                fileCodeMerged = fileCodeMerged.MergeBits(modelID, bitIndex);
                bitIndex += 10;

                // 5 bits
                fileCodeMerged = fileCodeMerged.MergeBits(chrCategoryVal, bitIndex);
                bitIndex += 5;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 16;
            }

            if (startingPortion == PathGenConstants.VfxFieldPath)
            {
                if (virtualPathData.Length < 5)
                {
                    SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
                }

                if (virtualPathData.Length < 5)
                {
                    SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
                }

                int fileExtnVal;
                long fileCodeMerged = 0;
                var bitIndex = 0;

                if (virtualPathData[2] == "weather")
                {
                    var weatherCategoryVal = 8;
                    var weatherID = PathGenMethods.DeriveNumFromString(virtualPathData[3]);

                    isValid = PathGenMethods.CheckDerivedNumber(weatherID, 99);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified weather ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileExtnVal = fileExtn == ".xfv" ? 0 : 1;

                    // 4 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(fileExtnVal, bitIndex);
                    bitIndex += 4;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(weatherID, bitIndex);
                    bitIndex += 12;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                    bitIndex += 12;

                    // 4 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(weatherCategoryVal, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                    fileCodeOutput.FileTypeID = 128;
                }
                else
                {
                    var locID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                    isValid = PathGenMethods.CheckDerivedNumber(locID, 998);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified loc ID is too large!\nSpecified Path:\n{virtualPath}");
                    }

                    if (gameID == GameID.xiiilr)
                    {
                        locID--;
                        locID = locID < 0 ? 0 : locID;
                    }

                    var mID = PathGenMethods.DeriveNumFromString(virtualPathData[3]);
                    isValid = PathGenMethods.CheckDerivedNumber(mID, 999);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified 'm' ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileExtnVal = fileExtn == ".imgb" ? 2 : 3;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(fileExtnVal, bitIndex);
                    bitIndex += 8;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(mID, bitIndex);
                    bitIndex += 12;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(locID, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                    fileCodeOutput.FileTypeID = 48;
                }
            }

            return fileCodeOutput;
        }
        #endregion

        private static bool ValidateVfxPath(string startingPortion)
        {
            var isValid = false;

            if (startingPortion == PathGenConstants.VfxAcPath)
            {
                isValid = true;
            }
            else if (startingPortion == PathGenConstants.VfxChrPath)
            {
                isValid = true;
            }
            else if (startingPortion == PathGenConstants.VfxEventPath)
            {
                isValid = true;
            }
            else if (startingPortion == PathGenConstants.VfxFieldPath)
            {
                isValid = true;
            }

            return isValid;
        }
    }
}