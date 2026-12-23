using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories
{
    internal class WhiteBgDir
    {
        public static FileCodeOutput ProcessBgPath(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            if (gameID == GameID.xiii)
            {
                return BgPathXIII(virtualPathData, virtualPath);
            }
            else if (gameID == GameID.xiii2)
            {
                return BgPathXIII2(virtualPathData, virtualPath);
            }
            else
            {
                return BgPathXIIILR(virtualPathData, virtualPath);
            }
        }

        #region XIII
        private static FileCodeOutput BgPathXIII(string[] virtualPathData, string virtualPath)
        {
            var fileCodeOutput = new FileCodeOutput();

            var validExtensions = new string[3]
            {
                ".imgb", ".trb", ".xwb"
            };

            var fileExtn = Path.GetExtension(virtualPath);

            if (!validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            if (!virtualPath.StartsWith(PathGenConstants.BgLocPath))
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var mainType = 3;

            var locID = PathGenMethods.DeriveNumFromString(virtualPathData[1]);
            var isValid = PathGenMethods.CheckDerivedNumber(locID, 255);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified loc ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var mID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
            isValid = PathGenMethods.CheckDerivedNumber(mID, 999);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified m ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var fileName = Path.GetFileName(virtualPath);

            var fileExtnVal = 0;

            if (fileName.StartsWith("block"))
            {
                fileExtnVal = fileExtn == ".imgb" ? 0 : 1;
            }
            else if (fileName.StartsWith("ext"))
            {
                fileExtnVal = fileExtn == ".xwb" ? 4 : 6;
            }
            else
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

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

            return fileCodeOutput;
        }
        #endregion

        #region XIII-2
        private static FileCodeOutput BgPathXIII2(string[] virtualPathData, string virtualPath)
        {
            var fileCodeOutput = new FileCodeOutput();

            var validExtensions = new string[4]
            {
                ".imgb", ".mpk", ".trb", ".xwb"
            };

            var fileExtn = Path.GetExtension(virtualPath);

            if (!validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            if (!virtualPath.StartsWith(PathGenConstants.BgLocPath))
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var locID = PathGenMethods.DeriveNumFromString(virtualPathData[1]);
            var isValid = PathGenMethods.CheckDerivedNumber(locID, 998);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified loc ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var mID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
            isValid = PathGenMethods.CheckDerivedNumber(mID, 999);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified m ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var fileName = Path.GetFileName(virtualPath);

            var categoryVal = 0;

            if (fileName.StartsWith("block"))
            {
                if (fileExtn == ".mpk")
                {
                    switch (fileName.Substring(9))
                    {
                        case "def.win32.mpk":
                            categoryVal = 8;
                            break;

                        case "rain.win32.mpk":
                            categoryVal = 9;
                            break;

                        case "snow.win32.mpk":
                            categoryVal = 10;
                            break;
                    }
                }
                else
                {
                    categoryVal = fileExtn == ".imgb" ? 0 : 1;
                }
            }
            else if (fileName.StartsWith("ext"))
            {
                categoryVal = fileExtn == ".xwb" ? 4 : 6;
            }
            else
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            long fileCodeMerged = 0;
            var bitIndex = 0;

            // 8 bits
            fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
            bitIndex += 8;

            // 12 bits
            fileCodeMerged = fileCodeMerged.MergeBits(mID, bitIndex);
            bitIndex += 12;

            // 12 bits
            fileCodeMerged = fileCodeMerged.MergeBits(locID, bitIndex);

            fileCodeOutput.FileCode = (uint)fileCodeMerged;
            fileCodeOutput.FileTypeID = 48;

            return fileCodeOutput;
        }
        #endregion

        #region XIII-LR
        private static FileCodeOutput BgPathXIIILR(string[] virtualPathData, string virtualPath)
        {
            var fileCodeOutput = new FileCodeOutput();

            var validExtensions = new string[3]
            {
                ".imgb", ".trb", ".xwb"
            };

            var fileExtn = Path.GetExtension(virtualPath);

            if (!validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            if (!virtualPath.StartsWith(PathGenConstants.BgLocPath))
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var locID = PathGenMethods.DeriveNumFromString(virtualPathData[1]);
            var isValid = PathGenMethods.CheckDerivedNumber(locID, 998);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified loc ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var mID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
            isValid = PathGenMethods.CheckDerivedNumber(mID, 999);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified m ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var fileName = Path.GetFileName(virtualPath);

            var categoryVal = 0;

            if (fileName.StartsWith("block"))
            {
                categoryVal = fileExtn == ".imgb" ? 0 : 1;
            }
            else if (fileName.StartsWith("ext"))
            {
                if (fileName[6] == '_' && fileName.Length == 19)
                {
                    var extNum2 = PathGenMethods.DeriveNumFromString(fileName.Substring(7));

                    if (extNum2 == -1)
                    {
                        categoryVal = 4;
                    }
                    else
                    {
                        categoryVal = GetFileCategoryForXIIILR(32, extNum2);
                    }
                }
                else
                {
                    categoryVal = 4;
                }
            }
            else if (fileName.StartsWith("BL00"))
            {
                if (fileName[11] == '_' && fileName.Length == 25)
                {
                    var bl00Num = PathGenMethods.DeriveNumFromString(fileName.Substring(12));

                    if (bl00Num == -1)
                    {
                        categoryVal = 4;
                    }
                    else
                    {
                        categoryVal = GetFileCategoryForXIIILR(64, bl00Num);
                    }
                }
            }
            else
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            long fileCodeMerged = 0;
            var bitIndex = 0;

            // 8 bits
            fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
            bitIndex += 8;

            // 12 bits
            fileCodeMerged = fileCodeMerged.MergeBits(mID, bitIndex);
            bitIndex += 12;

            // 12 bits
            fileCodeMerged = fileCodeMerged.MergeBits(locID, bitIndex);

            fileCodeOutput.FileCode = (uint)fileCodeMerged;
            fileCodeOutput.FileTypeID = 48;

            return fileCodeOutput;
        }
        #endregion

        private static int GetFileCategoryForXIIILR(int categoryCounter, int num2)
        {
            var fileCategory = categoryCounter;

            for (int i = 0; i < num2 + 1; i++)
            {
                if (i == num2)
                {
                    break;
                }
                else
                {
                    fileCategory++;
                }
            }

            return fileCategory;
        }
    }
}