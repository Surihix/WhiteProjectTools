using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories
{
    internal class WhiteMotDir
    {
        public static FileCodeOutput ProcessMotPath(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            if (gameID == GameID.xiii)
            {
                return MotPathXIII(virtualPathData, virtualPath, gameID);
            }
            else
            {
                return MotPathXIII2LR(virtualPathData, virtualPath, gameID);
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
        private static FileCodeOutput MotPathXIII(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (fileExtn != ".bin")
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidateMotPath(virtualPath, gameID);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var mainType = 2;

            var chrCategoryVal = ChrCategoryDict[virtualPathData[1]];

            var skNameSplit = virtualPathData[2].Split('_');

            if (skNameSplit.Length < 3)
            {
                SharedMethods.ErrorInTask($"Specified sk path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var modelID = PathGenMethods.DeriveNumFromString(skNameSplit[1]);
            isValid = PathGenMethods.CheckDerivedNumber(modelID, 999);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified sk path's model ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
            }

            int letterIndexVal;
            int letterID;

            if (virtualPathData[3].StartsWith("lsdpack"))
            {
                letterIndexVal = 0;
                letterID = 10;
            }
            else
            {
                if (PathGenConstants.LettersList.Contains(virtualPathData[3][0]))
                {
                    letterIndexVal = Array.IndexOf(PathGenConstants.LettersList, virtualPathData[3][0]);
                    letterID = PathGenMethods.DeriveNumFromString(virtualPathData[3]);

                    isValid = PathGenMethods.CheckDerivedNumber(letterID, 9);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified letter ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }
                }
                else
                {
                    letterIndexVal = 0;
                    letterID = 0;
                }
            }

            long fileCodeMerged = 0;
            var bitIndex = 0;

            // 5 bits
            fileCodeMerged = fileCodeMerged.MergeBits(letterID, bitIndex);
            bitIndex += 5;

            // 8 bits
            fileCodeMerged = fileCodeMerged.MergeBits(letterIndexVal, bitIndex);
            bitIndex += 8;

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

        #region XIII-2 and XIII-LR
        private static FileCodeOutput MotPathXIII2LR(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (gameID == GameID.xiii2)
            {
                if (fileExtn != ".bin")
                {
                    SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
                }
            }
            else
            {
                var validExtensions = new string[2]
                {
                    ".bin", ".wpd"
                };

                if (!validExtensions.Contains(fileExtn))
                {
                    SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
                }
            }

            var isValid = ValidateMotPath(virtualPath, gameID);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var chrCategoryVal = ChrCategoryDict[virtualPathData[1]];

            var skNameSplit = virtualPathData[2].Split('_');

            if (skNameSplit.Length < 3)
            {
                SharedMethods.ErrorInTask($"Specified sk path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var modelID = PathGenMethods.DeriveNumFromString(skNameSplit[1]);
            isValid = PathGenMethods.CheckDerivedNumber(modelID, 999);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified sk path's model ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
            }

            int letterIndexVal;
            int letterID;

            if (virtualPathData[3].StartsWith("lsdpack"))
            {
                letterIndexVal = 0;
                letterID = 10;
            }
            else
            {
                if (PathGenConstants.LettersList.Contains(virtualPathData[3][0]))
                {
                    letterIndexVal = Array.IndexOf(PathGenConstants.LettersList, virtualPathData[3][0]);
                    letterID = PathGenMethods.DeriveNumFromString(virtualPathData[3]);

                    isValid = PathGenMethods.CheckDerivedNumber(letterID, 9);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified letter ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }
                }
                else
                {
                    letterIndexVal = 0;
                    letterID = 0;
                }
            }

            long fileCodeMerged = 0;
            var bitIndex = 0;

            // 5 bits
            fileCodeMerged = fileCodeMerged.MergeBits(letterID, bitIndex);
            bitIndex += 5;

            // 8 bits
            fileCodeMerged = fileCodeMerged.MergeBits(letterIndexVal, bitIndex);
            bitIndex += 8;

            // 10 bits
            fileCodeMerged = fileCodeMerged.MergeBits(modelID, bitIndex);
            bitIndex += 10;

            // 9 bits
            fileCodeMerged = fileCodeMerged.MergeBits(chrCategoryVal, bitIndex);

            fileCodeOutput.FileCode = (uint)fileCodeMerged;
            fileCodeOutput.FileTypeID = 32;

            return fileCodeOutput;
        }
        #endregion

        private static bool ValidateMotPath(string virtualPath, GameID gameID)
        {
            var isValid = false;

            if (virtualPath.StartsWith(PathGenConstants.MotExtePath) && gameID == GameID.xiii2 || gameID == GameID.xiiilr)
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.MotFaPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.MotMonPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.MotNpcPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.MotPcPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.MotSummonPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.MotWeaponPath))
            {
                isValid = true;
            }

            return isValid;
        }
    }
}