using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories
{
    internal class WhiteDbDir
    {
        public static FileCodeOutput ProcessDbPath(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            if (gameID == GameID.xiii)
            {
                return DbPathXIII(virtualPathData, virtualPath, gameID);
            }
            else if (gameID == GameID.xiii2)
            {
                return DbPathXIII2(virtualPathData, virtualPath, gameID);
            }
            else
            {
                return DbPathXIIILR(virtualPathData, virtualPath, gameID);
            }
        }

        #region XIII
        private static FileCodeOutput DbPathXIII(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (fileExtn != ".wdb")
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidatedDbPath(virtualPath, gameID);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var fileName = Path.GetFileName(virtualPath);

            if (virtualPathData.Length == 3)
            {
                var mainType = 64;

                var fileID = 0;
                var categoryVal = GetDbMainCategory(virtualPathData[1]);

                if (virtualPath.StartsWith(PathGenConstants.DbAiPath))
                {
                    var aiID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(aiID, 255);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified ai file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileID = aiID;
                }

                if (virtualPath.StartsWith(PathGenConstants.DbBgPath))
                {
                    var mapsetLocID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(mapsetLocID, 255);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified mapset_loc file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileID = mapsetLocID;
                }

                if (virtualPath.StartsWith(PathGenConstants.DbScriptPath))
                {
                    var scriptID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(scriptID, 255);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified script file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileID = scriptID;
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(fileID, bitIndex);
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

            if (virtualPathData.Length == 5)
            {
                var mainType = 0;

                var fileID = 0;
                var categoryVal = 0;

                if (virtualPath.StartsWith(PathGenConstants.DbAiPartyInterestpointPath))
                {
                    mainType = 117;
                    categoryVal = 128;

                    var partyInterestPointID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(partyInterestPointID, 255);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified partyinterestpoint file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileID = partyInterestPointID;
                }

                if (virtualPath.StartsWith(PathGenConstants.DbAiPartyTalkPath))
                {
                    mainType = 122;

                    var partyTalkID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(partyTalkID, 255);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified partytalk file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileID = partyTalkID;
                }

                if (virtualPath.StartsWith(PathGenConstants.DbAiPartyVoicePath))
                {
                    mainType = 121;
                    categoryVal = 128;

                    var partyVoiceID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(partyVoiceID, 255);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified partyvoice file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileID = partyVoiceID;
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(fileID, bitIndex);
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

            return fileCodeOutput;
        }
        #endregion

        #region XIII-2
        private static FileCodeOutput DbPathXIII2(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (fileExtn != ".wdb")
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidatedDbPath(virtualPath, gameID);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var fileName = Path.GetFileName(virtualPath);

            if (virtualPathData.Length == 3)
            {
                var fileID = 0;

                if (virtualPath.StartsWith(PathGenConstants.DbAiPath))
                {
                    var aiID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(aiID, 998);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified ai file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileID = aiID;
                }

                if (virtualPath.StartsWith(PathGenConstants.DbBgPath))
                {
                    var mapsetLocID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(mapsetLocID, 998);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified mapset_loc file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileID = mapsetLocID;
                }

                if (virtualPath.StartsWith(PathGenConstants.DbBtscenetablePath))
                {
                    var btstabID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(btstabID, 998);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified btstab file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileID = btstabID;
                }

                if (virtualPath.StartsWith(PathGenConstants.DbScriptPath))
                {
                    var scriptID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(scriptID, 998);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified script file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileID = scriptID;
                }

                if (virtualPath.StartsWith(PathGenConstants.DbSelectPath))
                {
                    var selectID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(selectID, 998);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified select file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileID = selectID;
                }

                var categoryVal = GetDbMainCategory(virtualPathData[1]);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(fileID, bitIndex);
                bitIndex += 12;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 8;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 64;
            }

            if (virtualPathData.Length == 5)
            {
                if (virtualPath.StartsWith(PathGenConstants.DbAiPartyInterestpointPath))
                {
                    var categoryVal = 88;

                    var partyInterestPointID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(partyInterestPointID, 998);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified partyinterestpoint file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    long fileCodeMerged = 0;
                    var bitIndex = 0;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(partyInterestPointID, bitIndex);
                    bitIndex += 12;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                    bitIndex += 8;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                    bitIndex += 8;

                    // 4 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                    fileCodeOutput.FileTypeID = 112;
                }
            }

            return fileCodeOutput;
        }
        #endregion

        #region XIII-LR
        private static FileCodeOutput DbPathXIIILR(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            var validExtensions = new string[2]
            {
                ".wdb", ".bin"
            };

            if (!validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidatedDbPath(virtualPath, gameID);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var fileName = Path.GetFileName(virtualPath);

            if (virtualPathData.Length == 3)
            {
                var fileID = 0;

                if (virtualPath.StartsWith(PathGenConstants.DbBgPath))
                {
                    var mapsetLocID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(mapsetLocID, 998);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified mapset_loc file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileID = mapsetLocID;
                }

                if (virtualPath.StartsWith(PathGenConstants.DbBtscenetablePath))
                {
                    var btstabID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(btstabID, 998);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified btstab file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileID = btstabID;
                }

                if (virtualPath.StartsWith(PathGenConstants.DbScriptPath))
                {
                    var scriptID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(scriptID, 998);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified script file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileID = scriptID;
                }

                var categoryVal = GetDbMainCategory(virtualPathData[1]);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(fileID, bitIndex);
                bitIndex += 12;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 8;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 64;
            }

            if (virtualPathData.Length == 5)
            {
                var categoryVal = 1;

                var fileID = 0;

                if (fileName.StartsWith("quest") && !fileName.Contains("_resident"))
                {
                    var questID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(questID, 3100);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified quest file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileID = questID;
                }

                if (fileName.StartsWith("auto_c"))
                {
                    var autocID = PathGenMethods.DeriveNumFromString(fileName);
                    isValid = PathGenMethods.CheckDerivedNumber(autocID, 99);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified auto_c file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    fileID = autocID;
                    fileID += 3100;
                }

                var langID = 0;

                if (fileName.EndsWith("us.bin"))
                {
                    langID = 1;
                }
                else if (fileName.EndsWith("it.bin"))
                {
                    langID = 3;
                }
                else if (fileName.EndsWith("gr.bin"))
                {
                    langID = 4;
                }
                else if (fileName.EndsWith("fr.bin"))
                {
                    langID = 5;
                }
                else if (fileName.EndsWith("sp.bin"))
                {
                    langID = 6;
                }
                else if (fileName.EndsWith("kr.bin"))
                {
                    langID = 8;
                }
                else if (fileName.EndsWith("ch.bin"))
                {
                    langID = 10;
                }
                else
                {
                    SharedMethods.ErrorInTask($"Unable to determine language id from filename!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(langID, bitIndex);
                bitIndex += 8;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(fileID, bitIndex);
                bitIndex += 12;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 96;
            }

            return fileCodeOutput;
        }
        #endregion

        private static bool ValidatedDbPath(string virtualPath, GameID gameID)
        {
            var isValid = false;

            if (virtualPath.StartsWith(PathGenConstants.DbAiPath) && Path.GetFileName(virtualPath).StartsWith("ai") && gameID == GameID.xiii || gameID == GameID.xiii2)
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.DbAiNpcPackPath) && gameID == GameID.xiiilr)
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.DbAiPartyInterestpointPath) & gameID == GameID.xiii || gameID == GameID.xiii2)
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.DbAiPartyTalkPath) & gameID == GameID.xiii)
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.DbAiPartyVoicePath) & gameID == GameID.xiii)
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.DbBgPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.DbBtscenetablePath) & gameID == GameID.xiii2 || gameID == GameID.xiiilr)
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.DbScriptPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.DbSelectPath) & gameID == GameID.xiii2)
            {
                isValid = true;
            }

            return isValid;
        }

        private static int GetDbMainCategory(string dirName)
        {
            var categoryID = 0;

            switch (dirName)
            {
                case "script":
                    categoryID = 4;
                    break;

                case "ai":
                    categoryID = 10;
                    break;

                case "bg":
                    categoryID = 12;
                    break;

                case "btscenetable":
                    categoryID = 16;
                    break;

                case "select":
                    categoryID = 18;
                    break;
            }

            return categoryID;
        }
    }
}