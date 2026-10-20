using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories
{
    internal class WhiteChrDir
    {
        public static FileCodeOutput ProcessChrPath(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            if (gameID == GameID.xiii)
            {
                return ChrPathXIII(virtualPathData, virtualPath);
            }
            else if (gameID == GameID.xiii2)
            {
                return ChrPathXIII2(virtualPathData, virtualPath);
            }
            else
            {
                return ChrPathXIIILR(virtualPathData, virtualPath);
            }
        }

        private static readonly Dictionary<string, int> ChrCategoryDict = new()
        {
            { "pc", 2 },
            { "exte", 4 },
            { "fa", 5 },
            { "mon", 12 },
            { "npc", 13 },
            { "summon", 18 },
            { "weapon", 22 }
        };

        #region XIII
        private static FileCodeOutput ChrPathXIII(string[] virtualPathData, string virtualPath)
        {
            var fileCodeOutput = new FileCodeOutput();

            var validExtensions = new List<string>
            {
                ".trb", ".imgb"
            };

            var startingPortion = virtualPathData[0] + "/" + virtualPathData[1];
            var fileExtn = Path.GetExtension(virtualPath);

            if (!validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidateChrPath(startingPortion);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            if (!ChrCategoryDict.ContainsKey(virtualPathData[1]))
            {
                SharedMethods.ErrorInTask($"Unable to determine category from the filename. check if the chr filename, starts with a valid category string!\nSpecified Path:\n{virtualPath}");
            }

            var mainType = 1;

            var chrCategoryVal = ChrCategoryDict[virtualPathData[1]];

            var modelID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
            isValid = PathGenMethods.CheckDerivedNumber(modelID, 999);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified model ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var fileExtnVal = fileExtn == ".imgb" ? 0 : 1;

            long fileCodeMerged = 0;
            var bitIndex = 0;

            // 8 bits
            fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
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

            return fileCodeOutput;
        }
        #endregion

        #region XIII-2
        private static FileCodeOutput ChrPathXIII2(string[] virtualPathData, string virtualPath)
        {
            var fileCodeOutput = new FileCodeOutput();

            var validExtensions = new List<string>
            {
                ".trb", ".imgb", ".mpk"
            };

            var startingPortion = virtualPathData[0] + "/" + virtualPathData[1];
            var fileExtn = Path.GetExtension(virtualPath);

            if (!validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidateChrPath(startingPortion);

            if (!isValid)
            {
                if (startingPortion == PathGenConstants.ChrExtePath)
                {
                    isValid = true;
                }
            }

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var chrCategoryVal = ChrCategoryDict[virtualPathData[1]];

            var modelID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
            isValid = PathGenMethods.CheckDerivedNumber(modelID, 999);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified model ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var fileExtnVal = 0;

            switch (fileExtn)
            {
                case ".imgb":
                    fileExtnVal = 0;
                    break;

                case ".trb":
                    fileExtnVal = 1;
                    break;

                case ".mpk":
                    fileExtnVal = 4;
                    break;
            }

            var mpkID = 0;

            if (fileExtn == ".mpk")
            {
                if (virtualPath.EndsWith("_rain.win32.mpk"))
                {
                    mpkID = 1;
                }
                else if (virtualPath.EndsWith("_snow.win32.mpk"))
                {
                    mpkID = 2;
                }
            }

            long fileCodeMerged = 0;
            var bitIndex = 0;

            // 8 bits
            fileCodeMerged = fileCodeMerged.MergeBits(mpkID, bitIndex);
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

            return fileCodeOutput;
        }
        #endregion

        #region XIII-LR
        private static FileCodeOutput ChrPathXIIILR(string[] virtualPathData, string virtualPath)
        {
            var fileCodeOutput = new FileCodeOutput();

            var validExtensions = new List<string>
            {
                ".trb", ".imgb"
            };

            var startingPortion = virtualPathData[0] + "/" + virtualPathData[1];
            var fileExtn = Path.GetExtension(virtualPath);

            if (!validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidateChrPath(startingPortion);

            if (!isValid)
            {
                if (startingPortion == PathGenConstants.ChrExtePath)
                {
                    isValid = true;
                }
            }

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var chrCategoryVal = ChrCategoryDict[virtualPathData[1]];

            var modelID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
            isValid = PathGenMethods.CheckDerivedNumber(modelID, 999);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified model ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var fileExtnVal = fileExtn == ".imgb" ? 0 : 1;

            long fileCodeMerged = 0;
            var bitIndex = 0;

            // 8 bits
            fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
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

            return fileCodeOutput;
        }
        #endregion

        private static bool ValidateChrPath(string startingPortion)
        {
            var isValid = false;

            if (startingPortion == PathGenConstants.ChrFaPath)
            {
                isValid = true;
            }
            else if (startingPortion == PathGenConstants.ChrMonPath)
            {
                isValid = true;
            }
            else if (startingPortion == PathGenConstants.ChrNpcPath)
            {
                isValid = true;
            }
            else if (startingPortion == PathGenConstants.ChrPcPath)
            {
                isValid = true;
            }
            else if (startingPortion == PathGenConstants.ChrSummonPath)
            {
                isValid = true;
            }
            else if (startingPortion == PathGenConstants.ChrWeaponPath)
            {
                isValid = true;
            }

            return isValid;
        }
    }
}