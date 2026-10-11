using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories
{
    internal class WhiteAcDir
    {
        private static readonly List<string> _validExtensions = new()
        {
            ".bin", ".imgb", ".xwb"
        };

        public static FileCodeOutput ProcessAcPath(string[] virtualPathData, string virtualPath, GameID gameID, Dictionary<string, int> zoneMappingDict)
        {
            if (gameID == GameID.xiii)
            {
                return AcPathXIII(virtualPathData, virtualPath, zoneMappingDict);
            }
            else
            {
                return AcPathXIII2(virtualPathData, virtualPath, zoneMappingDict);
            }
        }

        #region XIII
        private static FileCodeOutput AcPathXIII(string[] virtualPathData, string virtualPath, Dictionary<string, int> zoneMappingDict)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (!_validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var startingPortion = virtualPathData[0] + "/" + virtualPathData[1];

            if (startingPortion != PathGenConstants.AcSchedulePath)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var mainType = 13;

            var zoneID = 0;

            if (virtualPathData[2].StartsWith("ac_comn"))
            {
                zoneID = 0;
            }
            else
            {
                var zoneName = virtualPathData[2].Split("_")[1];

                if (zoneMappingDict.ContainsKey(zoneName))
                {
                    zoneID = zoneMappingDict[zoneName];
                }
                else
                {
                    SharedMethods.ErrorInTask($"Unable to get zone ID. Please check if the specified zone name, exists in the ZoneIDMapping.txt file!\nSpecified Path:\n{virtualPath}");
                }
            }

            var acID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
            var isValidID = PathGenMethods.CheckDerivedNumber(acID, 999);

            if (!isValidID)
            {
                SharedMethods.ErrorInTask($"Specified ac ID is not specified or invalid!\nSpecified Path:\n{virtualPath}");
            }

            long fileCodeMerged = 0;
            var bitIndex = 0;

            switch (virtualPathData[3])
            {
                case "bin":
                    var fileIDVal = virtualPathData[4] == "lsdpack.bin" ? 2 : 0;

                    // 10 bits
                    fileCodeMerged = fileIDVal;
                    bitIndex += 10;
                    break;

                case "DataSet":
                    var fileTypeExtnVal = fileExtn == ".imgb" ? 1 : 0;
                    var dataSetID = GetDataSetID(virtualPathData[4], virtualPath);

                    // 1 bit
                    fileCodeMerged = fileTypeExtnVal;
                    bitIndex++;

                    // 9 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(dataSetID, bitIndex);
                    bitIndex += 9;
                    break;

                default:
                    SharedMethods.ErrorInTask($"Specified path does not have a valid subdirectory!\nSpecified Path:\n{virtualPath}");
                    break;
            }

            // 10 bits
            fileCodeMerged = fileCodeMerged.MergeBits(acID, bitIndex);
            bitIndex += 10;

            // 8 bits
            fileCodeMerged = fileCodeMerged.MergeBits(zoneID, bitIndex);
            bitIndex += 8;

            // 4 bits
            fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

            fileCodeOutput.FileCode = (uint)fileCodeMerged;

            return fileCodeOutput;
        }
        #endregion

        #region XIII-2
        private static FileCodeOutput AcPathXIII2(string[] virtualPathData, string virtualPath, Dictionary<string, int> zoneMappingDict)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (!_validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var startingPortion = virtualPathData[0] + "/" + virtualPathData[1];

            if (startingPortion != PathGenConstants.AcSchedulePath)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var zoneID = 0;

            if (virtualPathData[2].StartsWith("ac_comn"))
            {
                zoneID = 0;
            }
            else
            {
                var zoneName = virtualPathData[2].Split("_")[1];

                if (zoneMappingDict.ContainsKey(zoneName))
                {
                    zoneID = zoneMappingDict[zoneName];
                }
                else
                {
                    SharedMethods.ErrorInTask($"Unable to get zone ID. Please check if the specified zone name, exists in the ZoneIDMapping.txt file!\nSpecified Path:\n{virtualPath}");
                }
            }

            var acID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
            var isValidID = PathGenMethods.CheckDerivedNumber(acID, 999);

            if (!isValidID)
            {
                SharedMethods.ErrorInTask($"Specified ac ID is not specified or invalid!\nSpecified Path:\n{virtualPath}");
            }

            long fileCodeMerged = 0;
            var bitIndex = 0;

            switch (virtualPathData[3])
            {
                case "bin":
                    var fileIDVal = virtualPathData[4] == "lsdpack.bin" ? 2 : 0;

                    // 10 bits
                    fileCodeMerged = fileIDVal;
                    bitIndex += 10;
                    break;

                case "DataSet":
                    var fileTypeExtnVal = fileExtn == ".imgb" ? 1 : 0;
                    var dataSetID = GetDataSetID(virtualPathData[4], virtualPath);

                    // 1 bit
                    fileCodeMerged = fileTypeExtnVal;
                    bitIndex++;

                    // 9 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(dataSetID, bitIndex);
                    bitIndex += 9;
                    break;

                default:
                    SharedMethods.ErrorInTask($"Specified path does not have a valid subdirectory!\nSpecified Path:\n{virtualPath}");
                    break;
            }

            // 10 bits
            fileCodeMerged = fileCodeMerged.MergeBits(acID, bitIndex);
            bitIndex += 10;

            // 12 bits
            fileCodeMerged = fileCodeMerged.MergeBits(zoneID, bitIndex);

            fileCodeOutput.FileCode = (uint)fileCodeMerged;
            fileCodeOutput.FileTypeID = 208;

            return fileCodeOutput;
        }
        #endregion

        private static int GetDataSetID(string fileName, string virtualPath)
        {
            if (!PathGenConstants.LettersList.Contains(fileName[0]))
            {
                SharedMethods.ErrorInTask($"Unable to get letter from filename!\nSpecified Path:\n{virtualPath}");
            }

            var numInFileName = PathGenMethods.DeriveNumFromString(fileName);

            if (numInFileName == -1)
            {
                SharedMethods.ErrorInTask($"Unable to get letter from filename!\nSpecified Path:\n{virtualPath}");
            }

            return (Array.IndexOf(PathGenConstants.LettersList, fileName[0]) * 100) + numInFileName + 2;
        }
    }
}