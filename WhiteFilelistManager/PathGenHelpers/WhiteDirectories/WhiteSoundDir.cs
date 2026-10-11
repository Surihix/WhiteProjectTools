using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories
{
    internal class WhiteSoundDir
    {
        private static readonly List<string> _validExtensions = new()
        {
            ".scd", ".wpd"
        };

        public static FileCodeOutput ProcessSoundPath(string[] virtualPathData, string virtualPath, GameID gameID, int fileID)
        {
            if (gameID == GameID.xiii)
            {
                return SoundPathXIII(virtualPathData, virtualPath, fileID);
            }
            else
            {
                return SoundPathXIII2LR(virtualPathData, virtualPath, fileID);
            }
        }

        #region XIII
        private static FileCodeOutput SoundPathXIII(string[] virtualPathData, string virtualPath, int fileID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (!_validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var startingPortion = virtualPathData[0] + "/" + virtualPathData[1];

            if (startingPortion != PathGenConstants.SoundPackPath)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var mainType = 10;

            int fileExtnVal;

            if (fileExtn == ".scd")
            {
                fileExtnVal = 2;
            }
            else
            {
                fileExtnVal = 3;
            }

            var soundDirID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
            var isValid = PathGenMethods.CheckDerivedNumber(soundDirID, 9999);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified directory ID is not specified or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var soundFileID = 0;

            if (fileExtn == ".scd")
            {
                soundFileID = fileID;
                isValid = PathGenMethods.CheckDerivedNumber(soundDirID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified file ID is too large!\nSpecified Path:\n{virtualPath}");
                }
            }

            var soundID = (long)PathGenMethods.DeriveNumFromString(soundDirID.ToString() + soundFileID.ToString().PadLeft(3, '0'));

            var bitIndex = 0;

            // 26 bits
            var fileCodeMerged = soundID;
            bitIndex += 26;

            // 2 bits
            fileCodeMerged = fileCodeMerged.MergeBits(fileExtnVal, bitIndex);
            bitIndex += 2;

            // 4 bits
            fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

            fileCodeOutput.FileCode = (uint)fileCodeMerged;

            return fileCodeOutput;
        }
        #endregion

        #region XIII-2 and XIII-LR
        private static FileCodeOutput SoundPathXIII2LR(string[] virtualPathData, string virtualPath, int fileID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (!_validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var startingPortion = virtualPathData[0] + "/" + virtualPathData[1];

            if (startingPortion != PathGenConstants.SoundPackPath)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var reserved = 0;

            int fileExtnVal;

            if (fileExtn == ".scd")
            {
                fileExtnVal = 2;
            }
            else
            {
                fileExtnVal = 3;
            }

            var soundDirID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
            var isValid = PathGenMethods.CheckDerivedNumber(soundDirID, 9999);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified directory ID is not specified or invalid!\nSpecified Path:\n{virtualPath}");
            }

            int soundFileID = 0;

            if (fileExtn == ".scd")
            {
                soundFileID = fileID;
                isValid = PathGenMethods.CheckDerivedNumber(soundDirID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified file ID is too large!\nSpecified Path:\n{virtualPath}");
                }
            }

            var soundID = (long)PathGenMethods.DeriveNumFromString(soundDirID.ToString() + soundFileID.ToString().PadLeft(3, '0'));

            var bitIndex = 0;

            // 26 bits
            var fileCodeMerged = soundID;
            bitIndex += 26;

            // 2 bits
            fileCodeMerged = fileCodeMerged.MergeBits(fileExtnVal, bitIndex);
            bitIndex += 2;

            // 4 bits
            fileCodeMerged = fileCodeMerged.MergeBits(reserved, bitIndex);

            fileCodeOutput.FileCode = (uint)fileCodeMerged;
            fileCodeOutput.FileTypeID = 160;

            return fileCodeOutput;
        }
        #endregion
    }
}