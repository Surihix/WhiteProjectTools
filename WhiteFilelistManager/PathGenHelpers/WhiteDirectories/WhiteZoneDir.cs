using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories
{
    internal class WhiteZoneDir
    {
        private static readonly string[] _validExtensions = new string[4]
        {
            ".bin", ".bin2", ".clb", ".wdb"
        };

        public static FileCodeOutput ProcessZonePath(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            if (gameID == GameID.xiii)
            {
                return ZonePathXIII(virtualPathData, virtualPath);
            }
            else
            {
                return ZonePathXIII2LR(virtualPathData, virtualPath, gameID);
            }
        }

        #region XIII
        private static FileCodeOutput ZonePathXIII(string[] virtualPathData, string virtualPath)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (!_validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var startingPortion = virtualPathData[0] + "/" + virtualPathData[1];

            var isValid = ValidateZonePath(startingPortion);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            if (startingPortion.StartsWith(PathGenConstants.ZoneLipPath))
            {
                var mainType = 97;

                var lsdPackID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(lsdPackID, 255);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified lsdpack ID is too large!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 16 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 16;

                // 8 bits 
                fileCodeMerged = fileCodeMerged.MergeBits(lsdPackID, bitIndex);
                bitIndex += 8;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (startingPortion.StartsWith(PathGenConstants.ZoneZPath))
            {
                var zoneID = PathGenMethods.DeriveNumFromString(virtualPathData[1]);
                isValid = PathGenMethods.CheckDerivedNumber(zoneID, 255);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified zone ID is too large!\nSpecified Path:\n{virtualPath}");
                }

                if (fileExtn == ".wdb")
                {
                    var mainType = 64;
                    var categoryVal = 2;

                    long fileCodeMerged = 0;
                    var bitIndex = 0;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(zoneID, bitIndex);
                    bitIndex += 8;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                    bitIndex += 8;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                    bitIndex += 8;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                }
                else if (fileExtn == ".clb")
                {
                    var scrID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                    isValid = PathGenMethods.CheckDerivedNumber(scrID, 255);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified scr ID is too large!\nSpecified Path:\n{virtualPath}");
                    }

                    var mainType = 96;

                    long fileCodeMerged = 0;
                    var bitIndex = 0;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(scrID, bitIndex);
                    bitIndex += 8;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                    bitIndex += 8;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(zoneID, bitIndex);
                    bitIndex += 8;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                }
            }

            if (startingPortion.StartsWith(PathGenConstants.ZoneFilelistPath))
            {
                var mainType = 80;

                var filelistZoneID = PathGenMethods.DeriveNumFromString(virtualPathData[1]);
                isValid = PathGenMethods.CheckDerivedNumber(filelistZoneID, 255);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified filelist zone ID is too large!\nSpecified Path:\n{virtualPath}");
                }

                var currentFilelistFileID = 0;

                for (int i = 0; i < filelistZoneID + 1; i++)
                {
                    if (i == filelistZoneID)
                    {
                        break;
                    }
                    else
                    {
                        currentFilelistFileID += 8;
                    }
                }

                int fileExtnVal;

                if (fileExtn == ".bin")
                {
                    if (virtualPathData[1].EndsWith("u.win32.bin"))
                    {
                        fileExtnVal = 1;
                    }
                    else
                    {
                        fileExtnVal = 2;
                    }
                }
                else
                {
                    if (virtualPathData[1].EndsWith("u.win32.bin2"))
                    {
                        fileExtnVal = 5;
                    }
                    else
                    {
                        fileExtnVal = 6;
                    }
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(fileExtnVal, bitIndex);
                bitIndex += 8;

                // 5 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 5;

                // 11 bits
                fileCodeMerged = fileCodeMerged.MergeBits(currentFilelistFileID, bitIndex);
                bitIndex += 11;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            return fileCodeOutput;
        }
        #endregion

        #region XIII-2 and XIII-LR
        private static FileCodeOutput ZonePathXIII2LR(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (!_validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var startingPortion = virtualPathData[0] + "/" + virtualPathData[1];

            var isValid = ValidateZonePath(startingPortion);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            if (startingPortion.StartsWith(PathGenConstants.ZoneLipPath))
            {
                var categoryVal = 128;

                var lsdPackID = PathGenMethods.DeriveNumFromString(Path.GetFileName(virtualPath));
                isValid = PathGenMethods.CheckDerivedNumber(lsdPackID, 998);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified lsdpack ID is too large!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 8;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(lsdPackID, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 96;
            }

            if (startingPortion.StartsWith(PathGenConstants.ZoneZPath))
            {
                var zoneID = PathGenMethods.DeriveNumFromString(virtualPathData[1]);
                isValid = PathGenMethods.CheckDerivedNumber(zoneID, 998);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified zone ID is too large!\nSpecified Path:\n{virtualPath}");
                }

                if (fileExtn == ".wdb")
                {
                    var categoryVal = 1;

                    long fileCodeMerged = 0;
                    var bitIndex = 0;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(zoneID, bitIndex);
                    bitIndex += 12;

                    // 5 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                    bitIndex += 5;

                    // 11 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                    bitIndex += 11;

                    // 4 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                    fileCodeOutput.FileTypeID = 64;
                }
                else if (fileExtn == ".clb")
                {
                    var scrID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                    isValid = PathGenMethods.CheckDerivedNumber(scrID, 255);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified scr ID is too large!\nSpecified Path:\n{virtualPath}");
                    }

                    long fileCodeMerged = 0;
                    var bitIndex = 0;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(scrID, bitIndex);
                    bitIndex += 8;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(zoneID, bitIndex);
                    bitIndex += 12;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                    bitIndex += 8;

                    // 4 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                    fileCodeOutput.FileTypeID = 96;
                }
            }

            if (startingPortion.StartsWith(PathGenConstants.ZoneFilelistPath))
            {
                if (gameID == GameID.xiii2)
                {
                    var filelistZoneID = PathGenMethods.DeriveNumFromString(virtualPathData[1]);
                    isValid = PathGenMethods.CheckDerivedNumber(filelistZoneID, 998);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified filelist zone ID is too large!\nSpecified Path:\n{virtualPath}");
                    }

                    int fileExtnVal;

                    if (fileExtn == ".bin")
                    {
                        if (virtualPathData[1].EndsWith("u.win32.bin"))
                        {
                            fileExtnVal = 1;
                        }
                        else
                        {
                            fileExtnVal = 2;
                        }
                    }
                    else
                    {
                        if (virtualPathData[1].EndsWith("u.win32.bin2"))
                        {
                            fileExtnVal = 9;
                        }
                        else
                        {
                            fileExtnVal = 10;
                        }
                    }

                    long fileCodeMerged = 0;
                    var bitIndex = 0;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(fileExtnVal, bitIndex);
                    bitIndex += 8;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(filelistZoneID, bitIndex);
                    bitIndex += 12;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                    bitIndex += 8;

                    // 4 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                    fileCodeOutput.FileTypeID = 80;
                }

                if (gameID == GameID.xiiilr)
                {
                    var filelistZoneID = PathGenMethods.DeriveNumFromString(virtualPathData[1]);
                    isValid = PathGenMethods.CheckDerivedNumber(filelistZoneID, 998);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified filelist zone ID is too large!\nSpecified Path:\n{virtualPath}");
                    }

                    int fileExtnVal = fileExtn == ".bin" ? 0 : 8;

                    long fileCodeMerged = 0;
                    var bitIndex = 0;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(fileExtnVal, bitIndex);
                    bitIndex += 8;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(filelistZoneID, bitIndex);
                    bitIndex += 12;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                    bitIndex += 8;

                    // 4 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                    fileCodeOutput.FileTypeID = 80;
                }
            }

            return fileCodeOutput;
        }
        #endregion

        private static bool ValidateZonePath(string startingPortion)
        {
            var isValid = false;

            if (startingPortion.StartsWith(PathGenConstants.ZoneLipPath))
            {
                isValid = true;
            }
            else if (startingPortion.StartsWith(PathGenConstants.ZoneZPath))
            {
                isValid = true;
            }
            else if (startingPortion.StartsWith(PathGenConstants.ZoneFilelistPath))
            {
                isValid = true;
            }

            return isValid;
        }
    }
}