using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories
{
    internal class WhiteAcDir
    {
        private static readonly string[] _validExtensions = new string[3]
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
                var acEventIDData = virtualPathData[2].Split("_");

                if (acEventIDData.Length < 2)
                {
                    SharedMethods.ErrorInTask($"Specified ac event id is invalid!\nSpecified Path:\n{virtualPath}");
                }

                var zoneName = acEventIDData[1];
                zoneID = PathGenMethods.GetZoneID(zoneMappingDict, zoneName, virtualPath);
            }

            var acID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
            var isValid = PathGenMethods.CheckDerivedNumber(acID, 999);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified event ID is invalid!\nSpecified Path:\n{virtualPath}");
            }

            long fileCodeMerged = 0;
            var bitIndex = 0;

            switch (virtualPathData[3])
            {
                case "bin":
                    var lsdPackID = virtualPathData[4] == "lsdpack.bin" ? 2 : 0;

                    // 10 bits
                    fileCodeMerged = lsdPackID;
                    bitIndex += 10;
                    break;

                case "DataSet":
                    var fileExtnVal = fileExtn == ".imgb" ? 1 : 0;
                    var dataSetID = PathGenMethods.GetDataSetID(virtualPathData[4], virtualPath);

                    // 1 bit
                    fileCodeMerged = fileExtnVal;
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
                var acEventIDData = virtualPathData[2].Split("_");

                if (acEventIDData.Length < 2)
                {
                    SharedMethods.ErrorInTask($"Specified ac event id is invalid!\nSpecified Path:\n{virtualPath}");
                }

                var zoneName = acEventIDData[1];
                zoneID = PathGenMethods.GetZoneID(zoneMappingDict, zoneName, virtualPath);
            }

            var acID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
            var isValid = PathGenMethods.CheckDerivedNumber(acID, 999);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified event ID is invalid!\nSpecified Path:\n{virtualPath}");
            }

            long fileCodeMerged = 0;
            var bitIndex = 0;

            switch (virtualPathData[3])
            {
                case "bin":
                    var lsdPackID = virtualPathData[4] == "lsdpack.bin" ? 2 : 0;

                    // 10 bits
                    fileCodeMerged = lsdPackID;
                    bitIndex += 10;
                    break;

                case "DataSet":
                    var fileExtnVal = fileExtn == ".imgb" ? 1 : 0;
                    var dataSetID = PathGenMethods.GetDataSetID(virtualPathData[4], virtualPath);

                    // 1 bit
                    fileCodeMerged = fileExtnVal;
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
    }
}