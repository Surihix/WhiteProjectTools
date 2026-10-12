using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories
{
    internal class WhiteRailcamDir
    {
        public static FileCodeOutput ProcessRailcamPath(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            if (gameID == GameID.xiii)
            {
                return RailcamPathXIII(virtualPathData, virtualPath);
            }
            else
            {
                return RailcamPathXIII2LR(virtualPathData, virtualPath);
            }
        }

        #region XIII
        private static FileCodeOutput RailcamPathXIII(string[] virtualPathData, string virtualPath)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (fileExtn != ".xwp")
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var startingPortion = virtualPathData[0] + "/" + virtualPathData[1];

            if (!startingPortion.StartsWith(PathGenConstants.RailcamLocPath))
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var mainType = 3;

            var locID = PathGenMethods.DeriveNumFromString(virtualPathData[1]);
            var isValid = PathGenMethods.CheckDerivedNumber(locID, 255);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified loc ID for this path is too large!\nSpecified Path:\n{virtualPath}");
            }

            var mID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
            isValid = PathGenMethods.CheckDerivedNumber(mID, 999);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified 'm' ID for this path is too large!\nSpecified Path:\n{virtualPath}");
            }

            var categoryVal = 5;

            long fileCodeMerged = 0;
            var bitIndex = 0;

            // 8 bits
            fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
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

        #region XIII-2 and XIII-LR
        private static FileCodeOutput RailcamPathXIII2LR(string[] virtualPathData, string virtualPath)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (fileExtn != ".xwp")
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var startingPortion = virtualPathData[0] + "/" + virtualPathData[1];

            if (!startingPortion.StartsWith(PathGenConstants.RailcamLocPath))
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var locID = PathGenMethods.DeriveNumFromString(virtualPathData[1]);
            var isValid = PathGenMethods.CheckDerivedNumber(locID, 998);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified loc ID for this path is too large!\nSpecified Path:\n{virtualPath}");
            }

            var mID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
            isValid = PathGenMethods.CheckDerivedNumber(mID, 999);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified 'm' ID for this path is too large!\nSpecified Path:\n{virtualPath}");
            }

            var categoryVal = 5;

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
    }
}